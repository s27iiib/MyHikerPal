namespace assessment2526;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // This sets the starting page to AuthPage (your Login screen)
        // Wrapping it in a NavigationPage allows the "SignUp" button to work
        var navigationPage = new NavigationPage(new Views.AuthPage());

        return new Window(navigationPage);
    }
}