using Microsoft.Maui.Storage;

namespace assessment2526.Services;

public class StepCounterService
{
    private int _midnightOffset = -1;
    public int TotalStepsToday { get; private set; } = 0;
    public event EventHandler<int>? TotalStepsChanged;

    public bool IsTrailActive { get; set; } = false;
    public int TrailSteps { get; private set; } = 0;
    public string TrailTime { get; private set; } = "00:00:00";
    public double TrailDistance { get; private set; } = 0.0;

    public event EventHandler? TrailDataUpdated;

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
    public void UpdateTrailLiveStats(int steps, string time, double distance)
    {
        TrailSteps = steps;
        TrailTime = time;
        TrailDistance = distance;

        TrailDataUpdated?.Invoke(this, EventArgs.Empty);
    }
    public void ResetTrailStats()
    {
        IsTrailActive = false;
        TrailSteps = 0;
        TrailTime = "00:00:00";
        TrailDistance = 0.0;
        TrailDataUpdated?.Invoke(this, EventArgs.Empty);
    }
}