using System.Diagnostics;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class TrailSessionPage : ContentPage
{
    private bool _isTracking = false;
    private Stopwatch _stopwatch = new();
    private IDispatcherTimer _timer;
    private readonly StepCounterService _stepService;
    private int _startStepCount = 0;

    public TrailSessionPage(StepCounterService stepService)
    {
        InitializeComponent();
        _stepService = stepService;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) => {
            string timeString = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
            TimerLabel.Text = timeString;

            if (_isTracking)
            {
                UpdateServiceStats();
            }
        };
    }

    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (!_isTracking)
            await StartTrail();
        else
            StopTrail();
    }

    private async Task StartTrail()
    {
        _isTracking = true;
        _stopwatch.Start();
        _timer.Start();

        _stepService.IsTrailActive = true;

        _startStepCount = _stepService.TotalStepsToday;

        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(10)));
            if (location != null)
            {
                StartLocationLabel.Text = $"{location.Latitude:F3}, {location.Longitude:F3}";
                ElevationLabel.Text = $"{location.Altitude ?? 0:F0}m";
            }
        }
        catch
        {
            await DisplayAlert("Location Error", "Could not capture start location. Is GPS on?", "OK");
        }

        ActionButton.Text = "STOP & SAVE";
        ActionButton.BackgroundColor = Colors.Red;
        StatusLabel.Text = "HIKE IN PROGRESS";

        _stepService.TotalStepsChanged += OnStepsUpdated;
    }

    private void OnStepsUpdated(object? sender, int currentTotal)
    {
        MainThread.BeginInvokeOnMainThread(() => {
            UpdateServiceStats();
        });
    }

    private void UpdateServiceStats()
    {
        int sessionSteps = _stepService.TotalStepsToday - _startStepCount;
        double km = sessionSteps / 1312.0;
        string time = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");

        _stepService.UpdateTrailLiveStats(sessionSteps, time, km);

        TrailStepsLabel.Text = sessionSteps.ToString("N0");
        DistanceLabel.Text = $"{km:F2} km";
    }

    private void StopTrail()
    {
        _isTracking = false;
        _stopwatch.Stop();
        _timer.Stop();

        _stepService.TotalStepsChanged -= OnStepsUpdated;

        _stepService.IsTrailActive = false;

        ActionButton.Text = "FINISHED";
        ActionButton.IsEnabled = false;
        StatusLabel.Text = "TRAIL SUMMARY";

        DisplayAlert("Hike Complete", $"Steps: {TrailStepsLabel.Text}\nTime: {TimerLabel.Text}", "OK");
    }
}