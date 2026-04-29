using assessment2526.Models;

namespace assessment2526.Views;

/* Manages the detailed viewing, zooming, and management of individual trail photographs */
[QueryProperty(nameof(SelectedPhoto), "SelectedPhoto")]
public partial class PhotoDetailPage : ContentPage
{
    private TrailPhoto? _selectedPhoto;

    /* Exposes the selected photo and triggers interface updates */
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

    /* Initialises the image source and configures the double tap gesture for magnification */
    private void LoadPhoto()
    {
        if (SelectedPhoto?.FilePath != null)
        {
            /* Resets the transformation properties to ensure the image displays correctly */
            BigImage.Scale = 1;
            BigImage.TranslationX = 0;
            BigImage.TranslationY = 0;

            BigImage.Source = ImageSource.FromFile(SelectedPhoto.FilePath);
            DateLabel.Text = SelectedPhoto.DateTaken.ToString("f");

            /* gesture recogniser to toggle between standard and zoomed views */
            var doubleTap = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
            doubleTap.Tapped += async (s, e) =>
            {
                if (BigImage.Scale <= 1)
                {
                    /* Magnifies the image using a smooth cubic easing animation */
                    await BigImage.ScaleTo(2.5, 250, Easing.CubicIn);
                }
                else
                {
                    /* Returns the image to its original size and centred position */
                    await BigImage.ScaleTo(1, 250, Easing.CubicOut);
                    await BigImage.TranslateTo(0, 0, 250, Easing.CubicOut);
                }
            };

            BigImage.GestureRecognizers.Clear();
            BigImage.GestureRecognizers.Add(doubleTap);
        }
    }

    /* Handles the deletion of the photograph from both the collection and local storage */
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (SelectedPhoto == null) return;

        /* Requests user confirmation before proceeding with the deletion of the file */
        bool confirm = await DisplayAlert("Delete Photo", "Are you sure you want to remove this memory?", "Yes", "No");

        if (confirm)
        {
            /* Removes the item from the shared collection to update the gallery UI */
            GalleryPage.CapturedPhotos.Remove(SelectedPhoto);

            /* Attempts to delete the physical file from the device's internal storage */
            if (File.Exists(SelectedPhoto.FilePath))
            {
                try { File.Delete(SelectedPhoto.FilePath); } catch { }
            }

            await Shell.Current.GoToAsync("..");
        }
    }

    /*  native sharing capabilities to send the photograph to other applications */
    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (SelectedPhoto?.FilePath == null) return;

        /* Opens the sharing dialogue for the selected file */
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "My Trail Photo",
            File = new ShareFile(SelectedPhoto.FilePath)
        });
    }

    /* Returns the user to the previous gallery or list view */
    private async void OnBackClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}