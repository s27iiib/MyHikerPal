using assessment2526.Services;

namespace assessment2526.Views;

public partial class AuthPage : ContentPage
{
    private readonly AuthService _authService = new AuthService();

    public AuthPage()
    {
        InitializeComponent();
    }

    // This handles the "Login" button click
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string email = LoginEmailEntry.Text;
            string password = LoginPasswordEntry.Text;

            // 1. Validation
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Error", "Please enter both email and password.", "OK");
                return;
            }

            // 2. Call the Firebase Engine
            var user = await _authService.LoginWithEmailAsync(email, password);

            // 3. Success!
            await DisplayAlert("Success", $"Welcome back, {user.Info.DisplayName}!", "OK");

            // Navigate to the main app screen (MainPage)
            Application.Current.MainPage = new NavigationPage(new MainPage());
        }
        catch (Exception ex)
        {
            // 4. Handle "Wrong Password" or "No Internet"
            await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
        }
    }

    // This handles the "Don't have an account? Sign Up" link
    private async void OnSignUpTapped(object sender, EventArgs e)
    {
        // Pushes the SignUpPage onto the navigation stack
        await Navigation.PushAsync(new SignUpPage());
    }
}