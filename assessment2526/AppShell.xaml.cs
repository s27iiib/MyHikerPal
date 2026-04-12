using assessment2526.Views;

namespace assessment2526
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TrailSessionPage), typeof(TrailSessionPage));
            Routing.RegisterRoute("SettingsPage", typeof(SettingsPage));
            Routing.RegisterRoute("CompassPage", typeof(CompassPage));
            Routing.RegisterRoute("HistoryPage", typeof(HistoryPage));
            Routing.RegisterRoute("WaterPage", typeof(WaterPage));
            Routing.RegisterRoute("GalleryPage", typeof(assessment2526.Views.GalleryPage));
            Routing.RegisterRoute("MorePage", typeof(Views.MorePage));
            Routing.RegisterRoute("PhotoDetailPage", typeof(Views.PhotoDetailPage));
            Routing.RegisterRoute("RoutesListPage", typeof(RoutesListPage));
            Routing.RegisterRoute("MapPage", typeof(MapPage));
        }
    }
}
