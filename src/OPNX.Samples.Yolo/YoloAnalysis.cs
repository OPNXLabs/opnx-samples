using OPNX.AI.Detect.Yolo.Abstractions;
using OPNX.AI.Detect.Yolo.Models;
using OPNX.AI.Detect.Yolo.Models.V4;
using OPNX.AI.Detect.Yolo.Models.V5;
using OPNX.AI.Detect.Yolo.Models.V6;
using OPNX.AI.Detect.Yolo.Models.V7;
using OPNX.AI.Detect.Yolo.Models.V8;
using OPNX.AI.Detect.Yolo.Models.V9;
using OPNX.AI.Detect.Yolo.Models.V10;
using OPNX.AI.Detect.Yolo.Models.V11;
using OPNX.AI.Detect.Yolo.Models.V12;
using OPNX.AI.Detect.Yolo.Models.V26;
using OPNX.AI.Detect.Yolo.Models.X;
using OpenCvSharp;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace OPNX.Samples.Yolo;

internal sealed class YoloAnalysis : IDisposable
{
    // Load the packaged x64 library once, including when the working directory differs from the app folder.
    private static readonly Lazy<nint> OpenCvRuntime = new(() =>
        NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, "OpenCvSharpExtern.dll")));

    private IPredictor? _predictor;
    private BitmapSource? _cachedImage;
    private Mat? _frame;
    private (YoloVersion Version, YoloTask Task, Device_Providor_Types Provider, string Path, long Length, DateTime Modified) _model;

    internal record Result(BitmapSource Image, YoloTask Task, int Count, double? Load, double Prepare, double Predict, double Draw);

    internal Result Run(YoloVersion version, YoloTask task, string path, BitmapSource image, Device_Providor_Types provider)
    {
        var timer = Stopwatch.StartNew();
        var file = new FileInfo(path);
        var key = (version, task, provider, path, file.Length, file.LastWriteTimeUtc);
        double? load = null;
        if (_predictor == null || _model != key)
        {
            _predictor?.Dispose();
            _predictor = null;
            _predictor = CreatePredictor(version, task, path, provider);
            _model = key;
            load = timer.Elapsed.TotalMilliseconds;
        }
        timer.Restart();
        if (!ReferenceEquals(image, _cachedImage) || _frame == null)
        {
            var bgr = new FormatConvertedBitmap(image, PixelFormats.Bgr24, null, 0);
            int stride = checked(bgr.PixelWidth * 3);
            var pixels = new byte[checked(stride * bgr.PixelHeight)];
            bgr.CopyPixels(pixels, stride, 0);
            _ = OpenCvRuntime.Value;
            var next = Mat.FromPixelData(bgr.PixelHeight, bgr.PixelWidth, MatType.CV_8UC3, pixels);
            _frame?.Dispose();
            _frame = next;
            _cachedImage = image;
        }
        double prepare = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var predictions = _predictor.Predict(_frame);
        double predict = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var drawn = PredictionRenderer.Draw(image, predictions);
        return new Result(drawn, _predictor.DefaultTask, predictions.Count, load, prepare, predict, timer.Elapsed.TotalMilliseconds);
    }

    private static IPredictor CreatePredictor(YoloVersion version, YoloTask task, string path, Device_Providor_Types provider) =>
        version switch
        {
            YoloVersion.V4 => YoloV4Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V5 => YoloV5Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V6 => YoloV6Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V7 => YoloV7Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V8 => YoloV8Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V9 => YoloV9Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V10 => YoloV10Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V11 => YoloV11Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V12 => YoloV12Predictor.Create(path, providor: provider, task: task),
            YoloVersion.V26 => YoloV26Predictor.Create(path, providor: provider, task: task),
            YoloVersion.X => YoloXPredictor.Create(path, providor: provider, task: task),
            _ => throw new NotSupportedException(version.ToString())
        };

    public void Dispose()
    {
        _predictor?.Dispose();
        _predictor = null;
        _frame?.Dispose();
        _frame = null;
        _cachedImage = null;
    }
}
