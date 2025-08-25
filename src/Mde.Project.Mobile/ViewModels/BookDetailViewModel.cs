using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mde.Project.Mobile.ViewModels
{
    public class BookDetailViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionService _collectionService;
        private readonly IStatsService _statsService;

        private Manga _manga;

        public event PropertyChangedEventHandler PropertyChanged;

        public Manga Manga
        {
            get => _manga;
            set { _manga = value; OnPropertyChanged(); RefreshDisplayFields(); }
        }

        public string StatusDisplay => MapStatus(Manga?.PublicationStatus ?? "");
        public string VolumeProgressDisplay => $"{OwnedCount}/{TotalCountDisplay}";
        public string ProgressPercentage => Progress > 0 ? $"({Progress:P1})" : "";
        public int OwnedCount => Manga?.OwnedVolumes?.Distinct().Count() ?? 0;
        public string TotalCountDisplay => (Manga?.TotalVolumes ?? 0) > 0 ? Manga.TotalVolumes.ToString() : "-";
        public int TotalCount => Manga?.TotalVolumes ?? 0;
        public double Progress => (Manga?.TotalVolumes ?? 0) > 0 ? (double)OwnedCount / Manga.TotalVolumes : (Manga?.IsComplete == true ? 1 : 0);

        public string GenresDisplay
        {
            get
            {
                if (Manga?.Genres == null || Manga.Genres.Count == 0)
                    return "Geen genres bekend";
                return string.Join(", ", Manga.Genres);
            }
        }

        public string OwnedVolumesDisplay
        {
            get
            {
                if (Manga?.OwnedVolumes == null || Manga.OwnedVolumes.Count == 0)
                    return "Nog geen volumes in bezit";
                var distinct = Manga.OwnedVolumes.Distinct().OrderBy(v => v).ToList();
                return string.Join(", ", distinct);
            }
        }

        public string DuplicatesDisplay
        {
            get
            {
                if (Manga?.OwnedVolumes == null)
                    return "Geen Duplicaten";
                var groups = Manga.OwnedVolumes.GroupBy(x => x).Where(g => g.Count() > 1);
                return groups.Any()
                ? "Dubbele volumes: " + string.Join(", ", groups.Select(g => g.Key + $" ({g.Count()}x)"))
                : "Geen duplicaten";
            }
        }

        public string MissingVolumesDisplay
        {
            get
            {
                if (Manga == null)
                    return "-";

                var owned = Manga.OwnedVolumes?.Distinct().OrderBy(x => x).ToList() ?? new List<int>();
                if (Manga.TotalVolumes == 0)
                {
                    if (Manga.IsComplete)
                        return "Geen missende volumes, je hebt de complete serie";

                    if (owned.Count == 0)
                        return "Onbekend";

                    int maxOwned = owned.Max();
                    var missing = Enumerable.Range(1, maxOwned).Except(owned).ToList();
                    missing.Add(maxOwned + 1);
                    return string.Join(", ", missing);
                }

                var miss = _statsService.GetMissingVolumes(Manga);
                if (miss == null || miss.Count == 0)
                    return "Geen missende volumes";
                return string.Join(", ", miss.OrderBy(x => x));
            }
        }

        public string NotesDisplay => string.IsNullOrWhiteSpace(Manga?.Notes) ? "Geen notities toegevoegd" : Manga.Notes;

        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public BookDetailViewModel(ICollectionService collectionService, IStatsService statsService)
        {
            _collectionService = collectionService;
            _statsService = statsService;

            EditCommand = new Command(async () => await NavigateToEdit());
            DeleteCommand = new Command(async () => await DeleteManga());
        }

        public async Task LoadAsync(int mangaId)
        {
            try
            {
                if (mangaId <= 0) throw new ArgumentException("Geen geldig id opgegeven.");
                Manga = await _collectionService.GetByIdAsync(mangaId);
                if (Manga == null)
                    throw new Exception("Manga niet gevonden in database.");
            }
            catch (Exception ex)
            {
                await Application.Current?.MainPage?.DisplayAlert("Fout", $"Detail kon niet geladen worden: {ex.Message}", "OK");
            }
        }

        private async Task NavigateToEdit()
        {
            if (Manga != null)
                await Shell.Current.GoToAsync($"BookEditPage?id={Manga.Id}");
        }

        private async Task DeleteManga()
        {
            if (Manga == null) return;

            bool answer = await Application.Current.MainPage.DisplayAlert("Bevestigen",
                $"Weet je zeker dat je '{Manga.Title}' wilt verwijderen?", "Ja", "Nee");

            if (answer)
            {
                await _collectionService.DeleteAsync(Manga.Id);
                await Shell.Current.GoToAsync("..");
            }
        }

        private static string MapStatus(string apiStatus) =>
            apiStatus switch
            {
                "RELEASING" or "NOT_YET_RELEASED" or "ONGOING" => "Lopend",
                "FINISHED" or "ENDED" => "Voltooid",
                "CANCELLED" => "Geannuleerd",
                "HIATUS" => "Pauze",
                _ => "Lopend"
            };

        private void RefreshDisplayFields()
        {
            OnPropertyChanged(nameof(StatusDisplay));
            OnPropertyChanged(nameof(VolumeProgressDisplay));
            OnPropertyChanged(nameof(OwnedCount));
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(TotalCountDisplay));
            OnPropertyChanged(nameof(Progress));
            OnPropertyChanged(nameof(OwnedVolumesDisplay));
            OnPropertyChanged(nameof(MissingVolumesDisplay));
            OnPropertyChanged(nameof(DuplicatesDisplay));
            OnPropertyChanged(nameof(NotesDisplay));
            OnPropertyChanged(nameof(ProgressPercentage));
            OnPropertyChanged(nameof(GenresDisplay));
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
