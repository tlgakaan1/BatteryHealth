using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class CliOptionsTests
{
    [Fact]
    public void NoArguments_UsesOnceMode() => Assert.Equal(CliMode.Once, CliOptions.Parse([]).Mode);

    [Theory]
    [InlineData("-i")]
    [InlineData("--INTERACTIVE")]
    public void InteractiveArgument_UsesInteractiveMode(string arg) =>
        Assert.Equal(CliMode.Interactive, CliOptions.Parse([arg]).Mode);

    [Fact]
    public void JsonArgument_UsesJsonMode() => Assert.Equal(CliMode.Json, CliOptions.Parse(["--json"]).Mode);

    [Fact]
    public void LanguageArgument_SelectsEnglish() =>
        Assert.Equal(Language.EN, CliOptions.Parse(["--lang", "en"]).Language);

    [Theory]
    [InlineData("--lang", "xx")]
    [InlineData("--lang")]
    [InlineData("--foo")]
    public void InvalidArgument_HasError(params string[] args) =>
        Assert.NotNull(CliOptions.Parse(args).Error);

    [Fact]
    public void HelpArgument_UsesHelpMode() => Assert.Equal(CliMode.Help, CliOptions.Parse(["-h"]).Mode);
}
