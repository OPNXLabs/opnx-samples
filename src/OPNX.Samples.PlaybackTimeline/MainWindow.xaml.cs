using OPNX.Lib.Data.ORM.Interfaces;
using OPNX.UI.WPF.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OPNX.Samples.PlaybackTimeline
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ThemeBox.ItemsSource = SampleTheme.Names;
            AccentBox.ItemsSource = SampleTheme.Accents;
            ThemeBox.SelectedIndex = AccentBox.SelectedIndex = 0;
        }

        private readonly System.Windows.Threading.DispatcherTimer _playbackTimer = new()
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        private readonly System.Diagnostics.Stopwatch _playbackClock = new();
        private long _lastPlaybackMilliseconds;

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyAppearance();
#if OPNX_LOCAL_SDK
            timeline.IsThumbnailPreviewEnabled = true;
            timeline.ThumbnailPreviewChanged += Timeline_ThumbnailPreviewChanged;
            SelectionText.Text = "Local SDK: click recording for a GENERATED preview; overlapping events are individually selectable.";
#endif
            timeline.RequestTimeline += (_, request) => LoadVisibleData(request.CenterTimeUnixMS, request.VisibleTimeRangeMS);
            timeline.TimeRangeChanged += (_, _) => LoadVisibleData(timeline.CenterTimeUnixMS, timeline.VisibleTimeRangeMS);
            timeline.CenterTimeChanged += (_, change) => PositionText.Text = $"Position: {LocalTime(change.CenterTimeUnixMS)}";
            timeline.SelectionChanged += (_, selection) =>
            {
                var hit = selection.HitResult;
                SelectionText.Text = $"Selected: {selection.SelectedRecordData?.Entity.DisplayText ?? "none"} / {hit?.HitType}";
                if (hit?.EventInfo is { } info)
                    SelectionText.Text += $" / {info.EventType}, {info.EventDescription}, count {info.MergeEventCount}";
            };
            _playbackTimer.Tick += (_, _) =>
            {
                long now = _playbackClock.ElapsedMilliseconds;
                double rate = RateBox.SelectedItem is PlaybackTimelineRateItem item ? item.RateType switch
                {
                    PlaybackTimelineRateType.X025 => 0.25,
                    PlaybackTimelineRateType.X05 => 0.5,
                    PlaybackTimelineRateType.X2 => 2,
                    PlaybackTimelineRateType.X4 => 4,
                    PlaybackTimelineRateType.X8 => 8,
                    _ => 1
                } : 1;
                timeline.UpdateTimeline((long)((now - _lastPlaybackMilliseconds) * rate));
                _lastPlaybackMilliseconds = now;
                PositionText.Text = $"Simulated position: {LocalTime(timeline.CenterTimeUnixMS)} / {rate:0.##}x";
            };
            Closed += (_, _) =>
            {
                _playbackTimer.Stop();
#if OPNX_LOCAL_SDK
                timeline.ThumbnailPreviewChanged -= Timeline_ThumbnailPreviewChanged;
                timeline.ThumbnailRequest = null;
                timeline.ThumbnailSource = null;
#endif
            };
            RateBox.ItemsSource = Enum.GetValues<PlaybackTimelineRateType>().Select(rate => new PlaybackTimelineRateItem
            {
                RateType = rate,
                DisplayName = rate switch
                {
                    PlaybackTimelineRateType.X025 => "0.25x", PlaybackTimelineRateType.X05 => "0.5x",
                    _ => rate.ToString()[1..] + "x"
                }
            });
            RateBox.DisplayMemberPath = nameof(PlaybackTimelineRateItem.DisplayName);
            RateBox.SelectedIndex = 2;
            timeline.CenterTimeUnixMS = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            LoadVisibleData(timeline.CenterTimeUnixMS, timeline.VisibleTimeRangeMS);
#if OPNX_LOCAL_SDK
            await VerifyLocalAsync();
#else
            await Task.CompletedTask;
