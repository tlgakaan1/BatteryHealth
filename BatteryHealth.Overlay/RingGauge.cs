using System.Windows;
using System.Windows.Media;

namespace BatteryHealth.Overlay;

public sealed class RingGauge : FrameworkElement
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(RingGauge),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty BrushProperty = DependencyProperty.Register(
        nameof(Brush), typeof(Brush), typeof(RingGauge),
        new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.Register(
        nameof(IsIndeterminate), typeof(bool), typeof(RingGauge),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty SpinAngleProperty = DependencyProperty.Register(
        nameof(SpinAngle), typeof(double), typeof(RingGauge),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public Brush Brush
    {
        get => (Brush)GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    public bool IsIndeterminate
    {
        get => (bool)GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    public double SpinAngle
    {
        get => (double)GetValue(SpinAngleProperty);
        set => SetValue(SpinAngleProperty, value);
    }

    protected override void OnRender(DrawingContext context)
    {
        base.OnRender(context);
        Point center = new(RenderSize.Width / 2, RenderSize.Height / 2);
        double radius = Math.Max(0, Math.Min(RenderSize.Width, RenderSize.Height) / 2 - 3.5);
        Brush track = ReferenceEquals(Brush, Brushes.Gray) ? Brushes.Gray :
            new SolidColorBrush(Color.FromArgb(0x24, 0xff, 0xff, 0xff));
        context.DrawEllipse(null, new Pen(track, 7),
            center, radius, radius);

        if (IsIndeterminate)
        {
            DrawArc(context, center, radius, 25, SpinAngle, new SolidColorBrush(Color.FromArgb(0x99, 0xff, 0xff, 0xff)));
            return;
        }

        double value = Math.Clamp(Value, 0, 100);
        if (value <= 0) return;
        if (value >= 100)
        {
            context.DrawEllipse(null, new Pen(Brush, 7), center, radius, radius);
            return;
        }

        DrawArc(context, center, radius, value, 0, Brush);
    }

    private static void DrawArc(DrawingContext context, Point center, double radius,
        double value, double startAngle, Brush brush)
    {
        double angle = value * 3.6;
        double startRadians = (startAngle - 90) * Math.PI / 180;
        Point start = new(center.X + radius * Math.Cos(startRadians),
            center.Y + radius * Math.Sin(startRadians));
        double radians = (startAngle + angle - 90) * Math.PI / 180;
        Point end = new(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
        var geometry = new StreamGeometry();
        using (var drawing = geometry.Open())
        {
            drawing.BeginFigure(start, false, false);
            drawing.ArcTo(end, new Size(radius, radius), 0, angle > 180,
                SweepDirection.Clockwise, true, false);
        }
        geometry.Freeze();
        context.DrawGeometry(null, new Pen(brush, 7)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        }, geometry);
    }
}

