using Mde.Project.Mobile.Core.Helpers;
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
    public class BookEditViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionService _collectionService;
        private readonly IAniListService _aniListService;
        private Manga _originalManga;
        private string _coverUrl = string.Empty;
        private string _coverImagePreview = string.Empty;
        private string _errorMessage = string.Empty;
        private ObservableCollection<Manga> _searchResults = new();
        private Manga? _selectedSearchResult;
        private bool _showSuggestions = false;

        public ObservableCollection<Manga> SearchResults
        {
            get => _searchResults;
            set { _searchResults = value; OnPropertyChanged(); }
        }

        public Manga? SelectedSearchResult
        {
            get => _selectedSearchResult;
            set
            {
                SetProperty(ref _selectedSearchResult, value);
                if (value != null)
                {
                    FillFormFromSearch(value);
                    HideSuggestions();
                }
            }
        }

        public bool ShowSuggestions
        {
            get => _showSuggestions;
            set
            {
                SetProperty(ref _showSuggestions, value);
                OnPropertyChanged(nameof(ShowSuggestions));
            }
        }

        public ObservableCollection<string> TypeOptions { get; } = new() { "Manga", "Light Novel" };
        public ObservableCollection<string> StatusOptions { get; } = new() { "Lopend", "Voltooid", "Pauze", "Geannuleerd" };
        public ObservableCollection<string> GenreList { get; } = new();
        public ObservableCollection<int> VolumeList { get; } = new();
        public ObservableCollection<int> IrregularVolumes { get; } = new();

        public string VolumesDisplay => _originalManga != null && _originalManga.OwnedVolumes != null && _originalManga.OwnedVolumes.Count > 0
            ? string.Join(", ", _originalManga.OwnedVolumes.OrderBy(x => x))
            : "Nog geen volumes in bezit";
        public int OwnedCount => _originalManga?.OwnedVolumes?.Count ?? 0;

        public string Title
        {
            get => _originalManga?.Title ?? "";
            set { if (_originalManga != null) { _originalManga.Title = value; OnPropertyChanged(); } }
        }
        public string Author
        {
            get => _originalManga?.Author ?? "";
            set { if (_originalManga != null) { _originalManga.Author = value; OnPropertyChanged(); } }
        }
        public string Description
        {
            get => _originalManga?.Description ?? "";
            set { if (_originalManga != null) { _originalManga.Description = value; OnPropertyChanged(); } }
        }
        public string Type
        {
            get => string.IsNullOrWhiteSpace(_originalManga?.Type) ? TypeOptions.First() : _originalManga.Type;
            set { if (_originalManga != null) { _originalManga.Type = value; OnPropertyChanged(); } }
        }
        public string Status
        {
            get
            {
                if (_originalManga == null || string.IsNullOrWhiteSpace(_originalManga.PublicationStatus))
                    return StatusOptions.First();
                return PublicationStatusHelper.ToNL(_originalManga.PublicationStatus);
            }
            set
            {
                if (_originalManga != null)
                {
                    _originalManga.PublicationStatus = PublicationStatusHelper.ToApi(value);
                    OnPropertyChanged();
                }
            }
        }
        public string TotalVolumes
        {
            get => _originalManga?.TotalVolumes.ToString() ?? "0";
            set { if (_originalManga != null && int.TryParse(value, out int vol)) { _originalManga.TotalVolumes = vol; OnPropertyChanged(); } }
        }
        public string Rating
        {
            get => _originalManga?.Rating.ToString() ?? "0";
            set { if (_originalManga != null && int.TryParse(value, out int r)) { _originalManga.Rating = Math.Clamp(r, 0, 5); OnPropertyChanged(); } }
        }
        public bool IsComplete
        {
            get => _originalManga?.IsComplete ?? false;
            set
            {
                if (_originalManga != null)
                {
                    _originalManga.IsComplete = value;
                    OnPropertyChanged();

                    if (value)
                    {
                        int total = 0;
                        if (int.TryParse(TotalVolumes, out int tv) && tv > 0)
                            total = tv;
                        else if (_originalManga.OwnedVolumes != null && _originalManga.OwnedVolumes.Count > 0)
                            total = _originalManga.OwnedVolumes.Max();

                        if (total > 0)
                        {
                            _originalManga.OwnedVolumes = Enumerable.Range(1, total).ToList();
                            OnPropertyChanged(nameof(VolumesDisplay));
                            OnPropertyChanged(nameof(OwnedCount));
                        }
                        else
                        {
                            ErrorMessage = "Vul eerst het totaal aantal volumes in om alle volumes toe te voegen.";
                        }
                    }
                }
            }
        }
        public string Notes
        {
            get => _originalManga?.Notes ?? "";
            set { if (_originalManga != null) { _originalManga.Notes = value; OnPropertyChanged(); } }
        }
        public string CoverUrl
        {
            get => _coverUrl;
            set { _coverUrl = value; OnPropertyChanged(); }
        }
        public string CoverImagePreview
        {
            get => _coverImagePreview;
            set { _coverImagePreview = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasCoverImage)); }
        }
        public bool HasCoverImage => !string.IsNullOrEmpty(CoverImagePreview);

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasError)); }
        }
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AniListFillCommand { get; }
        public ICommand SelectImageCommand { get; }
        public ICommand RemoveGenreCommand { get; }
        public ICommand RemoveVolumeCommand { get; }

        public BookEditViewModel(ICollectionService collectionService, IAniListService aniListService)
        {
            _collectionService = collectionService;
            _aniListService = aniListService;
            SaveCommand = new Command(async () => await SaveManga());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            AniListFillCommand = new Command(async () => await OnAniListFill());
            SelectImageCommand = new Command(async () => await OnSelectImage());
            RemoveGenreCommand = new Command<string>(RemoveGenre);
            RemoveVolumeCommand = new Command<int>(RemoveVolume);
        }

        public async Task LoadAsync(int mangaId)
        {
            try
            {
                if (mangaId <= 0) throw new ArgumentException("Geen geldig id opgegeven.");
                _originalManga = await _collectionService.GetByIdAsync(mangaId);

                if (_originalManga == null)
                {
                    ErrorMessage = "Manga niet gevonden in collectie.";
                    return;
                }
                _originalManga.OwnedVolumes ??= new();
                _originalManga.Genres ??= new();

                GenreList.Clear();
                foreach (var g in _originalManga.Genres.Distinct(StringComparer.OrdinalIgnoreCase))
                    GenreList.Add(g);

                CoverUrl = _originalManga.CoverUrl ?? "";
                CoverImagePreview = !string.IsNullOrEmpty(_originalManga.CoverUrl) && File.Exists(_originalManga.CoverUrl) ? _originalManga.CoverUrl : null;

                OnPropertyChanged(null);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kon manga niet laden: {ex.Message}";
            }
        }

        public void AddGenre(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;
            var norm = char.ToUpper(input[0]) + input.Substring(1).ToLower();
            if (!GenreList.Contains(norm, StringComparer.OrdinalIgnoreCase))
                GenreList.Add(norm);
        }
        private void RemoveGenre(string genre) => GenreList.Remove(genre);

        public void AddVolume(int nr)
        {
            if (_originalManga != null)
            {
                _originalManga.OwnedVolumes ??= new List<int>();
                _originalManga.OwnedVolumes.Add(nr);
                OnPropertyChanged(nameof(VolumesDisplay));
                OnPropertyChanged(nameof(OwnedCount));
            }
        }
        public void RemoveVolume(int nr)
        {
            if (_originalManga != null && _originalManga.OwnedVolumes != null)
            {
                var idx = _originalManga.OwnedVolumes.IndexOf(nr);
                if (idx >= 0)
                    _originalManga.OwnedVolumes.RemoveAt(idx);
                OnPropertyChanged(nameof(VolumesDisplay));
                OnPropertyChanged(nameof(OwnedCount));
            }
        }
        public void AddSequentialVolume()
        {
            if (_originalManga == null) return;
            var alle = _originalManga.OwnedVolumes ?? new List<int>();
            int maxVol = int.TryParse(TotalVolumes, out var tv) ? tv : 0;
            int next = 1;
            while (alle.Contains(next) && (maxVol == 0 || next <= maxVol))
                next++;
            AddVolume(next);
        }

        private async Task OnAniListFill()
        {
            ErrorMessage = "";
            SearchResults.Clear();
            ShowSuggestions = false;

            if (string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "Voer eerst een titel in om te zoeken.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Type))
            {
                ErrorMessage = "Selecteer eerst het type.";
                return;
            }
            ClearAllButSomeExceptions();

            try
            {
                var results = await _aniListService.SearchBookAsync(Title, Type);
                var filtered = results.Where(m =>
            string.Equals(m.Type, this.Type, StringComparison.OrdinalIgnoreCase)).ToList();

                if (filtered == null || !filtered.Any())
                {
                    ErrorMessage = $"Geen resultaten voor '{Title}'.";
                    return;
                }

                foreach (var item in filtered)
                    SearchResults.Add(item);

                ShowSuggestions = SearchResults.Count > 0;
            }
            catch
            {
                ErrorMessage = "Er ging iets mis bij het zoeken. Probeer opnieuw.";
            }
        }

        private async void FillFormFromSearch(Manga selected)
        {
            Title = selected.Title ?? Title;
            Author = selected.Author ?? Author;
            Type = string.IsNullOrWhiteSpace(selected.Type) ? TypeOptions.First() : selected.Type;
            Status = string.IsNullOrWhiteSpace(selected.PublicationStatus) ? StatusOptions.First() : PublicationStatusHelper.ToNL(selected.PublicationStatus);
            TotalVolumes = selected.TotalVolumes > 0 ? selected.TotalVolumes.ToString() : "0";
            Description = CleanDescription(selected.Description ?? "");
            GenreList.Clear();
            if (selected.Genres != null)
                foreach (var g in selected.Genres)
                    AddGenre(g);

            if (!string.IsNullOrEmpty(selected.CoverUrl))
                await DownloadAndSaveCoverImage(selected.CoverUrl);

            OnPropertyChanged(null);
        }

        private void ClearAllButSomeExceptions()
        {
            Author = string.Empty;
            Status = string.Empty;
            TotalVolumes = "0";
            Rating = "0";
            CoverUrl = string.Empty;
            CoverImagePreview = string.Empty;
            Notes = string.Empty;
            Description = string.Empty;
            ErrorMessage = string.Empty;
            GenreList.Clear();
        }

        private string CleanDescription(string? raw)
        {
            if (string.IsNullOrEmpty(raw))
                return "";

            var desc = raw.Replace("<br>", "\n")
                          .Replace("<br/>", "\n")
                          .Replace("<br />", "\n")
                          .Replace("<i>", "")
                          .Replace("</i>", "")
                          .Replace("&nbsp;", " ")
                          .Replace("&quot;", "\"")
                          .Replace("&amp;", "&")
                          .Trim();

            int minIdx = desc.Length;

            int sourceIdx = desc.IndexOf("(Source:", StringComparison.OrdinalIgnoreCase);
            if (sourceIdx >= 0 && sourceIdx < minIdx)
                minIdx = sourceIdx;

            int noteIdx = desc.IndexOf("Note:", StringComparison.OrdinalIgnoreCase);
            if (noteIdx >= 0 && noteIdx < minIdx)
                minIdx = noteIdx;

            if (minIdx < desc.Length)
                desc = desc.Substring(0, minIdx);

            return desc.Trim();
        }

        private void HideSuggestions()
        {
            ShowSuggestions = false;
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
                    var fileName = $"cover_{Guid.NewGuid()}{Path.GetExtension(fileResult.FileName)}";
                    var localPath = Path.Combine(FileSystem.AppDataDirectory, "covers", fileName);

                    Directory.CreateDirectory(Path.GetDirectoryName(localPath)!);

                    using var sourceStream = await fileResult.OpenReadAsync();
                    using var targetStream = File.OpenWrite(localPath);
                    await sourceStream.CopyToAsync(targetStream);

                    CoverUrl = localPath;
                    CoverImagePreview = localPath;
                    if (_originalManga != null) _originalManga.CoverUrl = localPath;
                }
            }
            catch
            {
                ErrorMessage = "Kon afbeelding niet selecteren. Probeer opnieuw.";
            }
        }

        private async Task DownloadAndSaveCoverImage(string imageUrl)
        {
            try
            {
                using var httpClient = new HttpClient();
                var imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

                var fileName = $"cover_{Guid.NewGuid()}.jpg";
                var localPath = Path.Combine(FileSystem.AppDataDirectory, "covers", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(localPath)!);
                await File.WriteAllBytesAsync(localPath, imageBytes);

                CoverUrl = localPath;
                CoverImagePreview = localPath;
                if (_originalManga != null) _originalManga.CoverUrl = localPath;
            }
            catch
            {
                CoverUrl = imageUrl;
                CoverImagePreview = imageUrl;
                if (_originalManga != null) _originalManga.CoverUrl = imageUrl;
            }
        }

        private async Task SaveManga()
        {
            if (_originalManga == null)
            {
                ErrorMessage = "Er is geen manga om op te slaan.";
                return;
            }

            _originalManga.Title = this.Title;
            _originalManga.Author = this.Author;
            _originalManga.Description = this.Description;
            _originalManga.Type = this.Type;
            _originalManga.PublicationStatus = PublicationStatusHelper.ToApi(this.Status);
            _originalManga.TotalVolumes = int.TryParse(this.TotalVolumes, out int tv) ? tv : 0;
            _originalManga.Rating = int.TryParse(this.Rating, out int r) ? Math.Clamp(r, 0, 5) : 0;
            _originalManga.IsComplete = this.IsComplete;
            _originalManga.Notes = this.Notes;
            _originalManga.Genres = GenreList.ToList();

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Bevestigen",
                "Weet je zeker dat je deze wijzigingen wilt opslaan?",
                "Ja", "Nee");
            if (!confirm) return;

            try
            {
                await _collectionService.UpdateAsync(_originalManga);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kon niet opslaan: {ex.Message}";
                await Application.Current.MainPage.DisplayAlert("Fout", ErrorMessage, "OK");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value)) return;
            backingStore = value;
            OnPropertyChanged(propertyName);
        }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
