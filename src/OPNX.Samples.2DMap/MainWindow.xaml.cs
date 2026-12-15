using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using OPNX.UI.WPF.Controls;
using SkiaSharp;

namespace OPNX.Samples._2DMap;

public partial class MainWindow : Window
{
    #region Fields
    private bool _initialized;
    private string? _alarmItemID;
    private const string CameraPath = "M4 12 L58 12 L58 20 L80 8 L80 52 L58 40 L58 48 L4 48 Z";
    #endregion

    #region Constructors
    public MainWindow()
    {
        InitializeComponent();
        KindBox.ItemsSource = new[] { "Rectangle", "Ellipse", "Line", "Polygon", "Text", "Custom shape", "Polyline" };
        KindBox.SelectedIndex = 0;
        Map.SelectionChanged += (_, _) => RefreshSelection();
        Map.DocumentChanged += (_, _) => { RefreshSelection(); RefreshStatus(); };
        Map.ViewChanged += (_, _) => RefreshStatus();
        Map.DrawingModeChanged += (_, _) => RefreshStatus();
        Map.ItemClick += (_, e) => EventLog.Text = $"Click · {e.Item.Kind}\nID: {e.Item.Id}\nX {e.Position.X:F1}, Y {e.Position.Y:F1}\n{DateTime.Now:HH:mm:ss}";
        Map.ItemDoubleClick += (_, e) => EventLog.Text = $"Double-click · {e.Item.Kind}\nID: {e.Item.Id}";
        AlarmTargetBox.ItemsSource = new[] { "camera-1", "camera-2", "sensor" };
        AlarmTargetBox.SelectedIndex = 0;
        _initialized = true;
    }

    #endregion

