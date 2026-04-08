using Microsoft.Maui.Storage;

namespace assessment2526.Services;

public class WaterService
{
    private readonly FirebaseDbService _dbService;
    public event EventHandler<int>? WaterChanged;

    private int _glassCount;
    public int GlassCount
    {
        get => _glassCount;
        private set
        {
            _glassCount = value;
            Preferences.Default.Set("TodayWater", _glassCount);
            WaterChanged?.Invoke(this, _glassCount);
        }
    }

    public WaterService(FirebaseDbService dbService)
    {
        _dbService = dbService;
        LoadDailyWater();
    }

    private void LoadDailyWater()
    {
        string lastDate = Preferences.Default.Get("WaterDate", "");
        string today = DateTime.Today.ToString("yyyy-MM-dd");

        if (lastDate == today)
        {
            _glassCount = Preferences.Default.Get("TodayWater", 0);
        }
        else
        {
            _glassCount = 0;
            Preferences.Default.Set("WaterDate", today);
            Preferences.Default.Set("TodayWater", 0);
        }
    }

    public void AddGlass() => GlassCount++;

    public void RemoveGlass()
    {
        if (GlassCount > 0) GlassCount--;
    }
}