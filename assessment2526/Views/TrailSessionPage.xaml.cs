using assessment2526.Services;

namespace assessment2526.Views;

public partial class TrailSessionPage : ContentPage
{
    private readonly StepCounterService _stepService;

    public TrailSessionPage(StepCounterService stepService)
    {
        InitializeComponent();
        _stepService = stepService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _stepService.TrailDataUpdated += OnTrailDataUpdated;
        RefreshUI();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _stepService.TrailDataUpdated -= OnTrailDataUpdated;
    }

    private void OnTrailDataUpdated(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() => RefreshUI());
    }

    private void RefreshUI()
    {
        TimerLabel.Text = _stepService.TrailTime;
        TrailStepsLabel.Text = _stepService.TrailSteps.ToString("N0");
        DistanceLabel.Text = $"{_stepService.TrailDistance:F2} km";
        StartLocationLabel.Text = _stepService.StartCoords;
        ElevationLabel.Text = _stepService.StartElevation;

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

    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (!_stepService.IsTrailActive)
            await StartTrail();
        else
            await StopTrail();
    }

    private async Task StartTrail()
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
        catch
        {
            _stepService.StartCoords = "GPS Error";
        }

        _stepService.StartTrailLogic();
        RefreshUI();
    }

    private async Task StopTrail()
    {
        _stepService.StopTrailLogic();

        await DisplayAlert("Hike Complete", $"Steps: {_stepService.TrailSteps}\nTime: {_stepService.TrailTime}", "OK");

        _stepService.ResetTrailStats();
        await Navigation.PopAsync();
    }
}