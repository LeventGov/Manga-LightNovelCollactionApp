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

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<string> TypeOptions { get; } = new() { "Manga", "Light Novel" };
        public ObservableCollection<string> StatusOptions { get; } = new() { "Lopend", "Voltooid", "Pauze", "Geannuleerd" };

        public ObservableCollection<string> GenreList { get; } = new();
        public ObservableCollection<int> VolumeList { get; } = new();
        public ObservableCollection<int> IrregularVolumes { get; } = new();
        public string VolumesDisplay => _originalManga != null && _originalManga.OwnedVolumes != null && _originalManga.OwnedVolumes.Count > 0 ? string.Join(", ", _originalManga.OwnedVolumes.OrderBy(x => x)) : "Nog geen volumes in bezit";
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
            get => _originalManga?.Description ?? ""; set 
            { if (_originalManga != null) 
                { 
                    _originalManga.Description = value; OnPropertyChanged(); 
                } 
            } 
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
        public void AddIrregularVolume(int nr)
        {
            if (_originalManga != null)
            {
                _originalManga.OwnedVolumes ??= new List<int>();
                _originalManga.OwnedVolumes.Add(nr);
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
                    ErrorMessage = $"'{Title}' niet gevonden. Controleer de spelling of vul handmatig aan.";
                    return;
                }

                var info = results.First();
                if (string.IsNullOrEmpty(info.Title))
                {
                    ErrorMessage = $"Geen geldige gegevens gevonden voor '{Title}'.";
                    return;
                }

                Title = info.Title;
                Author = info.Author ?? "";
                Type = string.IsNullOrWhiteSpace(info.Type) ? TypeOptions.First() : info.Type;
                Status = string.IsNullOrWhiteSpace(info.PublicationStatus) ? StatusOptions.First() : PublicationStatusHelper.ToNL(info.PublicationStatus);
                TotalVolumes = info.TotalVolumes > 0 ? info.TotalVolumes.ToString() : "0";
                Description = info.Description ?? "";
                GenreList.Clear();
                if (info.Genres != null)
                    foreach (var g in info.Genres)
                        AddGenre(g);

                if (!string.IsNullOrEmpty(info.CoverUrl))
                    await DownloadAndSaveCoverImage(info.CoverUrl);

                OnPropertyChanged(null);
            }
            catch
            {
                ErrorMessage = "Er ging iets mis bij het zoeken. Probeer opnieuw.";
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

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
