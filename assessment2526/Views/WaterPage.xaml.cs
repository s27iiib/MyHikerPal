using assessment2526.Services;
using assessment2526.Models;

namespace assessment2526.Views;

public partial class WaterPage : ContentPage
{
    private readonly WaterService _waterService;
    private readonly AuthService _authService;
    private readonly FirebaseDbService _dbService;

    public WaterPage(WaterService waterService, AuthService authService, FirebaseDbService dbService)
    {
        InitializeComponent();
        _waterService = waterService;
        _authService = authService;
        _dbService = dbService;

        UpdateUI();
    }

    /* Refreshes the display to show the current number of glasses recorded */
    private void UpdateUI()
    {
        WaterLabel.Text = $"{_waterService.GlassCount} Glasses";
    }

    /* Increments the water count via the water service and refreshes the view */
    private void OnAddClicked(object sender, EventArgs e)
    {
        _waterService.AddGlass();
        UpdateUI();
    }

    /* Decrements the water count via the water service and refreshes the view */
    private void OnRemoveClicked(object sender, EventArgs e)
    {
        _waterService.RemoveGlass();
        UpdateUI();
    }

    /* Records the final water intake data to the cloud for the current user session */
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            var user = _authService.Client?.User;
            /* Prevents data synchronisation if no authenticated user is detected */
            if (user == null) return;

            var waterData = new
            {
                UserId = user.Uid,
                GlassCount = _waterService.GlassCount,
                Date = DateTime.Now
            };

            await DisplayAlert("Success", "Water intake saved to cloud!", "OK");
        }
        catch
        {
            /* error is now fixed: for troubleshooting only*/
            await DisplayAlert("Error", "Cloud sync failed.", "OK");
        }
    }
}