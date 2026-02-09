using TSD.API.Remoting.Structure;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using static TSD.API.Remoting.Solver.AnalysisType;
using static TSD.API.Remoting.Structure.MemberConstruction;
using static System.Math;
using TSD.API.Remoting.Loading;
using TSD.API.Remoting.Units;
using Q = TSD.API.Remoting.Common.Quantity;
using TSD.API.Remoting.Settings;
using TSD.API.Remoting.Geometry;
using DocumentFormat.OpenXml.ExtendedProperties;
using System.Diagnostics;
using System.Xml.Serialization;
using System.Xml;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace CfsShearPanels;

public static class Program {
    public static int DefaultForceUnitIndex { get; set; } = 0;
    public static int DefaultDimensionUnitIndex { get; set; } = 1;
    private static Dictionary<Q, List<IUnitBase>> Units { get; } = [];
    private static readonly string _frame = "".PadLeft(10, '-');
    const string SampleCfs = "samplecfs.cfsd";
    const string SampleCfsOut = "samplecfs2.cfsd";

    private static async Task Main() {
        // WriteLine(File.Exists("./samples/tsd_walls.xlsx"));
        CfsDesignerProjectCreate();

        // await GetBracesAsync();
        // Xlsx();
        // bool isTsd = await TsdGeneral.GetModelAsync();
        // if (!isTsd || TsdGeneral.Model is null) { WriteLine("No tsd model acquired!"); return; }
        //
        // _ = await GetShearPanels(TsdGeneral.Model);
    }

    private static void CfsDesignerProjectCreate() {
        string? appDir = Path.GetDirectoryName(Environment.ProcessPath);
        string samplePath = Path.Join(appDir, SampleCfs);
        string samplePathOut = Path.Join(appDir, SampleCfsOut);
        var serializer = new XmlSerializer(typeof(WorkspaceViewModel));
        using var reader = XmlReader.Create(samplePath);
        if (serializer.Deserialize(reader) is not WorkspaceViewModel { XBraceViewModels.BaseWorkSpaceModel: { } bwm } cfs) { return; }
        if (bwm[0].XBraceViewModel is not XBraceViewModel xbm) { return; }
        XBraceViewModel xbm1 = xbm with {Height = 10.375, Length = 13.51, LoadInput = new () {VWind = 1724.5}};
        XBraceViewModel xbm2 = xbm with {Height = 11, Length = 13, LoadInput = new () {VWind = 1324.5}};
        var bwm1 = bwm[0] with {XBraceViewModel = xbm1};
        var bwm2 = bwm[0] with {WSDisplayTitle = "X-Brace 3", XBraceViewModel = xbm2};
        bwm.Clear();
        bwm.AddRange([bwm1, bwm2]);
        foreach (var model in cfs.XBraceViewModels.BaseWorkSpaceModel) {
            WriteLine(model.XBraceViewModel.Height);
            WriteLine(model.XBraceViewModel.Length);
            WriteLine(model.XBraceViewModel.LoadInput.VWind);
        }
        using var writer =  XmlWriter.Create(samplePathOut);
        serializer.Serialize(writer, cfs);
    }

    static bool IsBrace(IMember m) => m.Data.Value.Construction.Value == GeneralMaterialBrace;

    private static async Task GetBracesAsync() {
        Dictionary<Guid, IMember> braces = [];
        Dictionary<Guid, double> forces = [];
        await TsdGeneral.GetModelAsync();
        if (TsdGeneral.Model is not IModel model) { return; }
        Task<IEnumerable<IMember>> membersTasks = model.GetMembersAsync();
        // var members = [.. (await model.GetMembersAsync()).Where(IsBrace)];
        Task<IEnumerable<ILoadcase>> loadsTasks = model.GetLoadcasesAsync();
        await Task.WhenAll([membersTasks, loadsTasks]);
        List<IMember> members = [.. membersTasks.Result.Where(IsBrace)];
        List<ILoadcase> loads = [.. loadsTasks.Result];

        IUnitConverter? converter = TsdGeneral.Application?.UnitConverter;
        Dictionary<Guid, Task<IEnumerable<IMemberSpan>>> spansTasks = [];
        foreach (IMember member in members) {
            braces.Add(member.Id, member);
            spansTasks.Add(member.Id, member.GetSpanAsync());
        }
        List<int> pointIndices = [.. braces.SelectMany(b => b.Value.MemberNodes.Value)
            .Select(n => n.Value.ConstructionPointIndex.Value)];
        Task<IEnumerable<IConstructionPoint>> pointsTask = model.GetConstructionPointsAsync(pointIndices);
        await Task.WhenAll([.. spansTasks.Values, pointsTask]);
        Dictionary<int, Point3D> points = pointsTask.Result.ToDictionary(p => p.Index, p => p.Coordinates.Value);
        Dictionary<Guid, IMemberSpan> spans = spansTasks.Select(t => (t.Key, t.Value.Result.First())).ToDictionary(x => x.Key, x => x.Item2);

        Dictionary<Guid, List<Task<IForce3DLocal?>>> forcesTasks = [];
        foreach (KeyValuePair<Guid, IMemberSpan> span in spans) {
            List<Task<IForce3DLocal?>> forcesTask = [.. loads.Select(load => GetSpanForceAsync(span.Value, load))];
            forcesTasks.Add(span.Key, forcesTask);
        }
        await Task.WhenAll(forcesTasks.Values.SelectMany(x => x));
        foreach (var task in forcesTasks) {
            forces.Add(task.Key, 0d);
            foreach (Task<IForce3DLocal?> forceTask in task.Value) {
                if (forceTask.Result is not IForce3DLocal force) { continue; }
                double axialForce = Round(Abs(await ConvertForceAsync(force.Fx)), 2);
                if (forces[task.Key] < axialForce) { forces[task.Key] = axialForce; }
            }
        }
        string? lengthUnit = (await GetUnitAsync(Q.Dimension))?[DefaultDimensionUnitIndex].Name;
        foreach (var pair in braces) {
            WriteLine($"{_frame} {pair.Value.Name} {_frame}");
            WriteLine($"Max axial force: {forces[pair.Key]}kip");
            (double length, double height, double angle) = await GetSpanGeometryAsync(spans[pair.Key], points);
            WriteLine($"Length in plan: {Round(length, 2)}{lengthUnit}; Height: {Round(height, 2)}{lengthUnit}");
            WriteLine($"Horizontal force on panel: {Round(forces[pair.Key] * Cos(angle))}");
        }
    }

