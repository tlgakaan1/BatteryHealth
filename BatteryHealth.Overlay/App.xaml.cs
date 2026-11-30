using System.Threading;
using System.Windows;
using BatteryHealth.Core;

namespace BatteryHealth.Overlay;

public partial class App : Application
{
    private Mutex? _mutex;
    private bool _ownsMutex;
    private EventWaitHandle? _showEvent;
    private OverlayWindow? _window;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        _mutex = new Mutex(true, "BatteryHealth.Overlay.Instance", out bool created);
        _ownsMutex = created;
        if (!created)
        {
            using var signal = new EventWaitHandle(false, EventResetMode.AutoReset, "BatteryHealth.Overlay.Show");
            signal.Set();
            Shutdown();
            return;
        }

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "BatteryHealth.Overlay.Show");
        var options = OverlayOptions.Parse(e.Args);
        var language = new LanguageService();
        if (options.Language is Language selected) language.CurrentLanguage = selected;
        _window = new OverlayWindow(options.Duration, language);
        MainWindow = _window;
        _window.Show();
        _ = ListenForShowAsync();
    }

    private async Task ListenForShowAsync()
    {
        EventWaitHandle? signal = _showEvent;
        while (signal is not null)
        {
            bool signaled;
            try
            {
                signaled = await Task.Run(() => signal.WaitOne(250));
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            if (signaled && _window is not null)
                await Dispatcher.InvokeAsync(_window.Refresh);
            if (_showEvent != signal) break;
        }
    }
    protected override void OnExit(ExitEventArgs e)
    {
        _showEvent?.Dispose();
        _showEvent = null;
        if (_ownsMutex) _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }
}

