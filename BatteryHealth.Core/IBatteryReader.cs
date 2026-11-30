namespace BatteryHealth.Core;

public interface IBatteryReader
{
    BatteryReport Read();
}
