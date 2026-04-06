using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.Views;

public partial class CompassPage : ContentPage
{
    public CompassPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Compass.Default.IsSupported)
        {
            Compass.Default.ReadingChanged += OnCompassReadingChanged;
            Compass.Default.Start(SensorSpeed.UI);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (Compass.Default.IsSupported)
        {
            Compass.Default.Stop();
            Compass.Default.ReadingChanged -= OnCompassReadingChanged;
        }
    }

    private void OnCompassReadingChanged(object? sender, CompassChangedEventArgs e)
    {
        double heading = e.Reading.HeadingMagneticNorth;

        CompassNeedle.Rotation = -heading;

        HeadingLabel.Text = $"{Math.Round(heading)}° {GetDirection(heading)}";
    }

    private string GetDirection(double d)
    {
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