using System.Globalization;
using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class LanguageDetectionTests
{
    [Theory]
    [InlineData("tr-TR", Language.TR)]
    [InlineData("en-US", Language.EN)]
    [InlineData("de-DE", Language.EN)]
    public void DetectSystemLanguage_MapsCulture(string culture, Language expected) =>
        Assert.Equal(expected, LanguageService.DetectSystemLanguage(CultureInfo.GetCultureInfo(culture)));
}
