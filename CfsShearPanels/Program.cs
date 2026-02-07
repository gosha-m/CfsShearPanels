using TSD.API.Remoting.Structure;
using TSD.API.Remoting.Common.Interfaces;
using TSD.API.Remoting.Geometry;
using TSD.API.Remoting.Report;
namespace CfsShearPanels;

public static class Program {
    private static async Task Main() {
        bool isTsd = await TsdGeneral.GetModelAsync();
        if (!isTsd || TsdGeneral.Model is null) { WriteLine("No tsd model acquired!"); return; }

        _ = await GetShearPanels(TsdGeneral.Model);
    }

    private static async Task<Dictionary<Guid, int>> GetShearPanels(IModel model) {
        Dictionary<Guid, int> panels = [];
        if (model is null) { return panels; }
        // List<ISelectionItem> selected = [.. await model.GetSelectedEntitiesAsync()];
        // foreach (var item in selected) { WriteLine(item.GetType()); }
        IEnumerable<IStructuralWall> walls = await model.GetStructuralWallsAsync();
        WriteLine(walls.Count());
        foreach (IStructuralWall wall in walls) {
            WriteLine(wall.EntityType);
            WriteLine(wall.ElementGroupName);
            WriteLine(wall.StructuralWallData.Value.StructuralWallType.Value); //ShearOnlyWall

            WriteLine("".PadLeft(30, '-'));
        }
        // List<IMember> members = [.. await model.GetMembersAsync()];
        // foreach (IMember member in members) {
        //     WriteLine(member.Data.Value.ElementType);
        // }

        return panels;
    }

    public static Dictionary<int, IMember> TsdColumnMembers {get; private set;} = [];
    public static async Task<Dictionary<Guid, TsdRcColumn>> GetAsync(IModel model) {
        Dictionary<Guid, TsdRcColumn> tsdColumns = [];
        if (model is null) { return tsdColumns; }
        List<IMember> members = [.. (await model.GetMembersAsync()).ToList().Where(x => x.Data.Value.Construction.Value == MemberConstruction.ConcreteColumn)];
        TsdColumnMembers = members.ToDictionary(x => x.Index, x => x);
        var pointIndices = members.SelectMany(x => x.MemberNodes.Value).Select(n => n.Value.ConstructionPointIndex.Value).ToList();
        Dictionary<int, Point3D> points = (await model.GetConstructionPointsAsync(pointIndices)).ToDictionary(x => x.Index, x => x.Coordinates.Value);
        var subs = await model.GetSubEntitiesAsync(members);
        foreach (var subEntity in subs) {
            if (subEntity is not IMemberSpan span) { continue; }
            IMember column = TsdColumnMembers[span.EntityIndex];
            var tsdColumn = new TsdRcColumn(span, points, span.Name);
            tsdColumns.Add(tsdColumn.Id, tsdColumn);
        }
        return tsdColumns;
    }
}

public class TsdRcColumn(IMemberSpan span, Dictionary<int, Point3D> points, string name){ public Guid Id {get; set;}}
