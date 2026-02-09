using TSD.API.Remoting.Common;
using TSD.API.Remoting.Units;

namespace CfsShearPanels;

public static class TsdUnits {
    private static readonly Dictionary<Quantity, TsdUnit> Units = [];

    private static async Task UpdateUnitsAsync() {
        if (TsdGeneral.UnitConverter is null) { return; }
        if (TsdGeneral.Model is null) { return; }
        var settings = await TsdGeneral.Model.GetSettingsAsync();
        var st = settings.UnitSettings.Value.SystemType.Value;
        foreach (object? obj in Enum.GetValues(typeof(Quantity))) {
            if (obj is not Quantity q) { continue; }
            var generalUnit = (await TsdGeneral.UnitConverter.GetUnitsAsync(q, st)).First();
            IUnit? modelUnit = null;
            // IUnitBase
            if (q is not Quantity.Unknown) {
                var units = (await settings.UnitSettings.Value.GetUnitsAsync([q])).ToArray();
                modelUnit = units.Any() ? units.First() : null;
            }
            Units.Add(q, new TsdUnit(modelUnit ?? generalUnit));
        }
    }

    public static async Task<double> FromBaseAsync(this double value, Quantity q) {
        if (!Units.Any()) { await UpdateUnitsAsync(); }
        if (!Units.TryGetValue(q, out var unit)) { return value; }
        return value * unit.Factor + unit.Shift;
    }
}

public struct TsdUnit(double factor, double shift, string name) {
    public double Factor = factor;
    public double Shift = shift;
    public string Name = name;
    public TsdUnit(IUnit iUnit) : this(iUnit.Factor, iUnit.Shift, iUnit.Name) { }
}
