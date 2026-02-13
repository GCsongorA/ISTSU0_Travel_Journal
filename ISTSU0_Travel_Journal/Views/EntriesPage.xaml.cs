namespace ISTSU0_Travel_Journal.Views;
using ISTSU0_Travel_Journal.ViewModels;
public partial class EntriesPage : ContentPage
{
    private readonly EntriesViewModel vm;
    public EntriesPage(EntriesViewModel viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        BindingContext = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await vm.LoadAsync();
    }
}