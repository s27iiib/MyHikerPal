using Microsoft.Maui.Maps;
using Microsoft.Maui.Controls.Maps;
using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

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

            if (_stepService.IsTrailActive)
            {
                RouteActionBtn.Text = "FINISH HIKE";
                RouteActionBtn.BackgroundColor = Colors.Red;
                RouteActionBtn.TextColor = Colors.White;
            }
            else
            {
                RouteActionBtn.Text = "START NAVIGATION";
                RouteActionBtn.BackgroundColor = Color.FromArgb("#FFD700"); 
                RouteActionBtn.TextColor = Colors.Black;
            }

            DrawDottedRoute();
        }
    }

    private void DrawDottedRoute()
    {
        if (_selectedRoute?.Coordinates == null) return;

        TrailMap.MapElements.Clear();
        foreach (var pos in _selectedRoute.Coordinates)
        {
            var dot = new Circle
            {
                Center = pos,
                Radius = new Distance(5),
                FillColor = Color.FromArgb("#AAFFD700"), 
                StrokeColor = Colors.White,
                StrokeWidth = 1
            };
            TrailMap.MapElements.Add(dot);
        }

        if (_selectedRoute.Coordinates.Count > 0)
        {
            var startPos = _selectedRoute.Coordinates[0];
            TrailMap.MoveToRegion(MapSpan.FromCenterAndRadius(startPos, Distance.FromMiles(0.5)));
        }
    }

    private async void OnRouteActionClicked(object sender, EventArgs e)
    {
        if (!_stepService.IsTrailActive)
        {
            await StartGlobalTrail();
            RouteActionBtn.Text = "FINISH HIKE";
            RouteActionBtn.BackgroundColor = Colors.Red;
            RouteActionBtn.TextColor = Colors.White;
        }
        else
        {
            await StopGlobalTrail();

            RouteActionBtn.Text = "START NAVIGATION";
            RouteActionBtn.BackgroundColor = Color.FromArgb("#FFD700");
            RouteActionBtn.TextColor = Colors.Black;
        }
    }

    private async Task StartGlobalTrail()
    {
        _stepService.TrailStartStepBaseline = _stepService.TotalStepsToday;

        try
        {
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

    private async Task StopGlobalTrail()
    {
        _stepService.StopTrailLogic();

        string currentUserId = _authService.Client?.User?.Uid ?? "Anonymous";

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
            await _dbService.SaveTrailAsync(hikeToSave);
            await DisplayAlert("Hike Saved", "Navigation finished and synced!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sync Error", ex.Message, "OK");
        }

        _stepService.ResetTrailStats();
        await Navigation.PopAsync();
    }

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