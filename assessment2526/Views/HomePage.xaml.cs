using Firebase.Auth; 

namespace assessment2526.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        GetHikerName();
    }

    private void GetHikerName()
    {
        try
        {
          
            var authService = new assessment2526.Services.AuthService();
            var currentUser = authService.Client?.User;

            if (currentUser != null && !string.IsNullOrEmpty(currentUser.Info.DisplayName))
            {
                WelcomeLabel.Text = $"Happy Trails, {currentUser.Info.DisplayName}!";
            }
            else
            {
                WelcomeLabel.Text = "Welcome, Explorer!";
            }
        }
        catch
        {
            WelcomeLabel.Text = "Welcome back!";
        }
    }
}