using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class RoutesListPage : ContentPage
{
    private readonly StepCounterService _stepService;
    private readonly AuthService _authService;


    public RoutesListPage(StepCounterService stepService, AuthService authService)
    {
        InitializeComponent();
        _stepService = stepService;
        _authService = authService;
        RoutesCollection.ItemsSource = new List<SharedRoute>
        {
            new SharedRoute
            {
                Name = "Ben Nevis (Precise Loop)",
                Description = "Professional GPX navigation with dotted route guides.",
                Coordinates = TrailDataService.GetBenNevisGpxPoints()
            }
        };
    }

    private async void OnRouteSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is SharedRoute selectedRoute)
        {
            await Navigation.PushAsync(new MapPage(_stepService, _authService, selectedRoute));

            RoutesCollection.SelectedItem = null;
        }
    }
}