namespace ISTSU0_Travel_Journal.Views;
using ISTSU0_Travel_Journal.ViewModels;

public partial class EntryDetailPage : ContentPage
{
    public EntryDetailPage(EntryDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}