    #region Private / Protected Methods
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        CreateDemo();
        string[] args = Environment.GetCommandLineArgs();
        int verify = Array.IndexOf(args, "--verify");
        if (verify < 0) return;
        ShowInTaskbar = false; Left = -10000; Top = -10000;
        string folder = verify + 1 < args.Length ? args[verify + 1] : Path.GetTempPath();
        try
        {
            Directory.CreateDirectory(folder);
            VerifyControl();
            CreateDemo();
            string beforeAlarm = Map.SaveDocument();
            SimulateAlarm_Click(this, new RoutedEventArgs());
            if (Map.IsEditMode || Map.SelectedItem?.Id != "camera-1" || !Map.SelectedItem.IsBlinking)
                throw new InvalidOperationException("Read-only alarm selection failed.");
            ClearAlarm_Click(this, new RoutedEventArgs());
            if (Map.Items.Any(x => x.IsBlinking) || Map.SaveDocument() != beforeAlarm)
                throw new InvalidOperationException("Alarm changed persistent drawing data or did not clear.");
            EditModeBox.IsChecked = true;
            if (!Map.IsEditMode) throw new InvalidOperationException("Editor mode did not resume.");
            CreateDemo();
            SimulateAlarm_Click(this, new RoutedEventArgs());
            await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
            var content = (FrameworkElement)Content;
            var image = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            image.Render(content);
            // Use the same 1280 x 960 canvas as the other README previews, preserving the full view.
            const int previewWidth = 1280, previewHeight = 960;
            double scale = Math.Min(previewWidth / content.ActualWidth, previewHeight / content.ActualHeight);
            double width = content.ActualWidth * scale, height = content.ActualHeight * scale;
            var preview = new DrawingVisual();
            using (var context = preview.RenderOpen())
            {
                context.DrawRectangle(Background, null, new Rect(0, 0, previewWidth, previewHeight));
                context.DrawImage(image, new Rect((previewWidth - width) / 2, (previewHeight - height) / 2, width, height));
            }
            var canvas = new RenderTargetBitmap(previewWidth, previewHeight, 96, 96, PixelFormats.Pbgra32);
            canvas.Render(preview);
            var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(canvas));
            using (var stream = File.Create(Path.Combine(folder, "map2d-sample.png"))) encoder.Save(stream);
            File.WriteAllText(Path.Combine(folder, "verification.txt"), "PASS: persistence, embedded assets, undo/redo, validation, zoom anchor, rotated hit testing, polyline drawing/finish/cancel and stroke hit testing; read-only monitoring alarm selection/clear and unchanged persistent drawing.\n");
            Application.Current.Shutdown(0);
        }
        catch (Exception error)
        {
            File.WriteAllText(Path.Combine(folder, "verification.txt"), error.ToString());
            Application.Current.Shutdown(1);
        }
    }

    private void CreateDemo()
    {
        var document = new Map2DDocument { Width = 1400, Height = 900, BackgroundImageData = Convert.ToBase64String(CreateFloorPlan()), Items =
        [
            new() { Id = "reception", Kind = Map2DItemKind.Text, Text = "RECEPTION", X = 115, Y = 145, Width = 240, Height = 45, FontSize = 30, Fill = "#FF334155", StrokeWidth = 0 },
            new() { Id = "office", Kind = Map2DItemKind.Text, Text = "OFFICE", X = 670, Y = 145, Width = 220, Height = 45, FontSize = 30, Fill = "#FF334155", StrokeWidth = 0 },
            new() { Id = "storage", Kind = Map2DItemKind.Text, Text = "STORAGE", X = 910, Y = 590, Width = 240, Height = 45, FontSize = 30, Fill = "#FF334155", StrokeWidth = 0 },
            new() { Id = "zone-a", Kind = Map2DItemKind.Rectangle, X = 110, Y = 220, Width = 300, Height = 200, Fill = "#3320B4B9", Stroke = "#FF008878", StrokeWidth = 3, ToolTip = "Monitoring zone A" },
            new() { Id = "camera-1", Kind = Map2DItemKind.Path, PathData = CameraPath, X = 445, Y = 130, Width = 88, Height = 62, Rotation = 30, Fill = "#FF008878", Stroke = "#FF00594F", ToolTip = "Sample camera 1 · Click to inspect events" },
            new() { Id = "camera-2", Kind = Map2DItemKind.Path, PathData = CameraPath, X = 1135, Y = 250, Width = 88, Height = 62, Rotation = 145, Fill = "#FF4A6FE3", Stroke = "#FF2946A0", ToolTip = "Sample camera 2" },
            new() { Id = "sensor", Kind = Map2DItemKind.Ellipse, X = 720, Y = 610, Width = 65, Height = 65, Fill = "#FFFFB545", Stroke = "#FF9B6200", StrokeWidth = 3, ToolTip = "Sample sensor · Toggle blinking to preview an alarm" },
            new() { Id = "patrol-route", Kind = Map2DItemKind.Polyline, X = 180, Y = 500, Width = 800, Height = 220,
                Points = [new(0, .7), new(.25, .7), new(.25, 0), new(1, 0)],
                Fill = "#00000000", Stroke = "#FF4A6FE3", StrokeWidth = 4, ToolTip = "Sample polyline · Select to move, resize, rotate or blink" },
            new() { Id = "direction", Kind = Map2DItemKind.Line, X = 300, Y = 600, Width = 200, Height = 90, Stroke = "#FF008878", StrokeWidth = 5, Rotation = -20 }
        ] };
        foreach (var item in document.Items) item.FontFamily = "Segoe UI";
        _alarmItemID = null;
        AlarmStatus.Text = "No simulated alarm";
        Map.LoadDocument(System.Text.Json.JsonSerializer.Serialize(document));
        Map.SelectedItem = Map.Items.First(x => x.Id == "camera-1");
        Map.IsEditMode = true; EditModeBox.IsChecked = true;
        RefreshSelection(); RefreshStatus();
    }

    private static byte[] CreateFloorPlan()
    {
        using var bitmap = new SKBitmap(1400, 900);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColor.Parse("#F1F4F8"));
        using var grid = new SKPaint { Color = SKColor.Parse("#E3E8EF"), StrokeWidth = 1 };
        for (int x = 0; x < 1400; x += 50) canvas.DrawLine(x, 0, x, 900, grid);
        for (int y = 0; y < 900; y += 50) canvas.DrawLine(0, y, 1400, y, grid);
        using var rooms = new SKPaint { Color = SKColor.Parse("#FFFFFF") };
        canvas.DrawRect(70, 70, 490, 410, rooms); canvas.DrawRect(600, 70, 730, 410, rooms);
        canvas.DrawRect(70, 520, 730, 310, rooms); canvas.DrawRect(840, 520, 490, 310, rooms);
        using var wall = new SKPaint { Color = SKColor.Parse("#94A3B8"), Style = SKPaintStyle.Stroke, StrokeWidth = 10 };
        canvas.DrawRect(70, 70, 1260, 760, wall);
        canvas.DrawLine(580, 70, 580, 390, wall); canvas.DrawLine(70, 500, 440, 500, wall);
        canvas.DrawLine(540, 500, 1100, 500, wall); canvas.DrawLine(1200, 500, 1330, 500, wall);
        canvas.DrawLine(820, 500, 820, 720, wall);
        using var image = SKImage.FromBitmap(bitmap); using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private void RefreshSelection()
    {
        if (Map.SelectedItem is not { } item)
        {
            SelectionText.Text = "No selection";
            foreach (var box in new[] { XBox, YBox, WidthBox, HeightBox, RotationBox, OpacityBox, FillBox, StrokeBox, StrokeWidthBox, FontSizeBox, FontFamilyBox, TextBox, PathBox }) box.Text = "";
            LockBox.IsChecked = false;
            return;
        }
        SelectionText.Text = $"{item.Kind} / {item.Id}";
        if (item.Id == _alarmItemID) SelectionText.Text += " · SIMULATED ALARM";
        XBox.Text = Number(item.X); YBox.Text = Number(item.Y); WidthBox.Text = Number(item.Width); HeightBox.Text = Number(item.Height);
        RotationBox.Text = Number(item.Rotation); OpacityBox.Text = Number(item.Opacity);
        FillBox.Text = item.Fill; StrokeBox.Text = item.Stroke; StrokeWidthBox.Text = Number(item.StrokeWidth);
        FontSizeBox.Text = Number(item.FontSize); FontFamilyBox.Text = item.FontFamily; TextBox.Text = item.Text; PathBox.Text = item.PathData ?? ""; LockBox.IsChecked = item.IsLocked;
    }

    private void RefreshStatus()
    {
        if (!_initialized) return;
        EditorProperties.Visibility = Map.IsEditMode ? Visibility.Visible : Visibility.Collapsed;
        StatusText.Text = $"{(Map.IsEditMode ? "Editing" : "Monitoring (read-only)")}  ·  {Map.Zoom:P0}  ·  {Map.Items.Count} items" + (Map.IsDrawingPolyline ? "  ·  Drawing polyline" : "");
        FinishLineButton.IsEnabled = CancelLineButton.IsEnabled = Map.IsDrawingPolyline && Map.IsEditMode;
        UndoButton.IsEnabled = Map.CanUndo && Map.IsEditMode; RedoButton.IsEnabled = Map.CanRedo && Map.IsEditMode;
    }
    private static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    private static double Parse(string value) => double.Parse(value, CultureInfo.InvariantCulture);
    private void Run(Action action)
    {
        try { action(); RefreshStatus(); }
        catch (Exception error) { EventLog.Text = $"Error: {error.Message}"; }
    }
    private static OpenFileDialog ImageDialog() => new() { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.webp|All files|*.*" };

    private void Background_Click(object sender, RoutedEventArgs e) => Run(() => { var dialog = ImageDialog(); if (dialog.ShowDialog(this) == true) Map.SetBackgroundImage(File.ReadAllBytes(dialog.FileName)); });
    private void ClearBackground_Click(object sender, RoutedEventArgs e) => Run(() => Map.SetBackgroundImage(null));
    private void Add_Click(object sender, RoutedEventArgs e) => Run(() =>
    {
        if (!Map.IsEditMode) return;
        var point = Map.ViewToDocument(new Point(Map.ActualWidth / 2, Map.ActualHeight / 2));
        var kind = KindBox.SelectedIndex switch { 1 => Map2DItemKind.Ellipse, 2 => Map2DItemKind.Line, 3 => Map2DItemKind.Polygon, 4 => Map2DItemKind.Text, 5 => Map2DItemKind.Path, 6 => Map2DItemKind.Polyline, _ => Map2DItemKind.Rectangle };
        Map.CancelPolyline();
        if (kind == Map2DItemKind.Polyline) { Map.BeginPolyline(); return; }
        Map.AddItem(new Map2DItem { Kind = kind, X = Math.Max(0, point.X - 70), Y = Math.Max(0, point.Y - 45), Width = 140, Height = 90,
            Text = "Sample text", FontFamily = "Segoe UI", PathData = kind == Map2DItemKind.Path ? CameraPath : null, Fill = kind == Map2DItemKind.Text ? "#FF334155" : "#6638BDF8" });
        Map.Focus();
    });
    private void FinishLine_Click(object sender, RoutedEventArgs e) => Run(() => Map.CompletePolyline());
    private void CancelLine_Click(object sender, RoutedEventArgs e) => Run(Map.CancelPolyline);
    private void Image_Click(object sender, RoutedEventArgs e) => Run(() =>
    {
        Map.CancelPolyline();
        if (!Map.IsEditMode) return;
        var dialog = ImageDialog(); if (dialog.ShowDialog(this) != true) return;
        byte[] bytes = File.ReadAllBytes(dialog.FileName);
        using var stream = new SKMemoryStream(bytes);
        using var image = SKCodec.Create(stream) ?? throw new InvalidDataException("The image could not be loaded.");
        double width = Math.Min(240, image.Info.Width), height = width * image.Info.Height / image.Info.Width;
        var point = Map.ViewToDocument(new Point(Map.ActualWidth / 2, Map.ActualHeight / 2));
        Map.AddItem(new Map2DItem { Kind = Map2DItemKind.Image, ImageData = Convert.ToBase64String(bytes), X = point.X - width / 2, Y = point.Y - height / 2, Width = width, Height = height, StrokeWidth = 0 });
    });
    private void Apply_Click(object sender, RoutedEventArgs e) => Run(() =>
    {
        if (!Map.IsEditMode) return;
        // Parse all fields before editing the selected item.
        double x = Parse(XBox.Text), y = Parse(YBox.Text), width = Parse(WidthBox.Text), height = Parse(HeightBox.Text),
            rotation = Parse(RotationBox.Text), opacity = Parse(OpacityBox.Text), strokeWidth = Parse(StrokeWidthBox.Text), fontSize = Parse(FontSizeBox.Text);
        Map.UpdateSelected(item => { item.X = x; item.Y = y; item.Width = width; item.Height = height; item.Rotation = rotation;
            item.Opacity = opacity; item.Fill = FillBox.Text; item.Stroke = StrokeBox.Text; item.StrokeWidth = strokeWidth;
            item.FontSize = fontSize; item.FontFamily = FontFamilyBox.Text; item.Text = TextBox.Text; item.PathData = PathBox.Text; item.IsLocked = LockBox.IsChecked == true; });
    });
    private void Save_Click(object sender, RoutedEventArgs e) => Run(() => { var dialog = new SaveFileDialog { Filter = "OPNX 2D Map|*.opnxmap", DefaultExt = ".opnxmap" }; if (dialog.ShowDialog(this) == true) { Map.CompletePolyline(); File.WriteAllText(dialog.FileName, Map.SaveDocument()); } });
    private void Load_Click(object sender, RoutedEventArgs e) => Run(() => { var dialog = new OpenFileDialog { Filter = "OPNX 2D Map|*.opnxmap|JSON|*.json" }; if (dialog.ShowDialog(this) == true) { Map.LoadDocument(File.ReadAllText(dialog.FileName)); _alarmItemID = null; AlarmStatus.Text = "No simulated alarm"; RefreshSelection(); } });
    private void Fit_Click(object sender, RoutedEventArgs e) => Map.FitToView();
    private void ResetView_Click(object sender, RoutedEventArgs e) => Map.ResetView();
    private void ZoomIn_Click(object sender, RoutedEventArgs e) => Map.ZoomAt(1.25, new Point(Map.ActualWidth / 2, Map.ActualHeight / 2));
    private void ZoomOut_Click(object sender, RoutedEventArgs e) => Map.ZoomAt(.8, new Point(Map.ActualWidth / 2, Map.ActualHeight / 2));
    private void Mode_Changed(object sender, RoutedEventArgs e) { if (_initialized) { Map.IsEditMode = EditModeBox.IsChecked == true; RefreshStatus(); } }
    private void Demo_Click(object sender, RoutedEventArgs e) => Run(CreateDemo);
    private void Undo_Click(object sender, RoutedEventArgs e) { if (Map.IsEditMode) Map.Undo(); }
    private void Redo_Click(object sender, RoutedEventArgs e) { if (Map.IsEditMode) Map.Redo(); }
    private void Delete_Click(object sender, RoutedEventArgs e) { if (Map.IsEditMode) Map.DeleteSelected(); }
    private void Front_Click(object sender, RoutedEventArgs e) { if (Map.IsEditMode) Map.MoveSelectedInOrder(true); }
    private void Back_Click(object sender, RoutedEventArgs e) { if (Map.IsEditMode) Map.MoveSelectedInOrder(false); }
    private void SimulateAlarm_Click(object sender, RoutedEventArgs e) => Run(() =>
    {
        var item = Map.Items.FirstOrDefault(x => x.Id == (AlarmTargetBox.SelectedItem as string))
            ?? throw new InvalidOperationException("The demo device is not present. Reset the demo or choose another target.");
        ClearAlarm_Click(sender, e);
        EditModeBox.IsChecked = false;
        Map.IsEditMode = false;
        _alarmItemID = item.Id;
        Map.SetItemBlinking(item.Id, true);
        Map.SelectedItem = item;
        AlarmStatus.Text = $"SIMULATED ALARM · {item.Id}";
        EventLog.Text = "Generated alarm only; no camera, sensor or VMS server is connected. Select the device to inspect; Clear alarm acknowledges this demo.";
        RefreshSelection();
    });
    private void ClearAlarm_Click(object sender, RoutedEventArgs e)
    {
        if (_alarmItemID != null) Map.SetItemBlinking(_alarmItemID, false);
        _alarmItemID = null;
        AlarmStatus.Text = "No simulated alarm";
        RefreshSelection();
    }

    private void Blink_Click(object sender, RoutedEventArgs e) { if (Map.SelectedItem is { } item) Map.SetItemBlinking(item.Id, !item.IsBlinking); }

    // Runs in the sample's WPF dispatcher, without introducing a separate test project.
    private void VerifyControl()
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        string original = Map.SaveDocument();
        Map.LoadDocument(original); Require(Map.SaveDocument() == original, "Document round trip changed data.");
        var camera = Map.Items.First(x => x.Id == "camera-1"); Map.SelectedItem = camera;
        Map.UpdateSelected(x => x.X += 50); Require(Map.SelectedItem!.X == camera.X, "Property update failed.");
        Map.Undo(); Require(Map.Items.First(x => x.Id == camera.Id).X == 445, "Undo failed.");
        Map.Redo(); Require(Map.Items.First(x => x.Id == camera.Id).X == 495, "Redo failed.");
        var anchor = new Point(240, 180); Point before = Map.ViewToDocument(anchor); Map.ZoomAt(1.7, anchor);
        Require((Map.ViewToDocument(anchor) - before).Length < .00001, "Zoom anchor drifted.");
        Map.SelectedItem = Map.Items.First(x => x.Id == camera.Id);
        var selected = Map.SelectedItem!;
        Point center = Map.DocumentToView(new Point(selected.X + selected.Width / 2, selected.Y + selected.Height / 2));
        Require(Map.HitTestItem(center)?.Id == camera.Id, "Rotated path hit test failed.");
        string stable = Map.SaveDocument();
        try { Map.LoadDocument("{\"Version\":99}"); throw new InvalidOperationException("Invalid version was accepted."); }
        catch (InvalidDataException) { Require(Map.SaveDocument() == stable, "Invalid load changed the document."); }
        try { Map.UpdateSelected(x => x.Width = -1); throw new InvalidOperationException("Invalid geometry was accepted."); }
        catch (InvalidDataException) { Require(Map.SaveDocument() == stable, "Invalid property edit changed the document."); }
        Map.SetItemBlinking(camera.Id, true); Require(Map.SelectedItem!.IsBlinking, "Blink did not start.");
        Map.SetItemBlinking(camera.Id, false);
        Map.UpdateSelected(x => x.IsLocked = true);
        string locked = Map.SaveDocument();
        try { Map.UpdateSelected(x => x.X += 1); throw new InvalidDataException("Locked item moved."); }
        catch (InvalidOperationException) { Require(Map.SaveDocument() == locked, "Locked edit changed the document."); }
        Map.UpdateSelected(x => x.IsLocked = false);
        var image = new Map2DItem { Kind = Map2DItemKind.Image, ImageData = Convert.ToBase64String(CreateFloorPlan()), X = 10, Y = 10 };
        Map.AddItem(image); string embedded = Map.SaveDocument(); Map.LoadDocument(embedded);
        Require(Map.Items.Any(x => x.Id == image.Id && x.ImageData == image.ImageData), "Embedded image did not survive loading.");
        Map.SelectedItem = Map.Items.First(x => x.Id == image.Id); Map.DeleteSelected();
        Require(Map.Items.All(x => x.Id != image.Id), "Delete failed."); Map.Undo(); Require(Map.Items.Any(x => x.Id == image.Id), "Delete undo failed.");
        // Exercise the same toolbar path used for interactive point-by-point drawing.
        KindBox.SelectedIndex = 6; Add_Click(this, new RoutedEventArgs());
        Require(Map.IsDrawingPolyline && FinishLineButton.IsEnabled, "Polyline tool did not start.");
        Map.AddPolylinePoint(new Point(100, 100)); Map.AddPolylinePoint(new Point(300, 100)); Map.AddPolylinePoint(new Point(300, 300));
        FinishLine_Click(this, new RoutedEventArgs());
        var line = Map.SelectedItem!; string lineID = line.Id;
        Require(!Map.IsDrawingPolyline && line.Kind == Map2DItemKind.Polyline && line.Points?.Length == 3, "Polyline completion failed.");
        Require(Map.HitTestItem(Map.DocumentToView(new Point(200, 100)))?.Id == lineID, "Polyline stroke was not clickable.");
        Require(Map.HitTestItem(Map.DocumentToView(new Point(200, 200)))?.Id != lineID, "Empty polyline bounds intercepted clicks.");
        Map.Undo(); Require(Map.Items.All(x => x.Id != lineID), "Polyline was not one undo step.");
        Map.Redo(); Require(Map.Items.Any(x => x.Id == lineID), "Polyline redo failed.");
        string withLine = Map.SaveDocument(); Map.LoadDocument(withLine);
        Require(Map.Items.Single(x => x.Id == lineID).Points?.Length == 3, "Polyline vertices did not survive save/load.");
        Map.SelectedItem = Map.Items.Single(x => x.Id == lineID);
        Map.UpdateSelected(x => { x.Width *= 2; x.Rotation = 30; });
        Require(Map.SelectedItem!.Rotation == 30 && Map.SelectedItem.Points?.Length == 3, "Polyline geometry editing failed.");
        string beforeCancel = Map.SaveDocument();
        Map.BeginPolyline(); Map.AddPolylinePoint(new Point(40, 40)); CancelLine_Click(this, new RoutedEventArgs());
        Require(!Map.IsDrawingPolyline && Map.SaveDocument() == beforeCancel, "Cancel drawing changed the document.");
        Map.BeginPolyline(); Map.AddPolylinePoint(new Point(50, 400)); Map.AddPolylinePoint(new Point(350, 400));
        var horizontal = Map.CompletePolyline()!;
        Require(horizontal.Height > 0 && horizontal.Points?.Length == 2, "Horizontal polyline failed.");
        Map.BeginPolyline(); Map.AddPolylinePoint(new Point(500, 100)); Map.AddPolylinePoint(new Point(500, 400));
        Require(Map.CompletePolyline()!.Width > 0, "Vertical polyline failed.");
        Map.BeginPolyline(); Map.AddPolylinePoint(new Point(20, 20)); Map.IsEditMode = false;
        Require(!Map.IsDrawingPolyline && !FinishLineButton.IsEnabled, "Read mode did not cancel drawing.");
        Map.IsEditMode = true; KindBox.SelectedIndex = 0;
    }
    #endregion
}
