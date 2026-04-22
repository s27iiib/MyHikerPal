using assessment2526.Models;
using assessment2526.Services;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Views;
using SkiaSharp;

namespace assessment2526.Views;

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
        HikerCam.MediaCaptured += OnMediaCaptured;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        HikerCam.MediaCaptured -= OnMediaCaptured;
    }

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

    private void AnalyzeImageQuality(string filePath)
    {
        try
        {
            using var original = SKBitmap.Decode(filePath);
            if (original == null) return;

            int targetWidth = 240;
            int targetHeight = (int)(original.Height * (240.0 / original.Width));
            using var bitmap = original.Resize(new SKImageInfo(targetWidth, targetHeight), SKFilterQuality.Medium);

            long edgeIntensity = 0;
            long brightnessSum = 0;
            var pixels = bitmap.Pixels;

            for (int i = 3; i < pixels.Length; i += 3)
            {
                float l1 = pixels[i - 3].GetLuminanceValue();
                float l2 = pixels[i].GetLuminanceValue();
                float diff = Math.Abs(l1 - l2);

                if (diff > 25) edgeIntensity += (long)diff;
                brightnessSum += (long)l1;
            }

            double sharpness = (double)edgeIntensity / (pixels.Length / 3.0);
            bool isBlurry = sharpness < 2.2;

            double avgBrightness = (double)brightnessSum / (pixels.Length / 3.0);
            bool isDark = avgBrightness < 55;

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

    private async void OnMediaCaptured(object? sender, MediaCapturedEventArgs e)
    {
        if (e.Media == null) return;

        string fileName = $"trail_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        try
        {
            using (var fs = File.Create(localPath))
            {
                await e.Media.CopyToAsync(fs);
            }

            AnalyzeImageQuality(localPath);

            var processor = new ImageProcessorService();
            string stampedPath = await processor.ImprintMetadataAsync(localPath);

            var newPhoto = new TrailPhoto { FilePath = stampedPath, DateTaken = DateTime.Now };

            MainThread.BeginInvokeOnMainThread(() => {
                GalleryPage.CapturedPhotos.Insert(0, newPhoto);
                GalleryThumbnail.Source = ImageSource.FromFile(stampedPath);
            });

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

    private async void OnSwitchCameraClicked(object sender, EventArgs e)
    {
        var allCameras = await HikerCam.GetAvailableCameras(CancellationToken.None);
        HikerCam.SelectedCamera = HikerCam.SelectedCamera?.Position == CameraPosition.Front
            ? allCameras.FirstOrDefault(c => c.Position == CameraPosition.Rear)
            : allCameras.FirstOrDefault(c => c.Position == CameraPosition.Front);
    }

    private async void OnGalleryClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("GalleryPage");
}

public static class SKColorExtensions
{
    public static float GetLuminanceValue(this SKColor color)
    {
        return (0.2126f * color.Red) + (0.7152f * color.Green) + (0.0722f * color.Blue);
    }
}