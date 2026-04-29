using assessment2526.Models;
using assessment2526.Services;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Views;
using SkiaSharp;

namespace assessment2526.Views;

/* Manages camera functionality including image capture, quality analysis, and cloud synchronisation */
public partial class CameraPage : ContentPage
{
    private bool _isAutoFlashEnabled = false;

    public CameraPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        /* Registers the event handler for captured media when the page becomes visible */
        HikerCam.MediaCaptured += OnMediaCaptured;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        /* Unregisters the event handler to prevent memory leaks and redundant processing */
        HikerCam.MediaCaptured -= OnMediaCaptured;
    }

    /* Cycles through available flash modes and updates the user interface state */
    private void OnFlashClicked(object sender, EventArgs e)
    {
        if (HikerCam.CameraFlashMode == CameraFlashMode.Off)
        {
            HikerCam.CameraFlashMode = CameraFlashMode.On;
            FlashBtn.Text = "⚡ ON";
            _isAutoFlashEnabled = false;
            AutoFlashLabel.IsVisible = false;
            LowLightIndicator.IsVisible = false;
        }
        else if (HikerCam.CameraFlashMode == CameraFlashMode.On)
        {
            _isAutoFlashEnabled = true;
            AutoFlashLabel.IsVisible = true;
            FlashBtn.Text = "⚡ AUTO";
        }
        else
        {
            HikerCam.CameraFlashMode = CameraFlashMode.Off;
            FlashBtn.Text = "⚡ OFF";
            _isAutoFlashEnabled = false;
            AutoFlashLabel.IsVisible = false;
            LowLightIndicator.IsVisible = false;
        }
    }

    /* Triggers the image capture process with a visual feedback */
    private async void OnCaptureClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is VisualElement shutter)
            {
                await shutter.ScaleTo(0.9, 50);
                await shutter.ScaleTo(1.0, 50);
            }
            await HikerCam.CaptureImage(CancellationToken.None);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    /* Processes the bitmap to evaluate clarity and lighting levels for user feedback */
    private void AnalyzeImageQuality(string filePath)
    {
        try
        {
            using var original = SKBitmap.Decode(filePath);
            if (original == null) return;

            /* Resizes the image to a standard width to ensure consistent analysis performance */
            int targetWidth = 340;
            int targetHeight = (int)(original.Height * (340.0 / original.Width));
            using var bitmap = original.Resize(new SKImageInfo(targetWidth, targetHeight), SKFilterQuality.Medium);

            long edgeIntensity = 0;
            long brightnessSum = 0;
            var pixels = bitmap.Pixels;

            /* Loops through pixel data to compare adjacent luminance values for edge detection */
            for (int i = 3; i < pixels.Length; i += 3)
            {
                float l1 = pixels[i - 3].GetLuminanceValue();
                float l2 = pixels[i].GetLuminanceValue();
                float diff = Math.Abs(l1 - l2);

                /* Accumulates high-contrast differences to determine image sharpness */
                if (diff > 25) edgeIntensity += (long)diff;
                brightnessSum += (long)l1;
            }

            /* Computes final metrics to identify blurry or under-exposed photographs */
            double sharpness = (double)edgeIntensity / (pixels.Length / 3.0);
            bool isBlurry = sharpness < 2.2;

            double avgBrightness = (double)brightnessSum / (pixels.Length / 3.0);
            bool isDark = avgBrightness < 55;

            /* Updates UI elements and camera settings on the main thread */
            MainThread.BeginInvokeOnMainThread(() => {
                BlurWarningLabel.IsVisible = isBlurry;
                if (_isAutoFlashEnabled)
                {
                    LowLightIndicator.IsVisible = isDark;
                    HikerCam.CameraFlashMode = isDark ? CameraFlashMode.On : CameraFlashMode.Off;
                }
            });
        }
        catch { }
    }

    /* Processes the captured media by saving local files and initiating background cloud uploads */
    private async void OnMediaCaptured(object? sender, MediaCapturedEventArgs e)
    {
        if (e.Media == null) return;

        string fileName = $"trail_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        try
        {
            /* Persists the captured stream to local application storage */
            using (var fs = File.Create(localPath))
            {
                await e.Media.CopyToAsync(fs);
            }

            AnalyzeImageQuality(localPath);

            /* Applies metadata overlays such as timestamps or location data to the image */
            var processor = new ImageProcessorService();
            string stampedPath = await processor.ImprintMetadataAsync(localPath);

            var newPhoto = new TrailPhoto { FilePath = stampedPath, DateTaken = DateTime.Now };

            /* Updates the gallery interface and thumbnail preview on the UI corner */
            MainThread.BeginInvokeOnMainThread(() => {
                GalleryPage.CapturedPhotos.Insert(0, newPhoto);
                GalleryThumbnail.Source = ImageSource.FromFile(stampedPath);
            });

            /* Offloads database and cloud storage operations to a background task */
            _ = Task.Run(async () => {
                try
                {
                    var dbService = new FirebaseDbService();
                    string cloudUrl = await dbService.UploadPhotoAsync(stampedPath);
                    newPhoto.FirebaseUrl = cloudUrl;
                    await dbService.SavePhotoRecordAsync(newPhoto, "Hiker_User_1");
                }
                catch { }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    /* Toggles between the front and rear camera lenses based on availability */
    private async void OnSwitchCameraClicked(object sender, EventArgs e)
    {
        var allCameras = await HikerCam.GetAvailableCameras(CancellationToken.None);
        HikerCam.SelectedCamera = HikerCam.SelectedCamera?.Position == CameraPosition.Front
            ? allCameras.FirstOrDefault(c => c.Position == CameraPosition.Rear)
            : allCameras.FirstOrDefault(c => c.Position == CameraPosition.Front);
    }

    /* Redirects the user to the gallery view */
    private async void OnGalleryClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("GalleryPage");
}

/* Helper methods for colour and luminance calculations */
public static class SKColorExtensions
{
    /* Calculates brightness using standard luminance weighting for digital displays */
    public static float GetLuminanceValue(this SKColor color)
    {
        return (0.2126f * color.Red) + (0.7152f * color.Green) + (0.0722f * color.Blue);
    }
}