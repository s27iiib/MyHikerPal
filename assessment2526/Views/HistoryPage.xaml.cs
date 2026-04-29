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
        /* Initiates the data synchronisation process whenever the page is accessed */
        await LoadHistory();
    }

    /* Fetches the trail history for the currently authenticated user */
    private async Task LoadHistory()
    {
        try
        {
            /* Retrieves the unique identifier for the current user session */
            var uid = _authService.Client.User.Uid;

            /* Requests recorded trail data associated with the user from the database */
            var hikes = await _dbService.GetUserTrailsAsync(uid);

            /* display retrieved hiking records */
            TrailsList.ItemsSource = hikes;
        }
        catch (Exception ex)
        {
            /* Provides feedback if the application fails to establish a connection with the server */
            await DisplayAlert("Error", "Could not reach the cloud. Check internet.", "OK");
        }
    }

    /* Redirects the user to the history overview screen */
    private async void OnHistoryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("HistoryPage");
    }
}