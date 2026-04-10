using assessment2526.Models;
using System.Collections.ObjectModel;

namespace assessment2526.Views;

public partial class GalleryPage : ContentPage
{
    // Using ObservableCollection ensures the UI updates automatically when items are added/removed
    public static ObservableCollection<TrailPhoto> CapturedPhotos { get; set; } = new();

    public GalleryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Refresh the source to ensure new captures show up
        PhotosCollection.ItemsSource = CapturedPhotos;
    }

    private async void OnPhotoTapped(object sender, EventArgs e)
    {
        // Identify which image was tapped
        var image = sender as Image;
        var selectedPhoto = image?.BindingContext as TrailPhoto;

        if (selectedPhoto != null)
        {
            // Prepare the photo to be sent to the Detail Page
            var navigationParameter = new Dictionary<string, object>
            {
                { "SelectedPhoto", selectedPhoto }
            };

            // Navigate to the PhotoDetailPage we created
            await Shell.Current.GoToAsync("PhotoDetailPage", navigationParameter);
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}