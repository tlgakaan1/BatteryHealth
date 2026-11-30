using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class OverlayPlacementTests
{
    [Fact]
    public void PrimaryMonitor_UsesWorkAreaTopRight() =>
        Assert.Equal((1552, 24), OverlayPlacement.TopRight(0, 0, 1920, 1040, 344, 130, 24));

    [Fact]
    public void OffsetMonitor_UsesAbsoluteCoordinates() =>
        Assert.Equal((3472, 24), OverlayPlacement.TopRight(1920, 0, 3840, 1040, 344, 130, 24));

    [Fact]
    public void OversizedWindow_ClampsToWorkLeft() =>
        Assert.Equal(1920, OverlayPlacement.TopRight(1920, 0, 3840, 1040, 2000, 130, 24).X);
}
