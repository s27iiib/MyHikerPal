namespace assessment2526.Views;

public partial class AuthPage : ContentPage
{
    public AuthPage()
    {
        InitializeComponent();
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Auth", "Button Connected!", "OK");
    }

    private async void OnToggleModeClicked(object sender, EventArgs e)
    {
        // Redirect to the Create Account Page
        await Navigation.PushAsync(new SignUpPage());
    }
}