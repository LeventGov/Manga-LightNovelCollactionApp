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
        if (BindingContext is BookEditViewModel vm && MangaId > 0)
            await vm.LoadAsync(MangaId);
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

    private void OnVolumeAddClicked(object sender, EventArgs e)
    {
        if (int.TryParse(VolumeEntry.Text, out int volume) && BindingContext is BookEditViewModel vm)
        {
            vm.AddVolume(volume);
            VolumeEntry.Text = "";
        }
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