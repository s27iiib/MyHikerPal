using System.Diagnostics;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class TrailSessionPage : ContentPage
{
    private bool _isTracking = false;
    private Stopwatch _stopwatch = new();
    private IDispatcherTimer _timer;
    private readonly StepCounterService _stepService;

    public TrailSessionPage(StepCounterService stepService)
    {
        InitializeComponent();
        _stepService = stepService;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (s, e) => {
            TimerLabel.Text = _stopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        };
    }

    private async void OnActionClicked(object sender, EventArgs e)
    {
        //if (!_isTracking)
        //    await StartTrail();
        //else
        //    StopTrail();
    }
}