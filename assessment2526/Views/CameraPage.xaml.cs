using assessment2526.Models;
using assessment2526.Services;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Views;
using SkiaSharp;

namespace assessment2526.Views;

public partial class CameraPage : ContentPage
{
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
        HikerCam.CameraFlashMode = HikerCam.CameraFlashMode == CameraFlashMode.Off ? CameraFlashMode.On : CameraFlashMode.Off;
        FlashBtn.Text = HikerCam.CameraFlashMode == CameraFlashMode.On ? "⚡ ON" : "⚡ OFF";
        FlashBtn.BackgroundColor = HikerCam.CameraFlashMode == CameraFlashMode.On ? Color.FromArgb("#444") : Color.FromArgb("#222");
    }

    private async void OnSwitchCameraClicked(object sender, EventArgs e)
    {
        var allCameras = await HikerCam.GetAvailableCameras(CancellationToken.None);
        HikerCam.SelectedCamera = HikerCam.SelectedCamera?.Position == CameraPosition.Front
            ? allCameras.FirstOrDefault(c => c.Position == CameraPosition.Rear)
            : allCameras.FirstOrDefault(c => c.Position == CameraPosition.Front);
    }

    private async void OnGalleryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("GalleryPage");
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
}