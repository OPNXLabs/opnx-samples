using OPNX.Lib.SystemMonitoring;
using OPNX.Lib.SystemMonitoring.Models;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace OPNX.Samples.SystemMonitoring;

public partial class MainWindow : Window
{
    private readonly MonitorViewModel _view = new();
    private readonly SemaphoreSlim _lifecycle = new(1, 1);
    private SystemResourceMonitor? _monitor;
    private bool _closing;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _view;
        ThemeBox.ItemsSource = SampleTheme.Names;
        AccentBox.ItemsSource = SampleTheme.Accents;
        ThemeBox.SelectedIndex = 0;
        AccentBox.SelectedIndex = 0;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await ChangeMonitoringAsync(StartMonitoringAsync);
        await VerifyAsync();
    }
    private async void Start_Click(object sender, RoutedEventArgs e) => await ChangeMonitoringAsync(StartMonitoringAsync);
    private async void Stop_Click(object sender, RoutedEventArgs e) => await ChangeMonitoringAsync(StopMonitoringAsync);

    private async Task VerifyAsync()
    {
        string[] args = Environment.GetCommandLineArgs();
        int verify = Array.IndexOf(args, "--verify");
        if (verify < 0) return;
        string folder = verify + 1 < args.Length ? args[verify + 1] : System.IO.Path.GetTempPath();
        System.IO.Directory.CreateDirectory(folder);
        int exitCode = 0;
        try
        {
            static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
            async Task WaitForSamplesAsync()
            {
                var timeout = System.Diagnostics.Stopwatch.StartNew();
                while (_view.SampleCount < 2 && timeout.Elapsed < TimeSpan.FromSeconds(20)) await Task.Delay(100);
                Require(_view.SampleCount >= 2, "Two real resource snapshots were not collected: " + _view.ErrorText);
            }
            await WaitForSamplesAsync();
            Require(_view.IsRunning && _view.RatesReady, "Monitor did not reach rate-ready state.");
            Require(double.IsFinite(_view.CpuUsage) && _view.CpuUsage is >= 0 and <= 100, "CPU metric is invalid.");
            Require(_view.MemoryAvailable && double.IsFinite(_view.MemoryUsage) && _view.MemoryUsage is >= 0 and <= 100, "Memory metric is unavailable or invalid.");
            Require(double.IsFinite(_view.ProcessUsage) && _view.ProcessUsage >= 0, "Current-process CPU metric is invalid.");
            _view.ActiveOnly = false;
            int allNetworks = _view.Networks.Count;
            _view.ActiveOnly = true;
            Require(_view.Networks.Count <= allNetworks, "Active-interface filtering failed.");
            string metrics = $"Samples={_view.SampleCount}; CPU={_view.CpuText}; memory={_view.MemoryText}; volumes={_view.Disks.Count}; interfaces={allNetworks}; GPU={_view.GpuText} (N/A is allowed).";
            await ChangeMonitoringAsync(StopMonitoringAsync);
            int stoppedCount = _view.SampleCount;
            await Task.Delay(300);
            Require(!_view.IsRunning && _view.SampleCount == stoppedCount, "Stopped monitor applied a late snapshot.");
            await ChangeMonitoringAsync(StartMonitoringAsync);
            await WaitForSamplesAsync();
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            var content = (FrameworkElement)Content;
            var image = new System.Windows.Media.Imaging.RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            image.Render(content);
            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
            encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(image));
            using (var stream = System.IO.File.Create(System.IO.Path.Combine(folder, "system-monitoring.png"))) encoder.Save(stream);
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "system-monitoring-verification.txt"), "PASS: real snapshots, CPU/memory/process metrics, network filtering, stop/late-snapshot rejection and restart. " + metrics + "\nScreenshot contains local machine information; do not publish it without review.\n");
        }
        catch (Exception error)
        {
            exitCode = 1;
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "system-monitoring-verification.txt"), error.ToString());
        }
        finally
        {
            await ChangeMonitoringAsync(StopMonitoringAsync);
            _closing = true;
            Closing -= Window_Closing;
        }
        Application.Current.Shutdown(exitCode);
    }

    private async void Interval_Changed(object sender, RoutedPropertyChangedEventArgs<int> e)
    {
        if (IsLoaded && _monitor != null)
            await ChangeMonitoringAsync(StartMonitoringAsync);
    }

    private void Theme_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
            SampleTheme.Apply(ThemeBox.SelectedItem as string ?? SampleTheme.Names[0],
                AccentBox.SelectedItem as string ?? SampleTheme.Accents[0]);
    }

    private async Task ChangeMonitoringAsync(Func<Task> action)
    {
        await _lifecycle.WaitAsync();
        try
        {
            if (_closing)
                return;
            StartButton.IsEnabled = StopButton.IsEnabled = IntervalBox.IsEnabled = false;
            await action();
        }
        catch (Exception ex) { _view.ErrorText = $"Monitoring operation failed: {ex.Message}"; }
        finally
        {
            StartButton.IsEnabled = !_closing && _monitor == null;
            StopButton.IsEnabled = !_closing && _monitor != null;
            IntervalBox.IsEnabled = !_closing;
            _lifecycle.Release();
        }
    }

    private async Task StartMonitoringAsync()
    {
        await StopMonitoringAsync();
        _view.PrepareRun();
        var monitor = new SystemResourceMonitor(interval: TimeSpan.FromSeconds(IntervalBox.Value));
        _monitor = monitor;
        monitor.SnapshotCollected += SnapshotCollected;
        monitor.CollectionFailed += CollectionFailed;
        try
        {
            // Start performs its first collection synchronously; keep it off the WPF thread.
            await Task.Run(monitor.Start);
            _view.IsRunning = monitor.IsRunning;
        }
        catch
        {
            await StopMonitoringAsync();
            throw;
        }
    }

    private async Task StopMonitoringAsync()
    {
        var monitor = _monitor;
        _monitor = null;
        _view.IsRunning = false;
        if (monitor == null)
            return;
        monitor.SnapshotCollected -= SnapshotCollected;
        monitor.CollectionFailed -= CollectionFailed;
        await monitor.DisposeAsync();
    }

    private void SnapshotCollected(object? sender, SystemResourceSnapshot snapshot)
    {
        Dispatcher.BeginInvoke(() =>
        {
            // Ignore queued samples from a stopped/replaced monitor.
            if (!_closing && ReferenceEquals(sender, _monitor))
                _view.Apply(snapshot);
        });
    }

    private void CollectionFailed(object? sender, Exception exception)
    {
        Dispatcher.BeginInvoke(() =>
        {
            if (!_closing && ReferenceEquals(sender, _monitor))
                _view.ErrorText = $"Collection failed; keeping the last successful values. {exception.Message}";
        });
    }

    private async void Window_Closing(object? sender, CancelEventArgs e)
    {
        e.Cancel = true;
        if (_closing)
            return;
        _closing = true;
        IsEnabled = false;
        await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background);
        await _lifecycle.WaitAsync();
        try { await StopMonitoringAsync(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        finally
        {
            _lifecycle.Release();
            Closing -= Window_Closing;
            Close();
        }
    }
}
