#if ANDROID
using Android.Content;
#endif
using SkiaSharp;
using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.Services;

public class ImageProcessorService
{
    public async Task<string> ImprintMetadataAsync(string filePath)
    {
        string locationText = "Unknown Location";
        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(3)));
            if (location != null)
                locationText = $"LAT:{location.Latitude:F4} LON:{location.Longitude:F4}";
        }
        catch { }

        string line1 = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        string line2 = locationText;

        using var input = File.OpenRead(filePath);
        using var codec = SKCodec.Create(input);
        using var bitmap = SKBitmap.Decode(codec);
        if (bitmap == null) return filePath;

        var orientedBitmap = RepairOrientation(bitmap, codec.EncodedOrigin);

        using var canvas = new SKCanvas(orientedBitmap);

        float textSize = orientedBitmap.Width / 55f;
        using var tf = SKTypeface.FromFamilyName("Courier New", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
        using var font = new SKFont(tf, textSize);

        using var paint = new SKPaint { Color = SKColors.Yellow, IsAntialias = true, Style = SKPaintStyle.Fill };
        using var shadow = new SKPaint { Color = SKColors.Black, IsAntialias = true, Style = SKPaintStyle.Fill };

        float margin = 40f;
        float lineSpacing = textSize * 1.2f;

        float x1 = orientedBitmap.Width - font.MeasureText(line1) - margin;
        float x2 = orientedBitmap.Width - font.MeasureText(line2) - margin;
        float y2 = orientedBitmap.Height - margin;
        float y1 = y2 - lineSpacing;

        canvas.DrawText(line1, x1 + 1, y1 + 1, SKTextAlign.Left, font, shadow);
        canvas.DrawText(line1, x1, y1, SKTextAlign.Left, font, paint);

        canvas.DrawText(line2, x2 + 1, y2 + 1, SKTextAlign.Left, font, shadow);
        canvas.DrawText(line2, x2, y2, SKTextAlign.Left, font, paint);

        string stampedPath = filePath.Replace(".jpg", "_stamped.jpg");
        using var image = SKImage.FromBitmap(orientedBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
        using var stream = File.OpenWrite(stampedPath);
        data.SaveTo(stream);

        orientedBitmap.Dispose();

        return stampedPath;
    }

    private SKBitmap RepairOrientation(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        SKBitmap rotated;
        switch (origin)
        {
            case SKEncodedOrigin.RightTop:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(bitmap.Height, 0);
                    canvas.RotateDegrees(90);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            case SKEncodedOrigin.BottomRight:
                rotated = new SKBitmap(bitmap.Width, bitmap.Height);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(bitmap.Width, bitmap.Height);
                    canvas.RotateDegrees(180);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            case SKEncodedOrigin.LeftBottom:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(0, bitmap.Width);
                    canvas.RotateDegrees(270);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            default:
                return bitmap.Copy();
        }
    }
}