#if ANDROID
using Android.Content;
#endif
using SkiaSharp;
using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.Services;

public class ImageProcessorService
{
    /*  the process of capturing metadata and drawing it onto the photograph */
    public async Task<string> ImprintMetadataAsync(string filePath)
    {
        string locationText = "Unknown Location";
        try
        {
            /* Attempts to retrieve coordinates of the device for the watermark */
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(3)));
            if (location != null)
                locationText = $"LAT:{location.Latitude:F4} LON:{location.Longitude:F4}";
        }
        catch { }

        string line1 = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        string line2 = locationText;

        /* Initialises the SkiaSharp bitmap from the local file path */
        using var input = File.OpenRead(filePath);
        using var codec = SKCodec.Create(input);
        using var bitmap = SKBitmap.Decode(codec);
        if (bitmap == null) return filePath;

        /* Adjusts the bitmap rotation based on the original photo metadata to ensure correct display */
        var orientedBitmap = RepairOrientation(bitmap, codec.EncodedOrigin);

        using var canvas = new SKCanvas(orientedBitmap);

        /* Calculates proportional text size and configures the typography style */
        float textSize = orientedBitmap.Width / 55f;
        using var tf = SKTypeface.FromFamilyName("Courier New", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
        using var font = new SKFont(tf, textSize);

        /* Defines the colour and effect settings for the text and its shadow for better legibility */
        using var paint = new SKPaint { Color = SKColors.Yellow, IsAntialias = true, Style = SKPaintStyle.Fill };
        using var shadow = new SKPaint { Color = SKColors.Black, IsAntialias = true, Style = SKPaintStyle.Fill };

        float margin = 40f;
        float lineSpacing = textSize * 1.2f;

        /* Determines the precise coordinates for right aligned text placement */
        float x1 = orientedBitmap.Width - font.MeasureText(line1) - margin;
        float x2 = orientedBitmap.Width - font.MeasureText(line2) - margin;
        float y2 = orientedBitmap.Height - margin;
        float y1 = y2 - lineSpacing;

        /* Draws the shadow and primary text layers onto the image canvas */
        canvas.DrawText(line1, x1 + 1, y1 + 1, SKTextAlign.Left, font, shadow);
        canvas.DrawText(line1, x1, y1, SKTextAlign.Left, font, paint);

        canvas.DrawText(line2, x2 + 1, y2 + 1, SKTextAlign.Left, font, shadow);
        canvas.DrawText(line2, x2, y2, SKTextAlign.Left, font, paint);

        /* Encodes the processed bitmap as a new JPEG file and saves it to the storage directory */
        string stampedPath = filePath.Replace(".jpg", "_stamped.jpg");
        using var image = SKImage.FromBitmap(orientedBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
        using var stream = File.OpenWrite(stampedPath);
        data.SaveTo(stream);

        orientedBitmap.Dispose();

        return stampedPath;
    }

    /* Corrects the pixel orientation of the bitmap based on the data from image sensor*/
    private SKBitmap RepairOrientation(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        SKBitmap rotated;
        switch (origin)
        {
            /* Handles 90 degree clockwise rotation */
            case SKEncodedOrigin.RightTop:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(bitmap.Height, 0);
                    canvas.RotateDegrees(90);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            /* Handles 180 degree rotation */
            case SKEncodedOrigin.BottomRight:
                rotated = new SKBitmap(bitmap.Width, bitmap.Height);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(bitmap.Width, bitmap.Height);
                    canvas.RotateDegrees(180);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            /* print 270 degree clockwise rotation requirements */
            case SKEncodedOrigin.LeftBottom:
                rotated = new SKBitmap(bitmap.Height, bitmap.Width);
                using (var canvas = new SKCanvas(rotated))
                {
                    canvas.Translate(0, bitmap.Width);
                    canvas.RotateDegrees(270);
                    canvas.DrawBitmap(bitmap, 0, 0);
                }
                return rotated;
            /* Returns a standard copy if no orientation correction is needed */
            default:
                return bitmap.Copy();
        }
    }
}