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
        if (user != null && !string.IsNullOrWhiteSpace(this.NewNameEntry.Text))
        {
            try
            {
                await user.ChangeDisplayNameAsync(this.NewNameEntry.Text);
                await DisplayAlert("Success", "Name updated!", "OK");
            }
            catch (Exception ex) { await DisplayAlert("Error", ex.Message, "OK"); }
        }
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user?.Info == null) return;
        try
        {
            await _authService.LoginWithEmailAsync(user.Info.Email, this.CurrentPasswordEntry.Text);
            await user.ChangePasswordAsync(this.NewPasswordEntry.Text);
            await DisplayAlert("Success", "Password changed!", "OK");
        }
        catch { await DisplayAlert("Error", "Auth failed.", "OK"); }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Logout", "End session?", "Yes", "No"))
        {
            if (Application.Current?.Windows.Count > 0)
                Application.Current.Windows[0].Page = new NavigationPage(new AuthPage());
        }
    }

    // --- DELETE LOGIC ---

    private void OnDeleteRequestClicked(object sender, EventArgs e)
    {
        this.DeleteVerificationFrame.IsVisible = true;
        this.InitialDeleteBtn.IsVisible = false;
    }

    private void OnCancelDeleteClicked(object sender, EventArgs e)
    {
        this.DeleteVerificationFrame.IsVisible = false;
        this.InitialDeleteBtn.IsVisible = true;
        this.DeleteConfirmPasswordEntry.Text = string.Empty;
    }

    private async void OnFinalDeleteClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user?.Info == null) return;

        string pass = this.DeleteConfirmPasswordEntry.Text;
        if (string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Wait", "Password required.", "OK");
            return;
        }

        try
        {
            await _authService.LoginWithEmailAsync(user.Info.Email, pass);
            if (await DisplayAlert("Warning", "Delete permanently?", "Delete", "Cancel"))
            {
                await user.DeleteAsync();
                await DisplayAlert("Done", "Account deleted.", "OK");
                if (Application.Current?.Windows.Count > 0)
                    Application.Current.Windows[0].Page = new NavigationPage(new AuthPage());
            }
        }
        catch { await DisplayAlert("Failed", "Incorrect password.", "OK"); }
    }
}