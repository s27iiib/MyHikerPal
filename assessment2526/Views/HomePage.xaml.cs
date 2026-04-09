using assessment2526.Services;
using System;

namespace assessment2526.Views;

[Microsoft.Maui.Controls.Xaml.XamlCompilation(Microsoft.Maui.Controls.Xaml.XamlCompilationOptions.Compile)]
public partial class HomePage : ContentPage
{
    private readonly AuthService _authService;
    private readonly StepCounterService _stepService;
    private readonly WaterService _waterService; 
    public HomePage(AuthService authService, StepCounterService stepService, WaterService waterService)
    {
        InitializeComponent();
        _authService = authService;
        _stepService = stepService;
        _waterService = waterService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadUserGreeting();
        RefreshDashboard();


        HomeWaterLabel.Text = $"{_waterService.GlassCount} Glasses";

        _stepService.TotalStepsChanged += OnTotalStepsChanged;
        _stepService.TrailDataUpdated += OnTrailDataUpdated;
        _waterService.WaterChanged += OnWaterChanged; 

#if ANDROID
        var androidSensor = new assessment2526.Platforms.Android.StepSensorImplementation(_stepService);
        androidSensor.Start();
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _stepService.TotalStepsChanged -= OnTotalStepsChanged;
        _stepService.TrailDataUpdated -= OnTrailDataUpdated;
        _waterService.WaterChanged -= OnWaterChanged;
    }

    private void OnWaterChanged(object? sender, int count)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            HomeWaterLabel.Text = $"{count} Glasses";
        });
    }

    private void OnTotalStepsChanged(object? sender, int steps)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (TotalStepsLabel != null)
                TotalStepsLabel.Text = steps.ToString("N0");

            if (StepProgressBar != null)
            {
                double progress = (double)steps / 10000;
                StepProgressBar.Progress = Math.Min(1.0, progress);
            }
        });
    }

    private void OnTrailDataUpdated(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() => RefreshDashboard());
    }

    private void RefreshDashboard()
    {
        if (_stepService.IsTrailActive)
        {
            HomeDistanceLabel.Text = _stepService.TrailDistance.ToString("F2");
            HomeTimeLabel.Text = _stepService.TrailTime;
            HomeTrailStepsLabel.Text = _stepService.TrailSteps.ToString("N0");
            HomeTimeLabel.TextColor = Colors.White;
            HomeStatusLabel.Text = "ACTIVE";
        }
        else
        {
            HomeDistanceLabel.Text = "---";
            HomeTimeLabel.Text = "START";
            HomeTrailStepsLabel.Text = "---";

            if (Application.Current != null && Application.Current.Resources.TryGetValue("RefAccent", out var color))
            {
                HomeTimeLabel.TextColor = (Color)color;
            }
            HomeStatusLabel.Text = "TRAIL";
        }
    }

    private void LoadUserGreeting()
    {
        var user = _authService.Client?.User;
        if (user?.Info != null && !string.IsNullOrEmpty(user.Info.DisplayName))
        {
            WelcomeLabel.Text = $"Welcome, {user.Info.DisplayName}!";
        }
        else
        {
            WelcomeLabel.Text = "Welcome, Hiker!";
        }
    }
    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SettingsPage");
    }

    public async void OnCompassClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("CompassPage");
    }

    private async void OnHistoryClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HistoryPage");
    }

    private async void OnWaterClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("WaterPage");
    }

    private async void OnTrailStatsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("TrailSessionPage");
    }

    private async void OnMoreClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new MorePage());
    }
}