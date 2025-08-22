using Mde.Project.Mobile.ViewModels;

namespace Mde.Project.Mobile.Pages;

[QueryProperty(nameof(MangaId), "id")]
public partial class BookEditPage : ContentPage
{
    public int MangaId { get; set; }

    public BookEditPage(BookEditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            if (BindingContext is BookEditViewModel vm && MangaId > 0)
                await vm.LoadAsync(MangaId);
            else
                System.Diagnostics.Debug.WriteLine($"[BookEditPage] OnAppearing: BindingContext={BindingContext}, MangaId={MangaId}");
        }
        catch (Exception ex)
        {
            await Application.Current?.MainPage?.DisplayAlert("Fout", $"Er ging iets mis bij laden: {ex.Message}", "OK");
        }
    }

    private void OnGenreAddClicked(object sender, EventArgs e)
    {
        var genreText = GenreEntry?.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(genreText) && BindingContext is BookEditViewModel vm)
        {
            vm.AddGenre(genreText);
            GenreEntry.Text = string.Empty;
        }
    }

    private void OnAddPlusClicked(object sender, EventArgs e)
    {
        if (BindingContext is BookEditViewModel vm)
            vm.AddSequentialVolume();
    }

    private void OnVolumeDeleteClicked(object sender, EventArgs e)
    {
        if (int.TryParse(VolumeEntry.Text, out int volume) && BindingContext is BookEditViewModel vm)
        {
            vm.RemoveVolume(volume);
            VolumeEntry.Text = "";
        }
    }

    private void OnIrregularVolumeAddClicked(object sender, EventArgs e)
    {
        if (int.TryParse(IrregularVolumeEntry.Text, out int volume))
        {
            if (BindingContext is BookEditViewModel vm)
            {
                vm.AddIrregularVolume(volume);
                IrregularVolumeEntry.Text = string.Empty;
            }
        }
    }
}