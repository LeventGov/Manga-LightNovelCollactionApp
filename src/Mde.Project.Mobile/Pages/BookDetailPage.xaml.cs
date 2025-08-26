using Mde.Project.Mobile.ViewModels;

namespace Mde.Project.Mobile.Pages;

[QueryProperty(nameof(MangaId), "id")]
public partial class BookDetailPage : ContentPage
{
    public int MangaId { get; set; }

    public BookDetailPage(BookDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            if (BindingContext is BookDetailViewModel vm && MangaId > 0)
                await vm.LoadAsync(MangaId);
            else
                System.Diagnostics.Debug.WriteLine($"[BookDetailPage] OnAppearing: BindingContext={BindingContext}, MangaId={MangaId}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BookDetailPage] OnAppearing Exception: {ex}");
            await Application.Current.MainPage.DisplayAlert("Fout", $"Er ging iets mis bij laden: {ex.Message}", "OK");
        }
    }
}