#endif
        }

        private void Theme_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;
            SampleTheme.Apply(ThemeBox.SelectedItem as string ?? SampleTheme.Names[0],
                AccentBox.SelectedItem as string ?? SampleTheme.Accents[0]);
            ApplyAppearance();
        }

        private void Appearance_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
                ApplyAppearance();
        }

        private void ApplyAppearance()
        {
            bool light = ThemeBox.SelectedItem as string == "Light";
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, StyleTimelineLabels);
            string? recording = (RecordingColorBox.SelectedItem as ComboBoxItem)?.Content as string;
            if (recording == "Accent")
                timeline.SetResourceReference(OpnxPlaybackTimeline.RecordingBrushProperty, "Common.Brush.Accent");
            else
                timeline.RecordingBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(recording switch
                {
                    "Green" => light ? "#A0D7B7" : "#1E7753",
                    "Blue" => light ? "#B2CDF5" : "#315FAF",
                    _ => light ? "#E4B457" : "#9C6A13"
                }));
            string? row = (RowColorBox.SelectedItem as ComboBoxItem)?.Content as string;
            if (row == "Transparent")
                timeline.TimelineRowBackground = Brushes.Transparent;
            else
                timeline.SetResourceReference(OpnxPlaybackTimeline.TimelineRowBackgroundProperty,
                    row == "Contrast" ? "Common.Brush.Control.PressedBackground" : "Common.Brush.Control.Background");
            string? selected = (SelectedColorBox.SelectedItem as ComboBoxItem)?.Content as string;
            if (selected is "Green" or "Orange")
                timeline.SelectedTimelineRowBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                    selected == "Green" ? light ? "#CDEEDC" : "#245F4A" : light ? "#F3DFC7" : "#6D4B26"));
            else
                timeline.SetResourceReference(OpnxPlaybackTimeline.SelectedTimelineRowBackgroundProperty, "Common.Brush.Control.PressedBackground");
        }

        private void StyleTimelineLabels()
        {
            // This package has fixed header/step labels; keep the adaptation in the sample.
            foreach (var step in VisualChildren<OpnxStepSelector>(timeline))
            {
                step.SetResourceReference(Control.ForegroundProperty, "Common.Brush.Foreground");
                step.ItemTemplate = (DataTemplate)FindResource("RangeLabelTemplate");
            }
            foreach (var label in VisualChildren<TextBlock>(timeline))
            {
                if (label.Name.StartsWith("xTextBlockTime", StringComparison.Ordinal))
                    label.SetResourceReference(TextBlock.ForegroundProperty, "Common.Brush.Muted");
                else if (label.Name != "xTextBlockEventInfo" &&
                         label.ReadLocalValue(TextBlock.ForegroundProperty) is SolidColorBrush localBrush && localBrush.Color == Colors.White)
                    label.SetResourceReference(TextBlock.ForegroundProperty, "Common.Brush.Foreground");
            }
            timeline.UpdateTimeline(0);
        }

        private static IEnumerable<T> VisualChildren<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T match)
                    yield return match;
                foreach (var item in VisualChildren<T>(child))
                    yield return item;
            }
        }

        private static string LocalTime(long milliseconds) =>
            DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");

        private void LoadVisibleData(long center, long visibleRange)
        {
            long halfRange = Math.Max(visibleRange / 2, 60_000);
            long from = center - halfRange;
            long to = center + halfRange;
            foreach (var record in timeline.TimelineRecords)
            {
                record.ClearRecordData();
                record.ClearEventData();
            }
            // Fixed UTC blocks make the same archive stable while panning and zooming.
            const long block = 30 * 60_000;
            for (int i = 1; i <= 8; i++)
            {
                var device = new TestDevice(i, $"Camera {i}");
                timeline.AddTimelineItem(device);
                for (long time = from / block * block; time < to; time += block)
                {
                    long start = time + i * 15_000;
                    timeline.AddRecordData(device, start, start + 18 * 60_000, PlaybackTimelineRecordingType.Normal);
                    timeline.AddEventData(device, start + 5 * 60_000, start + 6 * 60_000,
                        "Motion", System.Windows.Media.Brushes.OrangeRed, 1);
                    var data = timeline.GetRecordData(device);
                    if (data?.EventInfos.LastOrDefault() is { } info)
                    {
                        info.EventDescription = "Simulated motion detection";
#if OPNX_LOCAL_SDK
                        info.IsSelectable = true;
#endif
                    }
#if OPNX_LOCAL_SDK
                    timeline.AddEventData(device, start + 5 * 60_000 + 20_000, start + 7 * 60_000,
                        "Sensor", Brushes.MediumSeaGreen, 1);
                    if (data?.EventInfos.LastOrDefault() is { } sensor)
                    {
                        sensor.IsSelectable = true;
                        sensor.EventDescription = "Simulated sensor overlapping Motion (separate event)";
                    }
#endif
                }
            }
            RequestText.Text = $"Mock query: {LocalTime(from)} - {LocalTime(to)} / 8 channels (no video playback)";
        }

