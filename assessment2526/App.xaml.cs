using assessment2526.Views;

namespace assessment2526
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Set the start page to AuthPage
            MainPage = new NavigationPage(new AuthPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}