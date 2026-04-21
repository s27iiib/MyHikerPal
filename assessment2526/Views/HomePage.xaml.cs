using assessment2526.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace assessment2526.Views;

[Microsoft.Maui.Controls.Xaml.XamlCompilation(Microsoft.Maui.Controls.Xaml.XamlCompilationOptions.Compile)]
public partial class HomePage : ContentPage
{
    private readonly AuthService _authService;
    private readonly StepCounterService _stepService;
    private readonly WaterService _waterService;
    private CancellationTokenSource? _sosCts;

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
        try
        {
            var androidSensor = new assessment2526.Platforms.Android.StepSensorImplementation(_stepService);
            androidSensor.Start();
        }
        catch { /* Sensor initialization failed */ }
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _stepService.TotalStepsChanged -= OnTotalStepsChanged;
        _stepService.TrailDataUpdated -= OnTrailDataUpdated;
        _waterService.WaterChanged -= OnWaterChanged;
        _sosCts?.Cancel();
    }

    #region SOS Logic
    private async void OnSOSPressed(object sender, EventArgs e)
    {
        _sosCts = new CancellationTokenSource();
        try
        {
            await SOSBtn.ScaleTo(0.95, 3000);
            if (!_sosCts.Token.IsCancellationRequested)
            {
                await TriggerSOSSequence();
            }
        }
        catch (Exception) { }
    }

    private void OnSOSReleased(object sender, EventArgs e)
    {
        _sosCts?.Cancel();
        SOSBtn.ScaleTo(1.0, 100);
    }

    private async Task TriggerSOSSequence()
    {
        var status = await Permissions.RequestAsync<Permissions.Sms>();
        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Permission Denied", "Cannot auto-send SOS without SMS permission.", "OK");
            return;
        }

        Vibration.Default.Vibrate(TimeSpan.FromSeconds(1));

        var loc = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(5)));
        string mapsLink = loc != null ? $"https://www.google.com/maps?q={loc.Latitude},{loc.Longitude}" : "Location unavailable";

        string phone = "07123456789";
        string msg1 = $"EMERGENCY SOS: My location is {mapsLink}";
        string msg2 = "HELP!!!";

        SendSilentSms(msg1, phone);
        await Task.Delay(1000);
        SendSilentSms(msg2, phone);

        _ = Task.Run(async () =>
        {
            while (_sosCts != null && !_sosCts.Token.IsCancellationRequested)
                await PlayMorseSOS();
        });

        await DisplayAlert("SOS ACTIVATED", "Emergency messages have been sent.", "OK");
    }

    private void SendSilentSms(string message, string phoneNumber)
    {
#if ANDROID
        try
        {
            var smsManager = Android.Telephony.SmsManager.Default;
            if (smsManager != null)
            {
                smsManager.SendTextMessage(phoneNumber, null, message, null, null);
            }
            else
            {
                Sms.Default.ComposeAsync(new SmsMessage(message, phoneNumber));
            }
        }
        catch { Sms.Default.ComposeAsync(new SmsMessage(message, phoneNumber)); }
#else
        Sms.Default.ComposeAsync(new SmsMessage(message, phoneNumber));
#endif
    }

    private async Task PlayMorseSOS()
    {
        int dot = 200; int dash = 600;
        for (int i = 0; i < 3; i++) await PulseFlash(dot);
        await Task.Delay(dot);
        for (int i = 0; i < 3; i++) await PulseFlash(dash);
        await Task.Delay(dot);
        for (int i = 0; i < 3; i++) await PulseFlash(dot);
        await Task.Delay(2000);
    }

    private async Task PulseFlash(int duration)
    {
        try
        {
            await Flashlight.Default.TurnOnAsync();
            await Task.Delay(duration);
            await Flashlight.Default.TurnOffAsync();
            await Task.Delay(200);
        }
        catch { }
    }
    #endregion

    #region Dashboard Updates
    private void OnWaterChanged(object? sender, int count) =>
        MainThread.BeginInvokeOnMainThread(() => { HomeWaterLabel.Text = $"{count} Glasses"; });

    private void OnTotalStepsChanged(object? sender, int steps)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (TotalStepsLabel != null) TotalStepsLabel.Text = steps.ToString("N0");

            double progress = Math.Min(1.0, (double)steps / 10000);

            if (StepProgressBar != null) StepProgressBar.Progress = progress;

            if (CustomStepBar != null)
                CustomStepBar.WidthRequest = Math.Max(1, 240 * progress);
        });
    }

    private void OnTrailDataUpdated(object? sender, EventArgs e) => RefreshDashboard();

    private void RefreshDashboard()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            HomeTimeLabel.TextColor = Colors.Black;

            if (_stepService.IsTrailActive)
            {
                HomeDistanceLabel.Text = _stepService.TrailDistance.ToString("F2");
                HomeTimeLabel.Text = _stepService.TrailTime;
                HomeTrailStepsLabel.Text = _stepService.TrailSteps.ToString("N0");
                HomeStatusLabel.Text = "ACTIVE";
            }
            else
            {
                HomeDistanceLabel.Text = "";
                HomeTimeLabel.Text = "START";
                HomeTrailStepsLabel.Text = "";
                HomeStatusLabel.Text = "TRAIL";
            }
        });
    }

    private void LoadUserGreeting()
    {
        var user = _authService.Client?.User;
        string name = user?.Info?.DisplayName ?? "Hiker";
        WelcomeLabel.Text = $"WELCOME, {name.ToUpper()}";
    }
    #endregion

    private async void OnRoutesClicked(object sender, EventArgs e) =>
        await Navigation.PushAsync(new RoutesListPage(_stepService, _authService));

    private async void OnTrailStatsClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("TrailSessionPage");

    private async void OnProfileClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("SettingsPage");
    private async void OnHistoryClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("HistoryPage");
    private async void OnWaterClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("WaterPage");
    private async void OnCompassClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("CompassPage");
    private async void OnMoreClicked(object sender, EventArgs e) => await Navigation.PushModalAsync(new MorePage());
}