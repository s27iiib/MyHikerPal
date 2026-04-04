using assessment2526.Services;

namespace assessment2526.Views;

public partial class SettingsPage : ContentPage
{
    private readonly AuthService _authService;

    public SettingsPage()
    {
        InitializeComponent();
        _authService = new AuthService();
    }

    private async void OnUpdateNameClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user != null && !string.IsNullOrWhiteSpace(NewNameEntry.Text))
        {
            try
            {
                await user.ChangeDisplayNameAsync(NewNameEntry.Text);
                await DisplayAlert("Success", "Display name updated!", "OK");
                NewNameEntry.Text = string.Empty;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Update failed: " + ex.Message, "OK");
            }
        }
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user == null) return;

        string oldPass = CurrentPasswordEntry.Text;
        string newPass = NewPasswordEntry.Text;

        if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
        {
            await DisplayAlert("Wait", "Please enter both old and new passwords.", "OK");
            return;
        }

        try
        {
            // Re-authenticate to satisfy Firebase "Recent Login" security
            await _authService.LoginWithEmailAsync(user.Info.Email, oldPass);

            // Apply new password
            await user.ChangePasswordAsync(newPass);

            await DisplayAlert("Success", "Password updated successfully!", "OK");
            CurrentPasswordEntry.Text = string.Empty;
            NewPasswordEntry.Text = string.Empty;
        }
        catch (Exception)
        {
            await DisplayAlert("Security Error", "Current password incorrect or session expired.", "OK");
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Do you want to end your session?", "Logout", "Cancel");

        if (confirm && Application.Current?.Windows.Count > 0)
        {
            // Redirect to Login page using .NET 9 Window navigation
            Application.Current.Windows[0].Page = new NavigationPage(new AuthPage());
        }
    }
}