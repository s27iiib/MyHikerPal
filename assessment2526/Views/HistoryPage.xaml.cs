using assessment2526.Services;

namespace assessment2526.Views;

public partial class HistoryPage : ContentPage
{
    private readonly FirebaseDbService _dbService;
    private readonly AuthService _authService;

    public HistoryPage(FirebaseDbService dbService, AuthService authService)
    {
        InitializeComponent();
        _dbService = dbService;
        _authService = authService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadHistory();
    }

    private async Task LoadHistory()
    {
        try
        {
            var uid = _authService.Client.User.Uid;

            var hikes = await _dbService.GetUserTrailsAsync(uid);

            TrailsList.ItemsSource = hikes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Could not reach the cloud. Check internet.", "OK");
        }
    }

    private async void OnHistoryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HistoryPage");
    }
}