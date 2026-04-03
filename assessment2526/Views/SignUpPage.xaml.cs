using System;
using Microsoft.Maui.Controls;
using assessment2526.Services; 

namespace assessment2526.Views;

public partial class SignUpPage : ContentPage
{
    // Create one instance of the service to use
    private readonly AuthService _authService = new AuthService();

    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        // 1. Validation: Check if boxes are empty
        if (string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
        {
            await DisplayAlert("Error", "Please fill in all fields", "OK");
            return;
        }

        try
        {
            // 2. Call the Engine
            var user = await _authService.SignUpWithEmailAsync(
                EmailEntry.Text,
                PasswordEntry.Text,
                NameEntry.Text);

            // 3. Success!
            await DisplayAlert("Success", $"Welcome to the trail, {user.Info.DisplayName}!", "OK");

            // Go back to Login screen
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // 4. Handle errors (e.g. "Email already in use")
            await DisplayAlert("Sign Up Failed", ex.Message, "OK");
        }
    }
    private async void OnLoginTapped(object sender, TappedEventArgs e)
    {
        // This simply sends the user back to the Login (AuthPage) screen
        await Navigation.PopAsync();
    }
}