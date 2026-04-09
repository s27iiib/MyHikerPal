using assessment2526.Models;

namespace assessment2526.Views;

public partial class GalleryPage : ContentPage
{
    public static List<TrailPhoto> CapturedPhotos { get; set; } = new();

    public GalleryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        PhotosCollection.ItemsSource = null;
        PhotosCollection.ItemsSource = CapturedPhotos;
    }

    private async void OnPhotoTapped(object sender, EventArgs e)
    {
    }
}