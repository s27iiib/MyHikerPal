using assessment2526.Services;

namespace assessment2526;

public partial class App : Application
{
    private readonly AuthService _authService;

    public App(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override async void OnStart()
    {
        base.OnStart();

        bool canAutoLogin = await _authService.CheckAutoLogin();

        if (canAutoLogin)
        {
            
            await Shell.Current.GoToAsync("//HomePage");
        }
        else
        {
            await Shell.Current.GoToAsync("//AuthPage");
        }
    }
}