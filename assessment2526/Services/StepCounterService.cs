using System.Diagnostics;
using Microsoft.Maui.Storage;

namespace assessment2526.Services;

public class StepCounterService
{
    private int _midnightOffset = -1;
    public int TotalStepsToday { get; private set; } = 0;
    public event EventHandler<int>? TotalStepsChanged;

    private IDispatcherTimer _globalTimer;
    public bool IsTrailActive { get; set; } = false;
    public int TrailStartStepBaseline { get; set; } = 0;
    public Stopwatch TrailStopwatch { get; } = new();
    public string StartCoords { get; set; } = "Not Set";
    public string StartElevation { get; set; } = "-- m";

    public int TrailSteps { get; private set; } = 0;
    public string TrailTime { get; private set; } = "00:00:00";
    public double TrailDistance { get; private set; } = 0.0;

    public event EventHandler? TrailDataUpdated;

    public StepCounterService()
    {
        _globalTimer = Dispatcher.GetForCurrentThread().CreateTimer();
        _globalTimer.Interval = TimeSpan.FromSeconds(1);
        _globalTimer.Tick += (s, e) =>
        {
            if (IsTrailActive)
            {
                UpdateTrailLiveStats();
            }
        };
    }

    public void AddManualStep()
    {
        TotalStepsToday++;
        TotalStepsChanged?.Invoke(this, TotalStepsToday);

        if (IsTrailActive)
        {
            UpdateTrailLiveStats();
        }
    }

    public void UpdateRawSteps(int totalStepsSinceReboot)
    {
        DateTime today = DateTime.Today;
        string lastSavedDateString = Preferences.Default.Get("LastStepDate", today.ToString("yyyy-MM-dd"));
        DateTime lastSavedDate = DateTime.Parse(lastSavedDateString);

        if (today > lastSavedDate || _midnightOffset == -1)
        {
            _midnightOffset = totalStepsSinceReboot;
            Preferences.Default.Set("StepsAtMidnight", _midnightOffset);
            Preferences.Default.Set("LastStepDate", today.ToString("yyyy-MM-dd"));
        }
        else
        {
            _midnightOffset = Preferences.Default.Get("StepsAtMidnight", totalStepsSinceReboot);
        }

        TotalStepsToday = totalStepsSinceReboot - _midnightOffset;

        if (TotalStepsToday < 0)
        {
            _midnightOffset = totalStepsSinceReboot;
            Preferences.Default.Set("StepsAtMidnight", _midnightOffset);
            TotalStepsToday = 0;
        }

        TotalStepsChanged?.Invoke(this, TotalStepsToday);
    }

    public void UpdateTrailLiveStats()
    {
        if (IsTrailActive)
        {
            TrailSteps = TotalStepsToday - TrailStartStepBaseline;
            TrailDistance = TrailSteps / 1312.0;
            TrailTime = TrailStopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        }

        TrailDataUpdated?.Invoke(this, EventArgs.Empty);
    }

    public void StartTrailLogic()
    {
        IsTrailActive = true;
        TrailStartStepBaseline = TotalStepsToday;
        TrailStopwatch.Start();
        _globalTimer.Start();
    }

    public void StopTrailLogic()
    {
        IsTrailActive = false;
        TrailStopwatch.Stop();
        _globalTimer.Stop();
    }

    public void ResetTrailStats()
    {
        StopTrailLogic();
        TrailStopwatch.Reset();
        TrailSteps = 0;
        TrailTime = "00:00:00";
        TrailDistance = 0.0;
        StartCoords = "Not Set";
        StartElevation = "-- m";
        TrailDataUpdated?.Invoke(this, EventArgs.Empty);
    }
}