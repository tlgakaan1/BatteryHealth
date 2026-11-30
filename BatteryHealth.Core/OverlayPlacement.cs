namespace BatteryHealth.Core;

public static class OverlayPlacement
{
    public static (int X, int Y) TopRight(int workLeft, int workTop, int workRight,
        int workBottom, int windowWidth, int windowHeight, int marginPx) =>
        (Math.Max(workLeft, workRight - windowWidth - marginPx),
         Math.Min(Math.Max(workTop, workTop + marginPx), Math.Max(workTop, workBottom - windowHeight)));
}
