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
        private string _publicationStatus = string.Empty;
        private string _coverUrl = string.Empty;
        private string _coverImagePreview = string.Empty;
        private string _ownedVolumesString = string.Empty;
        private string _notes = string.Empty;
        private string _errorMessage = string.Empty;
        private int _totalVolumes;
        private int _rating;
        private bool _isComplete;

        public bool HasCoverImage => !string.IsNullOrEmpty(CoverImagePreview);
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ObservableCollection<string> TypeOptions { get; } = new()
        {
            "Manga",
            "Light Novel"
        };

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string Type
        {
            get => _type;
            set => SetProperty(ref _type, value);
        }

        public string Author
        {
            get => _author;
            set => SetProperty(ref _author, value);
        }

        public string PublicationStatus
        {
            get => _publicationStatus;
            set => SetProperty(ref _publicationStatus, value);
        }

        public string CoverUrl
        {
            get => _coverUrl;
            set => SetProperty(ref _coverUrl, value);
        }

        public string CoverImagePreview
        {
            get => _coverImagePreview;
            set
            {
                SetProperty(ref _coverImagePreview, value);
                OnPropertyChanged(nameof(HasCoverImage));
            }
        }

        public string OwnedVolumesString
        {
            get => _ownedVolumesString;
            set => SetProperty(ref _ownedVolumesString, value);
        }

        public int TotalVolumes
        {
            get => _totalVolumes;
            set => SetProperty(ref _totalVolumes, value);
        }

        public int Rating
        {
            get => _rating;
            set => SetProperty(ref _rating, value);
        }

        public bool IsComplete
        {
            get => _isComplete;
            set => SetProperty(ref _isComplete, value);
        }

        public string Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                SetProperty(ref _errorMessage, value);
                OnPropertyChanged(nameof(HasError));
            }
        }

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
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync("//MainPage"));
        }

        private async Task OnAniListFill()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "Voer eerst een titel in om te zoeken.";
                return;
            }

            try
            {
                var results = await _aniListService.SearchMangaAsync(Title);

                if (results == null || !results.Any())
                {
                    ErrorMessage = $"'{Title}' niet gevonden. Controleer de spelling of voeg handmatig toe.";
                    return;
                }

                var info = results.First();

                if (string.IsNullOrEmpty(info.Title))
                {
                    ErrorMessage = $"Geen geldige gegevens gevonden voor '{Title}'. Voeg handmatig toe.";
                    return;
                }

                Title = info.Title;

                if (!string.IsNullOrEmpty(info.Author))
                    Author = info.Author;

                if (!string.IsNullOrEmpty(info.Type))
                    Type = info.Type;

                if (!string.IsNullOrEmpty(info.PublicationStatus))
                    PublicationStatus = info.PublicationStatus;

                if (info.TotalVolumes > 0)
                    TotalVolumes = info.TotalVolumes;

                if (!string.IsNullOrEmpty(info.CoverUrl))
                {
                    await DownloadAndSaveCoverImage(info.CoverUrl);
                }
            }
            catch
            {
                ErrorMessage = "Er ging iets mis bij het zoeken. Probeer opnieuw of voeg handmatig toe.";
            }
        }

        private async Task DownloadAndSaveCoverImage(string imageUrl)
        {
            try
            {
                using var httpClient = new HttpClient();
                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

                var fileName = $"cover_{Guid.NewGuid()}.jpg";
                var localPath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "covers", fileName);

                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(localPath)!);

                await System.IO.File.WriteAllBytesAsync(localPath, imageBytes);

                CoverUrl = localPath;
                CoverImagePreview = localPath;
            }
            catch
            {
                CoverUrl = imageUrl;
                CoverImagePreview = imageUrl;
            }
        }

        private async Task OnSelectImage()
        {
            ErrorMessage = string.Empty;

            try
            {
                var fileResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecteer een cover afbeelding",
                    FileTypes = FilePickerFileType.Images
                });

                if (fileResult != null)
                {
                    var fileName = $"cover_{Guid.NewGuid()}{System.IO.Path.GetExtension(fileResult.FileName)}";
                    var localPath = System.IO.Path.Combine(FileSystem.AppDataDirectory, "covers", fileName);

                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(localPath)!);

                    using var sourceStream = await fileResult.OpenReadAsync();
                    using var targetStream = System.IO.File.OpenWrite(localPath);
                    await sourceStream.CopyToAsync(targetStream);

                    CoverUrl = localPath;
                    CoverImagePreview = localPath;
                }
            }
            catch
            {
                ErrorMessage = "Kon afbeelding niet selecteren. Probeer opnieuw.";
            }
        }

        private async Task OnAdd()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "Titel is verplicht!";
                return;
            }

            try
            {
                var manga = new Manga
                {
                    Title = Title,
                    Type = Type,
                    Author = Author,
                    TotalVolumes = TotalVolumes,
                    PublicationStatus = PublicationStatus,
                    Rating = Rating,
                    CoverUrl = CoverUrl,
                    OwnedVolumes = ParseOwnedVolumes(),
                    IsComplete = IsComplete,
                    Notes = Notes
                };

                await _collectionService.AddAsync(manga);

                await Shell.Current.GoToAsync("//MainPage");
            }
            catch
            {
                ErrorMessage = "Kon item niet toevoegen aan collectie. Probeer opnieuw.";
            }
        }

        private List<int> ParseOwnedVolumes()
        {
            if (string.IsNullOrWhiteSpace(OwnedVolumesString))
                return new List<int>();

            return OwnedVolumesString
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.TryParse(x.Trim(), out var i) ? i : (int?)null)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .ToList();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void SetProperty<T>(ref T backingStore, T value, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return;

            backingStore = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
