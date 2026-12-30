using Microsoft.Win32;
using OPNX.AI.Detect.Yolo.Abstractions;
using OPNX.AI.Detect.Yolo.Models;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace OPNX.Samples.Yolo;

public partial class MainWindow : Window
{
    private readonly YoloAnalysis _analysis = new();
    private bool _running;
    private BitmapSource? _image;
    private bool _closed;

    public MainWindow()
    {
        InitializeComponent();
        ThemeBox.ItemsSource = SampleTheme.Names;
        AccentBox.ItemsSource = SampleTheme.Accents;
        ThemeBox.SelectedIndex = AccentBox.SelectedIndex = 0;
        DeviceBox.ItemsSource = new[] { "CPU", "CUDA" };
        DeviceBox.SelectedIndex = 0;
        VersionBox.ItemsSource = Enum.GetValues<YoloVersion>().Where(v => v != YoloVersion.None);
        VersionBox.SelectedItem = YoloVersion.V8;
    }

    private void ThemeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
            SampleTheme.Apply((string)ThemeBox.SelectedItem, (string)AccentBox.SelectedItem);
    }

    private void VersionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (VersionBox.SelectedItem is not YoloVersion version) return;
        TaskBox.ItemsSource = Enum.GetValues<YoloTask>().Where(task => version.Supports(task));
        TaskBox.SelectedItem = YoloTask.None;
    }

    private void TaskChanged(object sender, SelectionChangedEventArgs e) => ResetPreview();

    private void ResetPreview()
    {
        Preview.ImageSource = _image;
        RunButton.IsEnabled = _image != null && ModelFile.Text.Length > 0;
        Status.Text = RunButton.IsEnabled ? "Ready to analyze." : "Select an ONNX model and an image.";
    }

    private void SelectModel(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "ONNX model (*.onnx)|*.onnx" };
        if (dialog.ShowDialog(this) != true) return;
        // Standard YOLO26 exports use names such as yolo26n.onnx and yolo26s-pose.onnx.
        if (dialog.SafeFileName.StartsWith("yolo26", StringComparison.OrdinalIgnoreCase))
            VersionBox.SelectedItem = YoloVersion.V26;

        ModelFile.Text = dialog.FileName;
        ModelFile.ToolTip = dialog.FileName;
        ResetPreview();
        WriteLog($"Model · {VersionBox.SelectedItem} · {dialog.SafeFileName}");
    }

    private async void SelectImage(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var watch = Stopwatch.StartNew();
            BitmapFrame image;
            using (var stream = File.OpenRead(dialog.FileName))
                image = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            image.Freeze();
            _image = image;
            ImageFile.Text = dialog.FileName;
            ImageFile.ToolTip = dialog.FileName;
            ResetPreview();
            Preview.ZoomToFit();
            WriteLog($"Image · {dialog.SafeFileName} · {image.PixelWidth} × {image.PixelHeight} · {watch.Elapsed.TotalMilliseconds:F1} ms");
            if (RunButton.IsEnabled) await AnalyzeAsync();
        }
        catch (Exception error)
        {
            Status.Text = "Could not load the image.";
            WriteLog(error.GetBaseException().Message);
        }
    }

    private async void Analyze(object sender, RoutedEventArgs e) => await AnalyzeAsync();

    private async Task AnalyzeAsync()
    {
        if (_image is not { } image || !Inputs.IsEnabled) return;
        var version = (YoloVersion)VersionBox.SelectedItem;
        var task = (YoloTask)TaskBox.SelectedItem;
        var model = ModelFile.Text;
        var provider = DeviceBox.SelectedIndex == 1 ? Device_Providor_Types.Cuda : Device_Providor_Types.None;
        _running = true;
        Inputs.IsEnabled = false;
        Preview.ImageSource = image;
        Status.Text = "Analyzing…";
        WriteLog($"Starting · {version} · {task} · {DeviceBox.SelectedItem} · {Path.GetFileName(model)}");
        var total = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => _analysis.Run(version, task, model, image, provider));
            if (_closed) return;
            Preview.ImageSource = result.Image;
            Preview.ZoomToFit();
            Status.Text = $"{result.Task} · {result.Count} results";
            string modelTime = result.Load is double ms ? $"{ms:F1} ms" : "reused";
            WriteLog($"{Status.Text} · Model {modelTime} · Prepare {result.Prepare:F1} ms · Predict {result.Predict:F1} ms · Draw {result.Draw:F1} ms · Total {total.Elapsed.TotalMilliseconds:F1} ms");
        }
        catch (Exception error)
        {
            if (_closed) return;
            Status.Text = "Analysis failed. See the execution log.";
            WriteLog($"Error · {error.GetBaseException().Message}");
        }
        finally
        {
            _running = false;
            if (_closed) _analysis.Dispose();
            else Inputs.IsEnabled = true;
        }
    }

    private void WriteLog(string message)
    {
        Log.Items.Add($"{DateTime.Now:HH:mm:ss.fff}  {message}");
        Log.ScrollIntoView(Log.Items[^1]);
    }

    private void ClearLog(object sender, RoutedEventArgs e) => Log.Items.Clear();

    protected override void OnClosed(EventArgs e)
    {
        _closed = true;
        if (!_running) _analysis.Dispose();
        base.OnClosed(e);
    }
}
