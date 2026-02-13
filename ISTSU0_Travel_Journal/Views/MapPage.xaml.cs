namespace ISTSU0_Travel_Journal.Views;
using ISTSU0_Travel_Journal.ViewModels;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel vm;

    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = vm = viewModel;

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, EventArgs e)
    {
        await vm.LoadPinsAsync(MapControl);
    }
}