#if OPNX_LOCAL_SDK
        private async void Timeline_ThumbnailPreviewChanged(object? sender, PlaybackTimelineThumbnailPreviewChangedEventArgs e)
        {
            await UpdatePreviewAsync(e);
        }

        private async Task UpdatePreviewAsync(PlaybackTimelineThumbnailPreviewChangedEventArgs e)
        {
            timeline.ThumbnailRequest = null;
            if (!e.IsOpen || !IsLoaded)
            {
                timeline.ThumbnailSource = null;
                return;
            }
            // Each event owns a request identity. Delayed or closed previews cannot replace the latest image.
            object request = new();
            timeline.ThumbnailRequest = request;
            await Task.Delay(120 + (int)(Math.Abs(e.TimeUnixMS % 4) * 90));
            if (!IsLoaded || !ReferenceEquals(timeline.ThumbnailRequest, request)) return;
            var drawing = new DrawingVisual();
            using (var dc = drawing.RenderOpen())
            {
                dc.DrawRectangle((Brush)FindResource("Common.Brush.Panel.Background"), null, new Rect(0, 0, 280, 158));
                var accent = (Brush)FindResource("Common.Brush.Accent");
                double x = 20 + Math.Abs(e.TimeUnixMS / 1000 % 180);
                dc.DrawRectangle(accent, null, new Rect(x, 54, 40, 40));
                var text = new FormattedText($"GENERATED IMAGE / NO RECORDING\n{e.Entity?.DisplayText}\n{LocalTime(e.TimeUnixMS)}",
                    System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 12,
                    (Brush)FindResource("Common.Brush.Foreground"), VisualTreeHelper.GetDpi(this).PixelsPerDip);
                dc.DrawText(text, new Point(12, 105));
            }
            var image = new System.Windows.Media.Imaging.RenderTargetBitmap(280, 158, 96, 96, PixelFormats.Pbgra32);
            image.Render(drawing);
            image.Freeze();
            timeline.ThumbnailSource = image;
        }

        private async Task VerifyLocalAsync()
        {
            string[] args = Environment.GetCommandLineArgs();
            int verify = Array.IndexOf(args, "--verify");
            if (verify < 0) return;
            string folder = verify + 1 < args.Length ? args[verify + 1] : System.IO.Path.GetTempPath();
            System.IO.Directory.CreateDirectory(folder);
            try
            {
                if (!timeline.TimelineRecords.Any(record => record.EventInfos.Any(sensor => sensor.IsSelectable && sensor.EventType == "Sensor" &&
                    record.EventInfos.Any(motion => motion.IsSelectable && motion.EventType == "Motion" &&
                        sensor.StartTimeUnixMS < motion.EndTimeUnixMS && motion.StartTimeUnixMS < sensor.EndTimeUnixMS))))
                    throw new InvalidOperationException("Selectable overlapping events missing.");
                var entity = new TestDevice(1, "Camera 1");
                var old = UpdatePreviewAsync(new() { Entity = entity, TimeUnixMS = 3 });
                await UpdatePreviewAsync(new() { Entity = entity, TimeUnixMS = 4 });
                var latest = timeline.ThumbnailSource ?? throw new InvalidOperationException("Generated image missing.");
                var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create((System.Windows.Media.Imaging.BitmapSource)latest));
                using (var stream = System.IO.File.Create(System.IO.Path.Combine(folder, "generated-thumbnail.png"))) encoder.Save(stream);
                await old;
                if (!ReferenceEquals(latest, timeline.ThumbnailSource)) throw new InvalidOperationException("Old result replaced latest.");
                var pending = UpdatePreviewAsync(new() { Entity = entity, TimeUnixMS = 7 });
                await UpdatePreviewAsync(new());
                await pending;
                if (timeline.ThumbnailSource != null || timeline.ThumbnailRequest != null) throw new InvalidOperationException("Closed preview updated.");
                await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var content = (FrameworkElement)Content;
                var screenshot = new System.Windows.Media.Imaging.RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                screenshot.Render(content);
                var screenshotEncoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                screenshotEncoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(screenshot));
                using (var stream = System.IO.File.Create(System.IO.Path.Combine(folder, "timeline-sample.png"))) screenshotEncoder.Save(stream);
                System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "timeline-verification.txt"), "PASS: overlapping selectable events, generated image, latest request wins, closed preview ignores pending results.");
                Application.Current.Shutdown(0);
            }
            catch (Exception error)
            {
                System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "timeline-verification.txt"), error.ToString());
                Application.Current.Shutdown(1);
            }
        }
#endif

        private void PlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (_playbackTimer.IsEnabled)
            {
                _playbackTimer.Stop();
                _playbackClock.Stop();
                PlayPauseButton.Content = "Simulate play";
            }
            else
            {
                _lastPlaybackMilliseconds = _playbackClock.ElapsedMilliseconds;
                _playbackClock.Start();
                _playbackTimer.Start();
                PlayPauseButton.Content = "Pause";
            }
        }

    }

    public class TestDevice(int id, string displayText): IEntityIdentity
    {
        private int _id = id;
        private readonly string _displayText = displayText;
        public int ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? DisplayText => _displayText;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}