using assessment2526.Services;
using Microsoft.Maui.Storage;

namespace assessment2526.Views;

public partial class SettingsPage : ContentPage
{
    private readonly AuthService _authService;

    public SettingsPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    /* Updates the visible name associated with the hiker profile */
    private async void OnUpdateNameClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        /* Verifies the existence of an active session and a valid new name input */
        if (user != null && !string.IsNullOrWhiteSpace(this.NewNameEntry.Text))
        {
            try
            {
                /* Synchronises the new display name with the authentication server */
                await user.ChangeDisplayNameAsync(this.NewNameEntry.Text);
                await DisplayAlert("Success", "Name updated!", "OK");
                this.NewNameEntry.Text = string.Empty;
            }
            catch (Exception ex) { await DisplayAlert("Error", ex.Message, "OK"); }
        }
    }

    /* Facilitates secure password updates by requiring reauthentication of the current session */
    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user?.Info == null) return;
        try
        {
            /* Reauthenticates the user to ensure the request is authorised by the account holder */
            await _authService.LoginWithEmailAsync(user.Info.Email, this.CurrentPasswordEntry.Text);

            /* Commits the new password to the authentication database */
            await user.ChangePasswordAsync(this.NewPasswordEntry.Text);

            /* Updates the locally stored credentials for future automated login attempts */
            Preferences.Default.Set("SavedPassword", this.NewPasswordEntry.Text);

            await DisplayAlert("Success", "Password changed and saved!", "OK");
            this.CurrentPasswordEntry.Text = string.Empty;
            this.NewPasswordEntry.Text = string.Empty;
        }
        catch { await DisplayAlert("Error", "Authentication failed. Check current password.", "OK"); }
    }

    /* Terminates the active user session and redirects to the login interface */
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Logout", "Are you sure you want to end your session?", "Yes", "No"))
        {
            _authService.SignOut();

            await Shell.Current.GoToAsync("//AuthPage");
        }
    }

    /*  secondary verification interface for account deletion requests */
    private void OnDeleteRequestClicked(object sender, EventArgs e)
    {
        this.DeleteVerificationFrame.IsVisible = true;
        this.InitialDeleteBtn.IsVisible = false;
    }

    /* Conceals the deletion verification elements and resets the input fields */
    private void OnCancelDeleteClicked(object sender, EventArgs e)
    {
        this.DeleteVerificationFrame.IsVisible = false;
        this.InitialDeleteBtn.IsVisible = true;
        this.DeleteConfirmPasswordEntry.Text = string.Empty;
    }

    /* Executes the permanent removal of the user profile following final credential validation */
    private async void OnFinalDeleteClicked(object sender, EventArgs e)
    {
        var user = _authService.Client?.User;
        if (user?.Info == null) return;

        string pass = this.DeleteConfirmPasswordEntry.Text;
        if (string.IsNullOrEmpty(pass))
        {
            await DisplayAlert("Wait", "Password required to delete account.", "OK");
            return;
        }

        try
        {
            /* Performs a final security check to validate identity before destructive action */
            await _authService.LoginWithEmailAsync(user.Info.Email, pass);

            if (await DisplayAlert("Warning", "This will permanently delete your hiker profile and all data. Proceed?", "Delete", "Cancel"))
            {
                /* permanent deletion of the user record from the authentication system */
                await user.DeleteAsync();

                _authService.SignOut();

                await DisplayAlert("Done", "Account deleted.", "OK");
                await Shell.Current.GoToAsync("//AuthPage");
            }
        }
        catch { await DisplayAlert("Failed", "Incorrect password. Deletion cancelled.", "OK"); }
    }
}