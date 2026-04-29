using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class RoutesListPage : ContentPage
{
    private readonly StepCounterService _stepService;
    private readonly AuthService _authService;

    /* Initialises the page and get the collection with old trail data */
    public RoutesListPage(StepCounterService stepService, AuthService authService)
    {
        InitializeComponent();
        _stepService = stepService;
        _authService = authService;

        /*  list of available routes, including geographic coordinates, to the selection ui */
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

    /* Handles the selection of a route to open the interactive map with the chosen coordinates */
    private async void OnRouteSelected(object sender, SelectionChangedEventArgs e)
    {
        /* Identifies the selected item and transitions to the mapping interface */
        if (e.CurrentSelection.FirstOrDefault() is SharedRoute selectedRoute)
        {
            await Navigation.PushAsync(new MapPage(_stepService, _authService, selectedRoute));

            /* Resets the selection state to allow the same route to be selected again if needed */
            RoutesCollection.SelectedItem = null;
        }
    }
}