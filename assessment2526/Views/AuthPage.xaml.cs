using assessment2526.Services;

namespace assessment2526.Views;

/* Manages user authentication and account access for the hiking application */
public partial class AuthPage : ContentPage
{
    private readonly AuthService _authService = new AuthService();

    public AuthPage()
    {
        InitializeComponent();
    }

    /* Validates user credentials and handles the login transition to the home screen */
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string email = LoginEmailEntry.Text;
            string password = LoginPasswordEntry.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Error", "Please enter both email and password.", "OK");
                return;
            }

            // 1. Authenticate with Firebase
            var user = await _authService.LoginWithEmailAsync(email, password);

            // 2. Determine the greeting name
            string displayName = !string.IsNullOrEmpty(user.Info.DisplayName)
                                 ? user.Info.DisplayName
                                 : "Hiker";

            await DisplayAlert("Success", $"Welcome back, {displayName}!", "OK");


            /* Navigates to the main dashboard following successful authorisation */
            await Shell.Current.GoToAsync("//HomePage");
        }
        catch (Exception)
        {
            await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
        }
    }

    /* Facilitates navigation to the account registration page */
    private async void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        // Navigates to the SignUpPage within the login flow
        await Navigation.PushAsync(new SignUpPage());
    }
}