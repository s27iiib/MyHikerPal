namespace assessment2526.Views;

public partial class MorePage : ContentPage
{
    private bool isTorchOn = false;

    public MorePage()
    {
        InitializeComponent();
    }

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

    private void OnVibrateClicked(object sender, EventArgs e)
    {
      
        HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
}