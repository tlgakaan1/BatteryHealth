namespace BatteryHealth.Core;

public static class BatteryReportMapper
{
    public static BatteryReport FromRaw(
        double? designMWh, double? fullMWh, double? remainingMWh,
        ChargeState state, bool batteryPresent, int? cycleCount, bool capacityIsRelative = false)
    {
        if (!batteryPresent || designMWh is null or <= 0 || fullMWh is null)
            return BatteryReport.NoBattery();

        return new BatteryReport(ReadStatus.Ok, designMWh.Value, fullMWh.Value,
            remainingMWh, cycleCount > 0 ? cycleCount : null, state, CapacityIsRelative: capacityIsRelative);
    }
}
