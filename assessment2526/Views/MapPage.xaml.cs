using Microsoft.Maui.Maps;
using Microsoft.Maui.Controls.Maps;
using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

/* Manages the interactive map interface, route visualisation, and trail session tracking */
public partial class MapPage : ContentPage
{
    private SharedRoute? _selectedRoute;
    private readonly StepCounterService _stepService;
    private readonly AuthService _authService;
    private readonly FirebaseDbService _dbService;

    public MapPage(StepCounterService stepService, AuthService authService, SharedRoute? route = null)
    {
        InitializeComponent();
        _stepService = stepService;
        _authService = authService;
        _dbService = new FirebaseDbService();
        _selectedRoute = route;

        if (_selectedRoute != null)
        {
            RouteActionBtn.IsVisible = true;

            /* Updates the button appearance if a hiking session is already in progress */
            if (_stepService.IsTrailActive)
            {
                RouteActionBtn.Text = "FINISH HIKE";
                RouteActionBtn.BackgroundColor = Colors.Red;
                RouteActionBtn.TextColor = Colors.White;
            }

            DrawDottedRoute();
        }
    }

    /* Renders the predefined trail coordinates as a series of visual markers on the map */
    private void DrawDottedRoute()
    {
        if (_selectedRoute?.Coordinates == null) return;

        TrailMap.MapElements.Clear();
        foreach (var pos in _selectedRoute.Coordinates)
        {
            /* Creates a circular marker for each coordinate point in the trail data */
            var dot = new Circle
            {
                Center = pos,
                Radius = new Distance(8),
                FillColor = Color.FromArgb("#AAFF0000"),
                StrokeColor = Colors.White,
                StrokeWidth = 2
            };
            TrailMap.MapElements.Add(dot);
        }

        /* Centres the map camera on the starting point of the selected route */
        if (_selectedRoute.Coordinates.Count > 0)
        {
            var startPos = _selectedRoute.Coordinates[0];
            TrailMap.MoveToRegion(MapSpan.FromCenterAndRadius(startPos, Distance.FromMiles(0.5)));
        }
    }

    /* Toggles the hiking session between active and inactive states based on user interaction */
    private async void OnRouteActionClicked(object sender, EventArgs e)
    {
        if (!_stepService.IsTrailActive)
        {
            /* Commences a new hiking session and adjusts the map zoom level */
            await StartGlobalTrail();

            if (_selectedRoute?.Coordinates != null && _selectedRoute.Coordinates.Count > 0)
            {
                var startPos = _selectedRoute.Coordinates[0];
                TrailMap.MoveToRegion(MapSpan.FromCenterAndRadius(startPos, Distance.FromMiles(0.2)));
            }

            RouteActionBtn.Text = "FINISH HIKE";
            RouteActionBtn.BackgroundColor = Colors.Red;
            RouteActionBtn.TextColor = Colors.White;
        }
        else
        {
            /* Finalises the current hiking session and saves the results */
            await StopGlobalTrail();
        }
    }

    /* Initialises trail metrics and captures the starting GPS position and elevation */
    private async Task StartGlobalTrail()
    {
        /* Establishes the initial step count to calculate session-specific progress */
        _stepService.TrailStartStepBaseline = _stepService.TotalStepsToday;

        try
        {
            /* Requests high-accuracy location data for the starting point */
            var loc = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(5)));
            if (loc != null)
            {
                _stepService.StartCoords = $"{loc.Latitude:F3}, {loc.Longitude:F3}";
                _stepService.StartElevation = $"{loc.Altitude ?? 0:F0}m";
            }
        }
        catch { _stepService.StartCoords = "GPS Error"; }

        _stepService.StartTrailLogic();
        Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500));
    }

    /* Concludes the hiking session and synchronises the trail data with the cloud */
    private async Task StopGlobalTrail()
    {
        _stepService.StopTrailLogic();

        string currentUserId = _authService.Client?.User?.Uid ?? "Anonymous";

        /* Compiles all recorded session data into a single record for storage */
        var hikeToSave = new TrailSession
        {
            UserId = currentUserId,
            Steps = _stepService.TrailSteps,
            Time = _stepService.TrailTime,
            Distance = _stepService.TrailDistance,
            StartLocation = _stepService.StartCoords,
            Elevation = _stepService.StartElevation,
            Date = DateTime.Now
        };

        try
        {
            /* Attempts to store the hiking record to the Firebase database */
            await _dbService.SaveTrailAsync(hikeToSave);
            await DisplayAlert("Hike Saved", "Navigation finished!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sync Error", ex.Message, "OK");
        }

        _stepService.ResetTrailStats();
        await Navigation.PopAsync();
    }

    /* Centres the map view on the user's current physical location */
    private async void OnLocateMeClicked(object sender, EventArgs e)
    {
        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Medium));
            if (location != null)
            {
                TrailMap.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromMiles(0.5)));
            }
        }
        catch { await DisplayAlert("Error", "Unable to get location", "OK"); }
    }
}