    private static double ToDeg(this double a) => Round(a * 180 / PI, 2);

    private static async Task<(double length, double height, double angle)> GetSpanGeometryAsync(IMemberSpan span, Dictionary<int, Point3D> points) {
        (double, double, double) values = (0d, 0d, 0d);
        if (!points.TryGetValue(span.StartMemberNode.ConstructionPointIndex.Value, out Point3D start)) { return values; }
        if (!points.TryGetValue(span.EndMemberNode.ConstructionPointIndex.Value, out Point3D end)) { return values; }
        double length = Sqrt(Pow(start.X - end.X, 2) + Pow(start.Y - end.Y, 2));
        double height = Abs(start.Z - end.Z);
        double angle = Atan(height / length);
        length = await ConvertDimensionAsync(length);
        height = await ConvertDimensionAsync(height);
        return (length, height, angle);
    }

    private static Task<IForce3DLocal?> GetSpanForceAsync(IMemberSpan span, ILoadcase load) =>
        span.GetEndForceAsync(0, FirstOrderLinear, load.Id, LoadingResultType.Base);


    private static async Task<double> ConvertForceAsync(double value) => await ConvertUnitAsync(value, Q.Force, DefaultForceUnitIndex);
    private static async Task<double> ConvertDimensionAsync(double value) => await ConvertUnitAsync(value, Q.Dimension, DefaultDimensionUnitIndex);

    private static async Task<double> ConvertUnitAsync(double value, Q quantity, int unitIndex = 0) {
        if (TsdGeneral.UnitConverter is not IUnitConverter converter) { return value; }
        if ((await GetUnitAsync(quantity)) is not List<IUnitBase> units) { return value; }
        var values = await converter.FromBaseAsync([value], units[unitIndex < units.Count ? unitIndex : 0]);
        return values.First();
    }

    private static async Task<List<IUnitBase>> GetUnitAsync(Q quantity) {
        if (TsdGeneral.UnitConverter is not IUnitConverter converter) { return []; }
        if (Units.TryGetValue(quantity, out List<IUnitBase>? units)) { return units; }
        WriteLine("Getting Units");
        if (TsdGeneral.ModelSettings is not IModelSettings { UnitSettings.Value.SystemType.Value: var st }) { return []; }
        units = [.. await converter.GetUnitsV2Async(quantity, st)];
        // units.ForEach(u => WriteLine($"{u.Name} --> {u.Abbreviation}"));
        Units.Add(quantity, units);
        return units;
    }

    public static void Xlsx() {
        using SpreadsheetDocument document = SpreadsheetDocument.Open("./CfsShearPanels/bin/tsd_walls.xlsx", true);
        if (document.WorkbookPart is not WorkbookPart workbookPart) { return; }
        List<(string name, Worksheet sheet)> sheets = GetWorkSheets(workbookPart);
        sheets.ForEach(s => { WriteLine($"{s.name}:\n {s.sheet}"); GetRows(s.sheet, workbookPart); });
    }

    private static List<(string, Worksheet)> GetWorkSheets(WorkbookPart workbookPart) {
        List<(string, Worksheet)> sheets = [];

        if (workbookPart.Workbook?.Sheets?.Elements<Sheet>() is not { } sheetsEnumerable) { return sheets; }
        foreach (Sheet s in sheetsEnumerable) {
            if (s is not Sheet sheet) { continue; }
            if (sheet.Id?.Value is not string id) { continue; }
            WorksheetPart worksheetPart;
            try { worksheetPart = (WorksheetPart)workbookPart.GetPartById(id); }
            catch { continue; }
            if (worksheetPart.Worksheet is not Worksheet worksheet) { continue; }
            sheets.Add((sheet.Name?.Value is not null ? sheet.Name.Value : "", worksheet));
        }
        return sheets;
    }

    private static Dictionary<int, List<Cell>> GetRows(Worksheet sheet, WorkbookPart workbookPart) {
        Dictionary<int, List<Cell>> data = [];
        IEnumerable<Row>? sheetRows = sheet.GetFirstChild<SheetData>()?.Elements<Row>();
        if (sheetRows is null) { return data; }
        var stringTable = workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault()?.SharedStringTable;

        foreach (Row row in sheetRows) {
            if (row.Elements<Cell>() is not { } cells) { continue; }
            foreach (Cell cell in cells) {
                string value = cell.InnerText;
                value = cell.DataType switch {
                    { Value: var v } when v == CellValues.SharedString && stringTable is not null => stringTable.ElementAt(int.Parse(value)).InnerText,
                    _ => value
                };

                WriteLine($"{cell.CellReference}: {value}");
            }
        }
        WriteLine("".PadLeft(30, '-'));

        return data;
    }

}
