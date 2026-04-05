using Microsoft.Maui.Media; 

namespace assessment2526.Views; 

public partial class CameraPage : ContentPage
{
    public CameraPage()
    {
        InitializeComponent();
    }

    private async void OnTakeDataPhotoClicked(object sender, EventArgs e)
    {
        try
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                    using Stream sourceStream = await photo.OpenReadAsync();
                    using FileStream localFileStream = File.OpenWrite(localFilePath);
                    await sourceStream.CopyToAsync(localFileStream);

                    CapturedImage.Source = ImageSource.FromFile(localFilePath);
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Camera failed: {ex.Message}", "OK");
        }
    }
}