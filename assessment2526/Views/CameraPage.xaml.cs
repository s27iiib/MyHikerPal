using CommunityToolkit.Maui.Views;
using CommunityToolkit.Maui.Core;
using System.Threading;
using CommunityToolkit.Maui.Core.Primitives; 

namespace assessment2526.Views;

public partial class CameraPage : ContentPage
{
    public CameraPage()
    {
        InitializeComponent();
    }

    private async void OnSwitchCameraClicked(object sender, EventArgs e)
    {
        var allCameras = await HikerCam.GetAvailableCameras(CancellationToken.None);

        if (HikerCam.SelectedCamera?.Position == CameraPosition.Front)
        {
            HikerCam.SelectedCamera = allCameras
                .FirstOrDefault(c => c.Position == CameraPosition.Rear);
        }
        else
        {
            HikerCam.SelectedCamera = allCameras
                .FirstOrDefault(c => c.Position == CameraPosition.Front);
        }
    }

    private async void OnCaptureClicked(object sender, EventArgs e)
    {
        try
        {
            await HikerCam.CaptureImage(CancellationToken.None);

            await DisplayAlert("Success", "Photo Captured!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Capture failed: {ex.Message}", "OK");
        }
    }
    private void OnFlashClicked(object sender, EventArgs e)
    {
        HikerCam.CameraFlashMode = HikerCam.CameraFlashMode switch
        {
            CameraFlashMode.Off => CameraFlashMode.On,
            CameraFlashMode.On => CameraFlashMode.Auto,
            _ => CameraFlashMode.Off
        };

        FlashBtn.Text = $"⚡ {HikerCam.CameraFlashMode}";
        FlashIndicator.IsVisible = (HikerCam.CameraFlashMode == CameraFlashMode.On);
    }
}