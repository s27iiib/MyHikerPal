using assessment2526.Services;
using assessment2526.Models;
using System.Diagnostics;

namespace assessment2526.Views;

public partial class TrailSessionPage : ContentPage
{
    private readonly StepCounterService _stepService;
    private readonly AuthService _authService;
    private readonly FirebaseDbService _dbService;

    public TrailSessionPage(StepCounterService stepService, AuthService authService)
    {
        InitializeComponent();
        _stepService = stepService;
        _authService = authService;
        _dbService = new FirebaseDbService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        /* Attaches a listener to update the display whenever trail statistics change */
        _stepService.TrailDataUpdated += OnTrailDataUpdated;
        RefreshUI();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        /* Removes the listener to prevent unnecessary background UI updates */
        _stepService.TrailDataUpdated -= OnTrailDataUpdated;
    }

    private void OnTrailDataUpdated(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() => RefreshUI());
    }

    /* Updates all visual labels and button states based on current activity status */
    private void RefreshUI()
    {
        TimerLabel.Text = _stepService.TrailTime;
        TrailStepsLabel.Text = _stepService.TrailSteps.ToString("N0");
        DistanceLabel.Text = $"{_stepService.TrailDistance:F2} km";
        StartLocationLabel.Text = _stepService.StartCoords;
        ElevationLabel.Text = _stepService.StartElevation;

        /* Adjusts the primary action button style based on whether a hike is currently active */
        if (_stepService.IsTrailActive)
        {
            ActionButton.Text = "STOP & SAVE";
            ActionButton.BackgroundColor = Colors.Red;
            StatusLabel.Text = "HIKE IN PROGRESS";
        }
        else
        {
            ActionButton.Text = "START TRAIL";
            ActionButton.BackgroundColor = Color.FromArgb("#2ECC71");
            StatusLabel.Text = "READY TO HIKE";
        }
    }

    /* Determines whether to initiate or conclude a trail session based on current state */
    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (!_stepService.IsTrailActive)
            await StartTrail();
        else
            await StopTrail();
    }

    /* baseline metrics and captures initial GPS data to start recording a hike */
    private async Task StartTrail()
    {
        /* Records the current step count to measure progress from this point forward */
        _stepService.TrailStartStepBaseline = _stepService.TotalStepsToday;

        try
        {
            /* Requests precise geographic coordinates and altitude from the device sensors */
            var loc = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(5)));
            if (loc != null)
            {
                _stepService.StartCoords = $"{loc.Latitude:F3}, {loc.Longitude:F3}";
                _stepService.StartElevation = $"{loc.Altitude ?? 0:F0}m";
            }
        }
        catch
        {
            _stepService.StartCoords = "GPS Error";
        }

        _stepService.StartTrailLogic();
        RefreshUI();
    }

    /* Stops the recording process and uploads the compiled session statistics to the database */
    private async Task StopTrail()
    {
        _stepService.StopTrailLogic();

        string currentUserId = _authService.Client?.User?.Uid ?? "Anonymous";

        /* Creates a data model representing the completed hiking session */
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
            /* Attempts to upload the trail data to the cloud storage service */
            await _dbService.SaveTrailAsync(hikeToSave);
            await DisplayAlert("Hike Saved", "Your progress is synced to the Google Cloud!", "OK");
        }
        catch (Exception ex)
        {

            /* (error is fixed this was for troubleshooting) */
            string innerMsg = ex.InnerException != null ? ex.InnerException.Message : "No inner exception";
            Debug.WriteLine($"FIREBASE ERROR: {ex.Message} | Inner: {innerMsg}");

            await DisplayAlert("Sync Error", $"Error: {ex.Message}\nDetails: {innerMsg}", "OK");
        }

        _stepService.ResetTrailStats();
        await Navigation.PopAsync();
    }
}