namespace assessment2526.Views;

public partial class MorePage : ContentPage
{
    private bool isTorchOn = false;

    public MorePage()
    {
        InitializeComponent();
        /* Retrieves the previously saved emergency contact number from persistent storage */
        EmergencyContactEntry.Text = Microsoft.Maui.Storage.Preferences.Default.Get("EmergencyContact", "07123456789");
    }

    /* Toggles the physical device flashlight and updates the visual button state */
    private async void OnFlashlightClicked(object sender, EventArgs e)
    {
        try
        {
            if (!isTorchOn)
            {
                await Flashlight.Default.TurnOnAsync();
                isTorchOn = true;
                TorchBtn.Text = "TURN OFF";
                TorchBtn.BackgroundColor = Colors.Orange;
            }
            else
            {
                await Flashlight.Default.TurnOffAsync();
                isTorchOn = false;
                TorchBtn.Text = "TURN ON";
                TorchBtn.BackgroundColor = Color.FromArgb("#A2FF00");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Not Supported", "Flashlight unavailable on this device.", "OK");
        }
    }

    /* Updates the stored emergency phone number in the application preferences */
    private async void OnSaveContactClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(EmergencyContactEntry.Text))
        {
            Microsoft.Maui.Storage.Preferences.Default.Set("EmergencyContact", EmergencyContactEntry.Text);
            await DisplayAlert("Success", "Emergency contact updated.", "OK");
        }
    }

    /* Triggers a long-press haptic vibration to verify sensor functionality */
    private void OnVibrateClicked(object sender, EventArgs e)
    {
        HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
    }

    /* Closes the modal utility view */
    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
}