using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mde.Project.Mobile.ViewModels
{
    public class AddItemViewModel : INotifyPropertyChanged
    {
        private readonly IAniListService _aniListService;
        private readonly ICollectionService _collectionService;

        private string _title = string.Empty;
        private string _type = "Manga";
        private string _author = string.Empty;
        private List<string> _genres = new();
        private string _publicationStatus = string.Empty;
        private string _coverUrl = string.Empty;
        private string _coverImagePreview = string.Empty;
        private string _ownedVolumesString = string.Empty;
        private string _notes = string.Empty;
        private string _errorMessage = string.Empty;
        private int _totalVolumes;
        private int _totalOwned;
        private int _rating;
        private bool _isComplete;
        private string _description = string.Empty;

        public ObservableCollection<string> TypeOptions { get; } =
            new() { "Manga", "Light Novel" };

        public ObservableCollection<string> StatusOptions { get; } =
            new() { "Lopend", "Voltooid", "Pauze", "Geannuleerd" };

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public string Type { get => _type; set => SetProperty(ref _type, value); }
        public string Author { get => _author; set => SetProperty(ref _author, value); }
        public List<string> Genres{ get => _genres; set { _genres = value; OnPropertyChanged(); OnPropertyChanged(nameof(GenresDisplay)); }}
        public string GenresDisplay => Genres == null || Genres.Count == 0 ? "Geen genres" : string.Join(", ", Genres);
        public string PublicationStatus { get => _publicationStatus; set => SetProperty(ref _publicationStatus, value); }
        public string CoverUrl { get => _coverUrl; set => SetProperty(ref _coverUrl, value); }
        public string CoverImagePreview { get => _coverImagePreview; set { SetProperty(ref _coverImagePreview, value); OnPropertyChanged(nameof(HasCoverImage)); } }
        public string OwnedVolumesString { get => _ownedVolumesString; set => SetProperty(ref _ownedVolumesString, value); }
        public string Notes { get => _notes; set => SetProperty(ref _notes, value); }
        public string ErrorMessage { get => _errorMessage; set { SetProperty(ref _errorMessage, value); OnPropertyChanged(nameof(HasError)); } }
        public int TotalVolumes { get => _totalVolumes; set => SetProperty(ref _totalVolumes, value); }
        public int TotalOwned { get => _totalOwned; set => SetProperty(ref _totalOwned, value); }
        public int Rating { get => _rating; set => SetProperty(ref _rating, value); }
        public bool IsComplete { get => _isComplete; set { SetProperty(ref _isComplete, value); OnIsCompleteChanged();} }
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        public bool HasCoverImage => !string.IsNullOrEmpty(CoverImagePreview);
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ICommand AniListFillCommand { get; }
        public ICommand SelectImageCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand CancelCommand { get; }

        public AddItemViewModel(IAniListService aniListService, ICollectionService collectionService)
        {
            _aniListService = aniListService;
            _collectionService = collectionService;

            AniListFillCommand = new Command(async () => await OnAniListFill());
            SelectImageCommand = new Command(async () => await OnSelectImage());
            AddCommand = new Command(async () => await OnAdd());
            CancelCommand = new Command(async () =>
            {
                Reset();
                await Shell.Current.GoToAsync("//MainPage");
            });
        }

        private async Task OnAniListFill()
        {
            ClearAllButTitle();
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "Voer eerst een titel in.";
                return;
            }

            try
            {
                var results = await _aniListService.SearchMangaAsync(Title);

                if (results == null || results.Count == 0)
                {
                    ErrorMessage = $"'{Title}' niet gevonden.";
                    return;
                }

                var info = results.First();

                Title = info.Title ?? "";
                Author = info.Author ?? "";
                Type = TypeOptions.Contains(info.Type) ? info.Type : "Manga";
                TotalVolumes = info.TotalVolumes == 0 ? 0 : (info.TotalVolumes != 0 ? info.TotalVolumes : 0);
                PublicationStatus = StatusOptions.FirstOrDefault(
                x => string.Equals(x, MapStatus(info.PublicationStatus), StringComparison.OrdinalIgnoreCase)) ?? StatusOptions[0];
                Description = CleanDescription(info.Description);
                Genres = info.Genres ?? new List<string>();
                if (!string.IsNullOrWhiteSpace(info.CoverUrl) && string.IsNullOrWhiteSpace(CoverUrl))
                    await DownloadCoverAsync(info.CoverUrl);
            }
            catch
            {
                ErrorMessage = "Fout bij ophalen gegevens.";
            }
        }

        private void OnIsCompleteChanged()
        {
            if (IsComplete)
            {
                if (TotalVolumes > 0)
                {
                    TotalOwned = TotalVolumes;
                    OwnedVolumesString = string.Join(",", Enumerable.Range(1, TotalVolumes));
                }
                else 
                {
                    if (TotalOwned <= 0)
                    {
                        ErrorMessage = "Geef eerst het totaal aantal in bezit op voordat je 'Ik heb de complete serie' aanvinkt.";
                        OwnedVolumesString = "";
                    }
                    else
                    {
                        TotalVolumes = TotalOwned;
                        OwnedVolumesString = string.Join(",", Enumerable.Range(1, TotalOwned));
                    }
                }
            }
        }

        private string MapStatus(string apiStatus)
        {
            switch (apiStatus)
            {
                case "RELEASING": return "Lopend";
                case "FINISHED": return "Voltooid";
                case "PAUSED": return "Pauze";
                case "CANCELLED": return "Geannuleerd";
                default: return "Lopend";
            }
        }

        private string CleanDescription(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return "";

            return raw.Replace("<br>", "\n")
                      .Replace("<br/>", "\n")
                      .Replace("<br />", "\n")
                      .Replace("&nbsp;", " ")
                      .Replace("&quot;", "\"")
                      .Replace("&amp;", "&")
                      .Replace("<i>", "")
                      .Replace("</i>", "")
                      .Trim();
        }

        private async Task DownloadCoverAsync(string url)
        {
            try
            {
                using var httpClient = new HttpClient();
                var bytes = await httpClient.GetByteArrayAsync(url);
                var filename = $"cover_{Guid.NewGuid()}.jpg";
                var path = Path.Combine(FileSystem.Current.AppDataDirectory, "covers", filename);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                await File.WriteAllBytesAsync(path, bytes);
                CoverUrl = path;
                CoverImagePreview = path;
            }
            catch
            {
                CoverUrl = url;
                CoverImagePreview = url;
            }
        }

        private async Task OnSelectImage()
        {
            ErrorMessage = string.Empty;

            try
            {
                var result = await FilePicker.Default.PickAsync(
                    new PickOptions
                    {
                        PickerTitle = "Selecteer afbeelding",
                        FileTypes = FilePickerFileType.Images
                    });

                if (result != null)
                {
                    var filename = $"cover_{Guid.NewGuid()}{Path.GetExtension(result.FileName)}";
                    var path = Path.Combine(FileSystem.Current.AppDataDirectory, "covers", filename);
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    using var src = await result.OpenReadAsync();
                    using var dest = File.OpenWrite(path);
                    await src.CopyToAsync(dest);

                    CoverUrl = path;
                    CoverImagePreview = path;
                }
            }
            catch
            {
                ErrorMessage = "Kon afbeelding niet selecteren.";
            }
        }

        private async Task OnAdd()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "Titel is verplicht.";
                return;
            }

            var allItems = await _collectionService.GetAllAsync();
            if (allItems.Any(x => string.Equals(x.Title, Title, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Type, Type, StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = "Deze serie bestaat al in je collectie (zelfde titel en type). Beheer deze via het collectie-overzicht.";
                return;
            }

            if (TotalOwned <= 0)
            {
                ErrorMessage = "Vul een geldige waarde in voor totaal.";
                return;
            }

            if (string.IsNullOrWhiteSpace(OwnedVolumesString))
            {
                ErrorMessage = "Vul de volumes in.";
                return;
            }

            var ownedVolumesList = ParseOwnedVolumes();
            if (TotalOwned != ownedVolumesList.Count)
            {
                ErrorMessage = "Het totaal in bezit komt niet overeen met het aantal volumes dat je hebt ingevuld.";
                return;
            }

            try
            {
                var manga = new Manga
                {
                    Title = Title,
                    Type = Type,
                    Author = Author,
                    PublicationStatus = PublicationStatus,
                    TotalVolumes = TotalVolumes,
                    Rating = Rating,
                    CoverUrl = CoverUrl,
                    OwnedVolumes = ownedVolumesList,
                    IsComplete = IsComplete,
                    Genres = Genres,
                    Notes = Notes,
                    Description = Description
                };

                await _collectionService.AddAsync(manga);

                Reset();

                await Shell.Current.GoToAsync("//MainPage");
            }
            catch
            {
                ErrorMessage = "Kon niet toevoegen.";
            }
        }

        private List<int> ParseOwnedVolumes()
        {
            if (string.IsNullOrWhiteSpace(OwnedVolumesString))
                return new List<int>();

            return OwnedVolumesString.Split(',', StringSplitOptions.RemoveEmptyEntries)
               .Select(s => int.TryParse(s.Trim(), out int val) ? val : -1)
               .Where(x => x > 0)
               .ToList();
        }

        public void Reset()
        {
            Title = string.Empty;
            Type = "Manga";
            Author = string.Empty;
            PublicationStatus = string.Empty;
            TotalVolumes = 0;
            TotalOwned = 0;
            Rating = 0;
            CoverUrl = string.Empty;
            CoverImagePreview = string.Empty;
            OwnedVolumesString = string.Empty;
            Notes = string.Empty;
            Description = string.Empty;
            IsComplete = false;
            ErrorMessage = string.Empty;
        }

        private void ClearAllButTitle()
        {
            Author = string.Empty;
            Type = "Manga";
            PublicationStatus = string.Empty;
            TotalVolumes = 0;
            TotalOwned = 0;
            Rating = 0;
            CoverUrl = string.Empty;
            CoverImagePreview = string.Empty;
            OwnedVolumesString = string.Empty;
            Notes = string.Empty;
            Description = string.Empty;
            IsComplete = false;
            ErrorMessage = string.Empty;
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return;

            backingStore = value;
            OnPropertyChanged(propertyName);
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
