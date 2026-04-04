using assessment2526.Services;

namespace assessment2526.Views;

public partial class AuthPage : ContentPage
{
    private readonly AuthService _authService = new AuthService();

    public AuthPage()
    {
        InitializeComponent();
    }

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

            var user = await _authService.LoginWithEmailAsync(email, password);

            await DisplayAlert("Success", $"Welcome back, {user.Info.DisplayName}!", "OK");

            // Navigate to the HomePage Dashboard
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page = new NavigationPage(new HomePage());
            }
        }
        catch (Exception)
        {
            await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
        }
    }

    private async void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        // This takes the user to the SignUpPage
        await Navigation.PushAsync(new SignUpPage());
    }
}