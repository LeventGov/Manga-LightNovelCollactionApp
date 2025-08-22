using Mde.Project.Mobile.ViewModels;

namespace Mde.Project.Mobile.Pages;

public partial class CollectionPage : ContentPage
{
    public CollectionPage(CollectionViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CollectionViewModel vm)
            await vm.LoadAsync();
    }
}