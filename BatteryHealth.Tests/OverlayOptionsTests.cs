using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class OverlayOptionsTests
{
    [Fact]
    public void Empty_UsesDefaults()
    {
        var options = OverlayOptions.Parse([]);
        Assert.Equal(4, options.Duration);
        Assert.Null(options.Language);
    }

    [Theory]
    [InlineData("6", 6)]
    [InlineData("1", 4)]
    [InlineData("abc", 4)]
    public void Duration_UsesValidRange(string value, int expected) =>
        Assert.Equal(expected, OverlayOptions.Parse(["--duration", value]).Duration);

    [Fact]
    public void Language_SelectsEnglish() =>
        Assert.Equal(Language.EN, OverlayOptions.Parse(["--lang", "en"]).Language);
}
