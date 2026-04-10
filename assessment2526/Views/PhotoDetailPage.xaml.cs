using assessment2526.Models;

namespace assessment2526.Views;

[QueryProperty(nameof(SelectedPhoto), "SelectedPhoto")]
public partial class PhotoDetailPage : ContentPage
{
    private TrailPhoto? _selectedPhoto;

    public TrailPhoto? SelectedPhoto
    {
        get => _selectedPhoto;
        set
        {
            _selectedPhoto = value;
            OnPropertyChanged();
            LoadPhoto();
        }
    }

    public PhotoDetailPage()
    {
        InitializeComponent();
    }

    private void LoadPhoto()
    {
        if (SelectedPhoto?.FilePath != null)
        {
            BigImage.Scale = 1;
            BigImage.TranslationX = 0;
            BigImage.TranslationY = 0;

            BigImage.Source = ImageSource.FromFile(SelectedPhoto.FilePath);
            DateLabel.Text = SelectedPhoto.DateTaken.ToString("f");

            var doubleTap = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
            doubleTap.Tapped += async (s, e) =>
            {
                if (BigImage.Scale <= 1)
                {
                    await BigImage.ScaleTo(2.5, 250, Easing.CubicIn);
                }
                else
                {
                    await BigImage.ScaleTo(1, 250, Easing.CubicOut);
                    await BigImage.TranslateTo(0, 0, 250, Easing.CubicOut);
                }
            };

            BigImage.GestureRecognizers.Clear();
            BigImage.GestureRecognizers.Add(doubleTap);
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (SelectedPhoto == null) return;

        bool confirm = await DisplayAlert("Delete Photo", "Are you sure you want to remove this memory?", "Yes", "No");

        if (confirm)
        {
            GalleryPage.CapturedPhotos.Remove(SelectedPhoto);

            if (File.Exists(SelectedPhoto.FilePath))
            {
                try { File.Delete(SelectedPhoto.FilePath); } catch { }
            }

            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (SelectedPhoto?.FilePath == null) return;

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "My Trail Photo",
            File = new ShareFile(SelectedPhoto.FilePath)
        });
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}