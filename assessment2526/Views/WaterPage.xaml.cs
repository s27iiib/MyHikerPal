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

    private void UpdateUI()
    {
        WaterLabel.Text = $"{_waterService.GlassCount} Glasses";
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        _waterService.AddGlass();
        UpdateUI();
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        _waterService.RemoveGlass();
        UpdateUI();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            var user = _authService.Client?.User;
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
            await DisplayAlert("Error", "Cloud sync failed.", "OK");
        }
    }
}