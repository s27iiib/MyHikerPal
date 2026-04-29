using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.Views;

/* Manages the compass sensor logic to provide real-time orientation data for hikers */
public partial class CompassPage : ContentPage
{
    public CompassPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        /* Verifies hardware capability before attempting to initialise the sensor */
        if (Compass.Default.IsSupported)
        {
            Compass.Default.ReadingChanged += OnCompassReadingChanged;
            Compass.Default.Start(SensorSpeed.UI);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        /* Terminates sensor activity to conserve battery life when the page is not in use */
        if (Compass.Default.IsSupported)
        {
            Compass.Default.Stop();
            Compass.Default.ReadingChanged -= OnCompassReadingChanged;
        }
    }

    /* Responds to magnetic north updates and rotates the interface needle accordingly */
    private void OnCompassReadingChanged(object? sender, CompassChangedEventArgs e)
    {
        double heading = e.Reading.HeadingMagneticNorth;

        /* Adjusts the visual needle rotation to maintain alignment with North */
        CompassNeedle.Rotation = -heading;

        HeadingLabel.Text = $"{Math.Round(heading)}° {GetDirection(heading)}";
    }

    /* Interprets numerical degree values into compass directions */
    private string GetDirection(double d)
    {
        /* Categorises the heading into specific segments of the compass rose */
        if (d >= 337.5 || d < 22.5) return "N";
        if (d >= 22.5 && d < 67.5) return "NE";
        if (d >= 67.5 && d < 112.5) return "E";
        if (d >= 112.5 && d < 157.5) return "SE";
        if (d >= 157.5 && d < 202.5) return "S";
        if (d >= 202.5 && d < 247.5) return "SW";
        if (d >= 247.5 && d < 292.5) return "W";
        if (d >= 292.5 && d < 337.5) return "NW";
        return "N";
    }
}