using System.Diagnostics;
using Microsoft.Maui.Storage;

namespace assessment2526.Services;

/* Manages the calculation of daily steps and tracks live statistics for specific hiking trails */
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
            /* Refresh statistics every second if the user is currently on a trail */
            if (IsTrailActive)
            {
                UpdateTrailLiveStats();
            }
        };
    }

    /* Manually increments the step count, primarily used for testing or simulation purposes */
    public void AddManualStep()
    {
        TotalStepsToday++;
        TotalStepsChanged?.Invoke(this, TotalStepsToday);

        if (IsTrailActive)
        {
            UpdateTrailLiveStats();
        }
    }

    /* Processes raw sensor data to determine the steps taken since the start of the current day */
    public void UpdateRawSteps(int totalStepsSinceReboot)
    {
        DateTime today = DateTime.Today;
        string lastSavedDateString = Preferences.Default.Get("LastStepDate", today.ToString("yyyy-MM-dd"));
        DateTime lastSavedDate = DateTime.Parse(lastSavedDateString);

        /* Detects a new day or initial run to establish the baseline offset from the hardware sensor */
        if (today > lastSavedDate || _midnightOffset == -1)
        {
            _midnightOffset = totalStepsSinceReboot;
            Preferences.Default.Set("StepsAtMidnight", _midnightOffset);
            Preferences.Default.Set("LastStepDate", today.ToString("yyyy-MM-dd"));
        }
        else
        {
            /* Retrieves the existing midnight baseline from local persistent storage */
            _midnightOffset = Preferences.Default.Get("StepsAtMidnight", totalStepsSinceReboot);
        }

        /* Calculates the daily total by subtracting the initial midnight reading from the current total */
        TotalStepsToday = totalStepsSinceReboot - _midnightOffset;

        /* Handles potential sensor resets or reboots that might result in negative values */
        if (TotalStepsToday < 0)
        {
            _midnightOffset = totalStepsSinceReboot;
            Preferences.Default.Set("StepsAtMidnight", _midnightOffset);
            TotalStepsToday = 0;
        }

        TotalStepsChanged?.Invoke(this, TotalStepsToday);
    }

    /* Calculates the steps, distance, and elapsed time specifically for the current hiking session */
    public void UpdateTrailLiveStats()
    {
        if (IsTrailActive)
        {
            /* Subtracts the baseline recorded at the start of the trail from the current daily total */
            TrailSteps = TotalStepsToday - TrailStartStepBaseline;
            /* Estimates distance in kilometres based on an average stride length conversion */
            TrailDistance = TrailSteps / 1312.0;
            TrailTime = TrailStopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        }

        TrailDataUpdated?.Invoke(this, EventArgs.Empty);
    }

    /* Activates the tracking logic and establishes the starting baseline for a new hike */
    public void StartTrailLogic()
    {
        IsTrailActive = true;
        TrailStartStepBaseline = TotalStepsToday;
        TrailStopwatch.Start();
        _globalTimer.Start();
    }

    /* Suspends the tracking logic and stops the session timers */
    public void StopTrailLogic()
    {
        IsTrailActive = false;
        TrailStopwatch.Stop();
        _globalTimer.Stop();
    }

    /* Clears all session data to prepare for a new hiking attempt */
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