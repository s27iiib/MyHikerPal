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

        // 1. Request Physical Activity Permissions (Required for Pedometer)
        var status = await Permissions.RequestAsync<Permissions.Sensors>();

        if (status == PermissionStatus.Granted)
        {
            // 2. Subscribe to step changes from the Service
            _stepService.TotalStepsChanged += (s, steps) =>
            {
                // UI updates must be run on the Main Thread
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TotalStepsLabel.Text = steps.ToString("N0");

                    // Update Progress Bar based on a 10,000 step goal
                    double progress = (double)steps / 10000;
                    StepProgressBar.Progress = Math.Min(1.0, progress);
                });
            };

#if ANDROID
            var androidSensor = new assessment2526.Platforms.Android.StepSensorImplementation(_stepService);
            androidSensor.Start();
#endif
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
}