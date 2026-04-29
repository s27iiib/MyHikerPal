using assessment2526.Models;
using System.Collections.ObjectModel;

namespace assessment2526.Views;

/* Manages the display and navigation of captured hiking photographs */
public partial class GalleryPage : ContentPage
{
    /* Initialises a static collection to synchronise photos across different pages of the application */
    public static ObservableCollection<TrailPhoto> CapturedPhotos { get; set; } = new();

    public GalleryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        /* Assigns the photo collection to the user interface element for displaying */
        PhotosCollection.ItemsSource = CapturedPhotos;
    }

    /* Processes selection events to navigate the user to a detailed view of a specific photograph */
    private async void OnPhotoTapped(object sender, EventArgs e)
    {
        var image = sender as Image;
        var selectedPhoto = image?.BindingContext as TrailPhoto;

        /* ensures the selected photo data is available for secure displaying during navigation */
        if (selectedPhoto != null)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "SelectedPhoto", selectedPhoto }
            };

            await Shell.Current.GoToAsync("PhotoDetailPage", navigationParameter);
        }
    }

    /*  returning to the previous screen in the navigation  */
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}