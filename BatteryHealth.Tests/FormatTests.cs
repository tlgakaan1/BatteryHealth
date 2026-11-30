using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class FormatTests
{
    [Fact]
    public void TurkishFormatting()
    {
        var language = new LanguageService { CurrentLanguage = Language.TR };
        Assert.Equal("%88,7", language.FormatPercent(88.74, 1));
        Assert.Equal("60.000", language.FormatNumber(60000));
    }

    [Fact]
    public void EnglishFormatting()
    {
        var language = new LanguageService { CurrentLanguage = Language.EN };
        Assert.Equal("88.7%", language.FormatPercent(88.74, 1));
        Assert.Equal("60,000", language.FormatNumber(60000));
    }
}
