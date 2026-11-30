namespace BatteryHealth.Core;

public static class HealthCalculator
{
    public static double Calculate(double designCapacity, double fullChargeCapacity) =>
        designCapacity <= 0 ? 0 : fullChargeCapacity / designCapacity * 100;

    public static HealthLevel GetLevel(double healthPercent) => healthPercent switch
    {
        >= 80 => HealthLevel.Good,
        >= 60 => HealthLevel.Fair,
        _ => HealthLevel.Poor
    };
}
