using assessment2526.Services;
using System;

namespace assessment2526.Views;

[Microsoft.Maui.Controls.Xaml.XamlCompilation(Microsoft.Maui.Controls.Xaml.XamlCompilationOptions.Compile)]
public partial class HomePage : ContentPage
{
    private readonly AuthService _authService;
    private readonly StepCounterService _stepService;

    public HomePage()
    {
        InitializeComponent();
        _authService = new AuthService();

        _stepService = new StepCounterService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        LoadUserGreeting();

        UpdateTrailUI();

        var status = await Permissions.RequestAsync<Permissions.Sensors>();

        if (status == PermissionStatus.Granted)
        {
            _stepService.TotalStepsChanged += OnTotalStepsChanged;

            _stepService.TrailDataUpdated += OnTrailDataUpdated;

#if ANDROID
            var androidSensor = new assessment2526.Platforms.Android.StepSensorImplementation(_stepService);
            androidSensor.Start();
#endif
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _stepService.TotalStepsChanged -= OnTotalStepsChanged;
        _stepService.TrailDataUpdated -= OnTrailDataUpdated;
    }

    private void OnTotalStepsChanged(object? sender, int steps)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            TotalStepsLabel.Text = steps.ToString("N0");
            double progress = (double)steps / 10000; 
            StepProgressBar.Progress = Math.Min(1.0, progress);
        });
    }

    private void OnTrailDataUpdated(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            UpdateTrailUI();
        });
    }

    private void UpdateTrailUI()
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

            HomeTimeLabel.TextColor = (Color)Application.Current.Resources["RefAccent"];
            HomeStatusLabel.Text = "TRAIL";
        }
    }

    private void LoadUserGreeting()
    {
        var user = _authService.Client?.User;
        if (user != null && !string.IsNullOrEmpty(user.Info.DisplayName))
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
        await Navigation.PushAsync(new SettingsPage());
    }

    public async void OnCompassClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CompassPage());
    }

    private async void OnTrailStatsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TrailSessionPage(_stepService));
    }
}