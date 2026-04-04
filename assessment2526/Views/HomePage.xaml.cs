using assessment2526.Services;

namespace assessment2526.Views;

public partial class HomePage : ContentPage
{
    private readonly AuthService _authService;

    public HomePage()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadUserGreeting();
    }

    private void LoadUserGreeting()
    {
        try
        {
            var user = _authService.Client?.User;
            if (user != null && !string.IsNullOrEmpty(user.Info.DisplayName))
            {
                WelcomeLabel.Text = $"Happy Trails, {user.Info.DisplayName}!";
            }
        }
        catch
        {
            WelcomeLabel.Text = "Hello, Explorer";
        }
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }
}