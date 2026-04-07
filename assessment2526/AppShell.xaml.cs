using assessment2526.Views;

namespace assessment2526
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TrailSessionPage), typeof(TrailSessionPage));
        }
    }
}
