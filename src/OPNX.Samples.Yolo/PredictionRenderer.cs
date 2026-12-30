using OPNX.AI.Detect.Yolo.Abstractions;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace OPNX.Samples.Yolo;

internal static class PredictionRenderer
{
    private static readonly Color[] Palette =
    [
        Color.FromRgb(73, 223, 177), Color.FromRgb(91, 184, 255),
        Color.FromRgb(255, 185, 73), Color.FromRgb(255, 115, 148)
    ];

    internal static BitmapSource Draw(BitmapSource image, IReadOnlyList<IPrediction> predictions)
    {
        if (predictions.Count == 0) return image;
        int width = image.PixelWidth, height = image.PixelHeight;
        double thickness = Math.Max(2, width / 650.0);
        double fontSize = Math.Clamp(width / 65.0, 14, 48);
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawImage(image, new Rect(0, 0, width, height));
            double row = 0;
            foreach (var prediction in predictions)
            {
                var box = prediction.BoundingBox;
                var color = Palette[prediction.Label.Id % Palette.Length];
                var pen = new Pen(new SolidColorBrush(color), thickness);
                var rect = new Rect(box.X, box.Y, box.Width, box.Height);
                var rotated = prediction.Geometries.OfType<OrientedBoxGeometry>().FirstOrDefault();
                if (rotated != null)
                {
                    var center = rotated.Center;
                    dc.PushTransform(new RotateTransform(rotated.AngleRadians * 180 / Math.PI, center.X, center.Y));
                    dc.DrawRectangle(null, pen, new Rect(center.X - rotated.Width / 2, center.Y - rotated.Height / 2,
                        rotated.Width, rotated.Height));
                    dc.Pop();
                }
                else if (!box.IsEmpty)
                {
                    foreach (var mask in prediction.Geometries.OfType<BitPackedMaskGeometry>())
                        DrawMask(dc, mask, rect, color);
                    dc.DrawRectangle(null, pen, rect);
                    foreach (var pose in prediction.Geometries.OfType<KeypointsGeometry>())
                        foreach (var point in pose.Points.Where(p => p.Confidence >= 0.5f))
                            dc.DrawEllipse(pen.Brush, null, new Point(point.X, point.Y), thickness * 2, thickness * 2);
                }

                var label = new FormattedText($"{prediction.Label.Name}  {prediction.Score:P1}",
                    CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"),
                    fontSize, Brushes.Black, 1);
                double x = Math.Clamp(rect.X, 0, Math.Max(0, width - label.Width - 10));
                double y = box.IsEmpty ? row : Math.Max(0, rect.Y - label.Height - 6);
                dc.DrawRectangle(pen.Brush, null, new Rect(x, y, label.Width + 10, label.Height + 6));
                dc.DrawText(label, new Point(x + 5, y + 3));
                if (box.IsEmpty) row += label.Height + 8;
            }
        }

        var result = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        result.Render(visual);
        result.Freeze();
        return result;
    }

    private static void DrawMask(DrawingContext dc, BitPackedMaskGeometry mask, Rect rect, Color color)
    {
        var pixels = new byte[checked(mask.Width * mask.Height * 4)];
        var bits = mask.Data.Span;
        for (int i = 0; i < pixels.Length / 4; i++)
        {
            if ((bits[i / 8] & (1 << (i % 8))) == 0) continue;
            pixels[i * 4] = color.B;
            pixels[i * 4 + 1] = color.G;
            pixels[i * 4 + 2] = color.R;
            pixels[i * 4 + 3] = 100;
        }
        var bitmap = BitmapSource.Create(mask.Width, mask.Height, 96, 96, PixelFormats.Bgra32, null, pixels, mask.Width * 4);
        dc.DrawImage(bitmap, new Rect(Math.Floor(rect.X), Math.Floor(rect.Y), mask.Width, mask.Height));
    }
}
