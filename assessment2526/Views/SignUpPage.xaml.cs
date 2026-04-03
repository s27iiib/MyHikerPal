namespace assessment2526.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            await DisplayAlert("Error", "Passwords do not match!", "OK");
            return;
        }

        await DisplayAlert("Success", "Account created (Simulated)", "OK");
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        // Go back to the previous page (Login)
        await Navigation.PopAsync();
    }
}