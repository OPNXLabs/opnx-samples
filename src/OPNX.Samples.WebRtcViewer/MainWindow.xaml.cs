using OPNX.Samples.Shared;
using Microsoft.Web.WebView2.Core;
using OPNX.Lib.Streaming.RTSP.Commons;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace OPNX.Samples.WebRtcViewer;
public partial class MainWindow : Window
{
    private readonly SemaphoreSlim _operations = new(1);
    private LocalRelay? _relay;
    private DemoRtspSource? _demoSource;
    private CancellationTokenSource? _connecting;
    private bool _closing, _canClose;
    public MainWindow()
    {
        InitializeComponent();
        ThemeBox.ItemsSource = SampleTheme.Names; ThemeBox.SelectedIndex = 0;
        AccentBox.ItemsSource = SampleTheme.Accents; AccentBox.SelectedIndex = 0;
        ConnectButton.IsEnabled = DemoButton.IsEnabled = false;
    }
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var relay = await LocalRelay.CreateAsync();
            if (_closing) { await relay.DisposeAsync(); return; }
            _relay = relay;
            _relay.StatusChanged += message => Dispatcher.BeginInvoke(() => { if (!_closing) StatusText.Text = message; });
            BrowserButton.IsEnabled = ConnectButton.IsEnabled = true;
        }
        catch (Exception error)
        {
            StatusText.Text = "Local relay initialization failed: " + error.Message;
            FinishVerification("BLOCKED: local relay initialization: " + error, 2);
            return;
        }

        try
        {
            var environment = await CoreWebView2Environment.CreateAsync(null,
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OPNX", "Samples", "WebRtcViewer"));
            if (_closing) return;
            await Browser.EnsureCoreWebView2Async(environment);
            if (_closing) return;
            Browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            Browser.CoreWebView2.NavigationStarting += (_, args) =>
            {
                if (!args.Uri.StartsWith(_relay.BaseUrl, StringComparison.Ordinal)) args.Cancel = true;
            };
            Browser.CoreWebView2.NavigationCompleted += (_, _) => ApplyBrowserTheme();
            Browser.Source = new Uri(_relay.PlayerUrl);
        }
        catch (Exception error)
        {
            if (_closing) return;
            Browser.Visibility = Visibility.Collapsed;
            BrowserUnavailableText.Visibility = Visibility.Visible;
            StatusText.Text = "Embedded player unavailable: " + error.Message + " · Open in default browser remains available.";
        }
        if (_closing) return;
#if OPNX_LOCAL_SDK
        try
        {
            await StartDemoAsync();
            if (Browser.Visibility == Visibility.Visible && Browser.CoreWebView2 != null) await VerifyDemoAsync();
            else FinishVerification("BLOCKED: embedded WebView2 unavailable; external browser and relay remain usable.", 2);
        }
        catch (Exception error)
        {
            StatusText.Text = "Generated demo failed: " + error.Message;
            FinishVerification("FAIL: generated source: " + error, 1);
        }
#else
        DemoButton.IsEnabled = false;
        StatusText.Text = "Ready for H.264 camera input · generated demo requires current SDK mode";
#endif
    }
    private async void Demo_Click(object sender, RoutedEventArgs e)
    {
        try { await StartDemoAsync(); }
        catch (Exception error) { StatusText.Text = "Generated demo failed: " + error.Message; }
    }
    private async Task StartDemoAsync()
    {
        if (_relay == null || _closing) return;
        _demoSource ??= new DemoRtspSource();
        UrlBox.Text = _demoSource.Url; AccountBox.Text = ""; PasswordBox.Password = "";
        await _operations.WaitAsync();
        try
        {
            if (_closing) return;
            ConnectButton.IsEnabled = DemoButton.IsEnabled = false;
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            _connecting = timeout;
            await _relay.StartSourceAsync(new VideoSource { EntityID = 1, RtspURL = _demoSource.Url, UseTCP = true }, timeout.Token);
            if (!_closing) Browser.CoreWebView2?.PostWebMessageAsJson("{\"type\":\"connect\"}");
            StatusText.Text = "GENERATED H.264 · actual loopback RTSP -> WebRTC · not camera footage";
        }
        catch { await _relay.StopSourceAsync(); throw; }
        finally { _connecting = null; _operations.Release(); if (!_closing) SetIdle(); }
    }
    private async Task VerifyDemoAsync()
    {
        if (!Environment.GetCommandLineArgs().Contains("--verify")) return;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(35));
            while (true)
            {
                await Task.Delay(300, timeout.Token);
                string json = await Browser.ExecuteScriptAsync("(()=>{const v=document.getElementById('video');return !!v&&v.videoWidth>0&&v.getVideoPlaybackQuality().totalVideoFrames>=3})()");
                if (json == "true") break;
            }
            FinishVerification("PASS: generated H.264 -> loopback RTSP -> SDK WebRTC -> WebView2 decoded video (at least 3 frames).", 0);
        }
        catch (Exception error) { FinishVerification("FAIL: actual WebRTC browser playback: " + error, 1); }
    }
    private void FinishVerification(string report, int result)
    {
        string[] args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, "--verify");
        if (index < 0) return;
        string folder = index + 1 < args.Length ? args[index + 1] : Path.GetTempPath();
        Directory.CreateDirectory(folder); File.WriteAllText(Path.Combine(folder, "webrtc-verification.txt"), report);
        Application.Current.Exit += (_, e) => e.ApplicationExitCode = result;
        Close();
    }
    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        if (_relay == null || _closing) return;
        if (!Uri.TryCreate(UrlBox.Text.Trim(), UriKind.Absolute, out var uri) || uri.Scheme != "rtsp")
        { StatusText.Text = "Enter a valid rtsp:// URL."; return; }
        if (!string.IsNullOrEmpty(uri.UserInfo))
        { StatusText.Text = "Enter credentials in Account and Password instead of the URL."; return; }
        ConnectButton.IsEnabled = DemoButton.IsEnabled = false; StopButton.IsEnabled = true;
        UrlBox.IsEnabled = AccountBox.IsEnabled = PasswordBox.IsEnabled = false;
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        _connecting = cancellation;
        await _operations.WaitAsync();
        try
        {
            StatusText.Text = "Connecting to RTSP source…";
            await _relay.StartSourceAsync(new VideoSource { EntityID = 1, RtspURL = uri.AbsoluteUri,
                RtspID = AccountBox.Text, RtspPW = PasswordBox.Password, UseTCP = true }, cancellation.Token);
            if (!_closing) Browser.CoreWebView2?.PostWebMessageAsJson("{\"type\":\"connect\"}");
        }
        catch (OperationCanceledException) { StatusText.Text = "Connection cancelled or timed out."; await _relay.StopSourceAsync(); }
        catch (Exception ex) { StatusText.Text = "Connection failed: " + ex.Message; await _relay.StopSourceAsync(); }
        finally { _connecting = null; _operations.Release(); if (!_closing) SetIdle(); }
    }
    private void SetIdle()
    {
        ConnectButton.IsEnabled = _relay != null; StopButton.IsEnabled = _relay?.HasSource == true;
#if OPNX_LOCAL_SDK
        DemoButton.IsEnabled = _relay != null;
#endif
        UrlBox.IsEnabled = AccountBox.IsEnabled = PasswordBox.IsEnabled = true;
    }
    private async void Stop_Click(object sender, RoutedEventArgs e)
    {
        _connecting?.Cancel();
        await _operations.WaitAsync();
        try
        {
            if (_relay != null) await _relay.StopSourceAsync();
            if (!_closing) { Browser.CoreWebView2?.PostWebMessageAsJson("{\"type\":\"stop\"}"); StatusText.Text = "Stopped"; }
        }
        finally { _operations.Release(); if (!_closing) SetIdle(); }
    }
    private void Browser_Click(object sender, RoutedEventArgs e)
    {
        if (_relay == null || _closing) return;
        try { Process.Start(new ProcessStartInfo(_relay.PlayerUrl) { UseShellExecute = true }); }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        { StatusText.Text = "Unable to open the default browser: " + error.Message; }
    }
    private void Theme_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded) return;
        SampleTheme.Apply(ThemeBox.SelectedItem as string ?? "OPNX.V Dark", AccentBox.SelectedItem as string ?? "Blue");
        ApplyBrowserTheme();
    }
    private void ApplyBrowserTheme() => Browser.CoreWebView2?.PostWebMessageAsJson(JsonSerializer.Serialize(new
    { type = "theme", light = ThemeBox.SelectedItem as string == "Light", accent = AccentBox.SelectedItem as string }));
    private async void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_canClose) return;
        e.Cancel = true;
        if (_closing) return;
        _closing = true; _connecting?.Cancel(); IsEnabled = false;
        await _operations.WaitAsync();
        try
        {
            try { if (_relay != null) await _relay.DisposeAsync(); }
            catch (Exception error) { StatusText.Text = "Relay cleanup failed: " + error.Message; }
            try { if (_demoSource != null) await _demoSource.DisposeAsync(); }
            catch (Exception error) { StatusText.Text = "Demo cleanup failed: " + error.Message; }
            try { Browser.Dispose(); }
            catch (Exception error) { StatusText.Text = "Embedded player cleanup failed: " + error.Message; }
        }
        finally { _operations.Release(); _canClose = true; Close(); }
    }
}
