using System.Diagnostics;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using BatteryHealth.Core;

namespace BatteryHealth.Overlay;

public partial class OverlayWindow : Window
{
    private readonly LanguageService _language;
    private readonly TimeSpan _duration;
    private readonly Stopwatch _lifetime = new();
    private readonly DispatcherTimer _timer;
    private readonly long _processStartTicks = Process.GetCurrentProcess().StartTime.ToUniversalTime().Ticks;
    private int _readVersion;
    private bool _closing;
    private bool _hovered;
    private bool _rendered;
    private long? _renderMs;
    private long? _dataMs;
    private bool _timingWritten;
    private long _skeletonStartedAt;
    private bool _resultVisible;
    private bool _counting;
    private double _targetPercent;

    public OverlayWindow(int duration, LanguageService language)
    {
        InitializeComponent();
        _duration = TimeSpan.FromSeconds(duration);
        _language = language;
        Heading.Text = language.GetText("HealthLabel");
        DesignLabel.Text = language.GetText("DesignShort");
        FullLabel.Text = language.GetText("FullShort");
        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(16), DispatcherPriority.Render,
            (_, _) => UpdateRemaining(), Dispatcher);
        _timer.Stop();
        DependencyPropertyDescriptor.FromProperty(RingGauge.ValueProperty, typeof(RingGauge))
            .AddValueChanged(Gauge, (_, _) => UpdatePercentText());
        DetailRows.RenderTransform = new TranslateTransform();
        SourceInitialized += (_, _) => InitializeNativeWindow();
        ContentRendered += FirstContentRendered;
    }

    private void InitializeNativeWindow()
    {
        nint handle = new WindowInteropHelper(this).Handle;
        nint style = NativeMethods.GetWindowLongPtr(handle, NativeMethods.GwlExStyle);
        NativeMethods.SetWindowLongPtr(handle, NativeMethods.GwlExStyle,
            (nint)((long)style | NativeMethods.WsExToolWindow | NativeMethods.WsExNoActivate));
        HwndSource.FromHwnd(handle)?.AddHook(WindowMessage);
    }

    private nint WindowMessage(nint handle, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == 0x02E0)
            Dispatcher.BeginInvoke(PositionAtCursor, DispatcherPriority.Loaded);
        return 0;
    }

    private void FirstContentRendered(object? sender, EventArgs e)
    {
        ContentRendered -= FirstContentRendered;
        _rendered = true;
        _renderMs = ElapsedProcessMs();
        WriteTimingIfReady();
        PositionAtCursor();
        if (SystemParameters.ClientAreaAnimation)
            BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160)));
        else
            Opacity = 1;
        Card.RenderTransform = new TranslateTransform();
        if (SystemParameters.ClientAreaAnimation)
            Card.RenderTransform.BeginAnimation(TranslateTransform.XProperty,
                new DoubleAnimation(16, 0, TimeSpan.FromMilliseconds(160)));
        Refresh();
    }

    public void Refresh()
    {
        if (_closing) return;
        int version = ++_readVersion;
        _lifetime.Reset();
        _timer.Stop();
        _resultVisible = false;
        _counting = false;
        _skeletonStartedAt = Stopwatch.GetTimestamp();
        ((ScaleTransform)TimeStrip.RenderTransform).ScaleX = 1;
        TimeStrip.Visibility = Visibility.Hidden;
        Gauge.BeginAnimation(RingGauge.ValueProperty, null);
        Gauge.BeginAnimation(RingGauge.SpinAngleProperty, null);
        MainValue.BeginAnimation(OpacityProperty, null);
        RingPercent.BeginAnimation(OpacityProperty, null);
        Heading.BeginAnimation(OpacityProperty, null);
        DetailRows.BeginAnimation(OpacityProperty, null);
        DetailRows.RenderTransform.BeginAnimation(TranslateTransform.YProperty, null);
        MainValue.Opacity = RingPercent.Opacity = Heading.Opacity = 1;
        DetailRows.Opacity = 0;
        RingPercent.Text = string.Empty;
        MainValue.Text = _language.GetText("Calculating");
        MainValue.FontSize = 17;
        MainValue.FontWeight = FontWeights.SemiBold;
        MainValue.Foreground = new SolidColorBrush(Color.FromArgb(0xe6, 0xff, 0xff, 0xff));
        Heading.Text = _language.GetText("HealthLabel");
        DetailRows.Visibility = Visibility.Collapsed;
        Gauge.Brush = Brushes.White;
        Gauge.Value = 0;
        Gauge.SpinAngle = 0;
        Gauge.IsIndeterminate = true;
        if (SystemParameters.ClientAreaAnimation)
            Gauge.BeginAnimation(RingGauge.SpinAngleProperty, new DoubleAnimation(0, 360,
                TimeSpan.FromSeconds(1)) { RepeatBehavior = RepeatBehavior.Forever });
        PositionAtCursor();
        _ = ReadAsync(version);
    }

    private async Task ReadAsync(int version)
    {
        BatteryReport report = await Task.Run(() => new WindowsBatteryReader().Read());
        if (version != _readVersion || _closing) return;
        await Dispatcher.InvokeAsync(() =>
        {
            if (version != _readVersion || _closing) return;
            _dataMs ??= ElapsedProcessMs();
            WriteTimingIfReady();
        });
        int remaining = Math.Max(0, 450 - (int)Stopwatch.GetElapsedTime(_skeletonStartedAt).TotalMilliseconds);
        if (remaining > 0) await Task.Delay(remaining);
        if (version != _readVersion || _closing) return;
        await Dispatcher.InvokeAsync(() =>
        {
            if (version != _readVersion || _closing) return;
            ShowReport(report, version);
        });
    }

    private void ShowReport(BatteryReport report, int version)
    {
        Gauge.BeginAnimation(RingGauge.SpinAngleProperty, null);
        Gauge.IsIndeterminate = false;
        if (report.Status != ReadStatus.Ok)
        {
            Gauge.Brush = Brushes.Gray;
            Gauge.Value = 0;
            TimeStrip.Background = Brushes.Gray;
            RingPercent.Text = "–";
            Heading.Text = "BatteryHealth";
            MainValue.Text = _language.GetText(report.Status == ReadStatus.NoBattery
                ? "NoBatteryShort" : "ReadErrorShort");
            MainValue.FontSize = 15;
            MainValue.FontWeight = FontWeights.Bold;
            MainValue.Foreground = Brushes.White;
            DetailRows.Visibility = Visibility.Collapsed;
            FadeIn(RingPercent, 150);
            FadeIn(Heading, 150);
            FadeIn(MainValue, 150);
            StartDuration();
            return;
        }

        Brush color = report.Level switch
        {
            HealthLevel.Good => ColorBrush(0x1f, 0xae, 0x5b),
            HealthLevel.Fair => ColorBrush(0xe3, 0xa4, 0x17),
            _ => ColorBrush(0xe2, 0x45, 0x3c)
        };
        Gauge.Brush = color;
        TimeStrip.Background = color;
        _targetPercent = report.HealthPercent;
        Heading.Text = _language.GetText("HealthLabel") + " · " + _language.GetText(report.Level switch
        {
            HealthLevel.Good => "LevelGood",
            HealthLevel.Fair => "LevelFair",
            _ => "LevelPoor"
        });
        MainValue.FontSize = 24;
        MainValue.FontWeight = FontWeights.Bold;
        MainValue.Foreground = Brushes.White;
        string unit = report.CapacityIsRelative ? string.Empty : " mWh";
        DesignValue.Text = _language.FormatNumber(report.DesignCapacity) + unit;
        FullValue.Text = _language.FormatNumber(report.FullChargeCapacity) + unit;
        DetailRows.Visibility = Visibility.Visible;
        _counting = true;
        Gauge.Value = 0;
        UpdatePercentText();
        if (!SystemParameters.ClientAreaAnimation)
        {
            Gauge.Value = _targetPercent;
            UpdatePercentText();
            DetailRows.Opacity = 1;
            StartDuration();
            return;
        }

        FadeIn(MainValue, 150);
        FadeIn(Heading, 150);
        DetailRows.Opacity = 0;
        DetailRows.BeginAnimation(OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250))
            {
                BeginTime = TimeSpan.FromMilliseconds(200)
            });
        DetailRows.RenderTransform.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(6, 0, TimeSpan.FromMilliseconds(250))
            {
                BeginTime = TimeSpan.FromMilliseconds(200)
            });
        var fill = new DoubleAnimation(0, _targetPercent, TimeSpan.FromMilliseconds(700))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            FillBehavior = FillBehavior.Stop
        };
        Gauge.Value = _targetPercent;
        fill.Completed += (_, _) =>
        {
            if (version != _readVersion || _closing) return;
            UpdatePercentText();
            StartDuration();
        };
        Gauge.BeginAnimation(RingGauge.ValueProperty, fill);
    }

    private void UpdatePercentText()
    {
        if (!_counting) return;
        RingPercent.Text = _language.FormatPercent(Gauge.Value, 0);
        MainValue.Text = _language.FormatPercent(Gauge.Value, 1);
    }

    private static void FadeIn(UIElement element, int milliseconds)
    {
        if (SystemParameters.ClientAreaAnimation)
            element.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(milliseconds)));
        else
            element.Opacity = 1;
    }

    private void StartDuration()
    {
        _counting = false;
        _resultVisible = true;
        TimeStrip.Visibility = Visibility.Visible;
        _lifetime.Restart();
        if (_hovered) _lifetime.Stop();
        else _timer.Start();
    }

    private static Brush ColorBrush(byte red, byte green, byte blue) =>
        new SolidColorBrush(Color.FromRgb(red, green, blue));

    private void UpdateRemaining()
    {
        double remaining = 1 - _lifetime.Elapsed.TotalMilliseconds / _duration.TotalMilliseconds;
        ((ScaleTransform)TimeStrip.RenderTransform).ScaleX = Math.Max(0, remaining);
        if (remaining <= 0) CloseAnimated();
    }

    private void Window_MouseEnter(object sender, MouseEventArgs e)
    {
        _hovered = true;
        _lifetime.Stop();
        _timer.Stop();
    }

    private void Window_MouseLeave(object sender, MouseEventArgs e)
    {
        _hovered = false;
        if (_closing || !_resultVisible) return;
        _lifetime.Start();
        _timer.Start();
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => CloseAnimated();

    private void CloseAnimated()
    {
        if (_closing) return;
        _closing = true;
        _timer.Stop();
        if (!SystemParameters.ClientAreaAnimation)
        {
            Close();
            return;
        }
        var animation = new DoubleAnimation(0, TimeSpan.FromMilliseconds(200));
        animation.Completed += (_, _) => Close();
        BeginAnimation(OpacityProperty, animation);
    }

    private void PositionAtCursor()
    {
        if (!_rendered || !NativeMethods.GetCursorPos(out var point)) return;
        nint monitor = NativeMethods.MonitorFromPoint(point, NativeMethods.MonitorDefaultToNearest);
        var info = new NativeMethods.MonitorInfo { Size = System.Runtime.InteropServices.Marshal.SizeOf<NativeMethods.MonitorInfo>() };
        if (!NativeMethods.GetMonitorInfo(monitor, ref info)) return;
        uint dpi = 96;
        if (NativeMethods.GetDpiForMonitor(monitor, NativeMethods.MdtEffectiveDpi, out uint dpiX, out _) == 0)
            dpi = dpiX;
        int width = (int)Math.Ceiling(ActualWidth * dpi / 96d);
        int height = (int)Math.Ceiling(ActualHeight * dpi / 96d);
        int margin = (int)Math.Round(4 * dpi / 96d);
        var (x, y) = OverlayPlacement.TopRight(info.Work.Left, info.Work.Top,
            info.Work.Right, info.Work.Bottom, width, height, margin);
        NativeMethods.SetWindowPos(new WindowInteropHelper(this).Handle, 0, x, y, 0, 0,
            NativeMethods.SwpNoSize | NativeMethods.SwpNoZOrder | NativeMethods.SwpNoActivate);
    }

    private long ElapsedProcessMs() => (DateTime.UtcNow.Ticks - _processStartTicks) / TimeSpan.TicksPerMillisecond;

    private void WriteTimingIfReady()
    {
        if (_timingWritten || _renderMs is null || _dataMs is null ||
            Environment.GetEnvironmentVariable("BATTERYHEALTH_TIMING") != "1") return;
        _timingWritten = true;
        try
        {
            File.AppendAllText(Path.Combine(Path.GetTempPath(), "batteryhealth-timing.txt"),
                $"render={_renderMs.Value}ms data={_dataMs.Value}ms{Environment.NewLine}");
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}



