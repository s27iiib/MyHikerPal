using Microsoft.Maui.Maps;
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace assessment2526.Views;

public partial class MapPage : ContentPage
{
    public MapPage()
    {
        InitializeComponent();

        var initialLocation = new Microsoft.Maui.Devices.Sensors.Location(37.8651, -119.5383);
        var mapSpan = Microsoft.Maui.Maps.MapSpan.FromCenterAndRadius(initialLocation, Microsoft.Maui.Maps.Distance.FromMiles(2));
        TrailMap.MoveToRegion(mapSpan);
    }

    private async void OnLocateMeClicked(object sender, EventArgs e) // Must match XAML Clicked="OnLocateMeClicked"
    {
        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));
            if (location != null)
            {
                var mapSpan = Microsoft.Maui.Maps.MapSpan.FromCenterAndRadius(location, Microsoft.Maui.Maps.Distance.FromMiles(0.5));
                TrailMap.MoveToRegion(mapSpan);
            }
        }
        catch (Exception) // Removed 'ex' to fix your "variable never used" warning
        {
            await DisplayAlert("Error", "Unable to get location", "OK");
        }
    }
}