using assessment2526.Services;
using System;

namespace assessment2526.Views;

[Microsoft.Maui.Controls.Xaml.XamlCompilation(Microsoft.Maui.Controls.Xaml.XamlCompilationOptions.Compile)]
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
        var user = _authService.Client?.User;
        if (user != null && !string.IsNullOrEmpty(user.Info.DisplayName))
        {
            WelcomeLabel.Text = $"Welcome, {user.Info.DisplayName}!";
        }
        else
        {
            WelcomeLabel.Text = "Welcome, Hiker!";
        }
    }

    private async void OnProfileClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    public async void OnCompassClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CompassPage());
    }
}