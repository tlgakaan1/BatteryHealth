using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class HealthCalculatorTests
{
    [Theory]
    [InlineData(50000, 40000, 80)]
    [InlineData(0, 40000, 0)]
    [InlineData(-50000, 40000, 0)]
    [InlineData(50000, 52000, 104)]
    public void Calculate_ReturnsExpectedPercent(double design, double full, double expected)
    {
        Assert.Equal(expected, HealthCalculator.Calculate(design, full));
    }

    [Theory]
    [InlineData(80, HealthLevel.Good)]
    [InlineData(79.9, HealthLevel.Fair)]
    [InlineData(60, HealthLevel.Fair)]
    [InlineData(59.9, HealthLevel.Poor)]
    [InlineData(100, HealthLevel.Good)]
    public void GetLevel_ReturnsExpectedLevel(double percent, HealthLevel expected)
    {
        Assert.Equal(expected, HealthCalculator.GetLevel(percent));
    }
}
