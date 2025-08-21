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
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionService _collectionService;
        private int _mangaCount;
        private int _lightNovelCount;

        public event PropertyChangedEventHandler PropertyChanged;

        public int MangaCount
        {
            get => _mangaCount;
            set { if (_mangaCount != value) { _mangaCount = value; OnPropertyChanged(); } }
        }

        public int LightNovelCount
        {
            get => _lightNovelCount;
            set { if (_lightNovelCount != value) { _lightNovelCount = value; OnPropertyChanged(); } }
        }

        public ObservableCollection<Manga> RecentManga { get; } = new();

        public bool IsRecentEmpty => RecentManga.Count == 0;
        public bool IsRecentNotEmpty => RecentManga.Count > 0;

        public ICommand ToCollectionCommand { get; }
        public ICommand ToAddCommand { get; }
        public ICommand ToStatsCommand { get; }
        public ICommand ToImportExportCommand { get; }
        public ICommand ToItemDetailsCommand { get; }
        public ICommand ToAllRecentCommand { get; }

        public MainViewModel(ICollectionService collectionService)
        {
            _collectionService = collectionService;

            ToCollectionCommand = new Command(async () => await Shell.Current.GoToAsync("//CollectionPage"));
            ToAddCommand = new Command(async () => await Shell.Current.GoToAsync("//AddItemPage"));
            ToStatsCommand = new Command(async () => await Shell.Current.GoToAsync("//StatsPage"));
            ToImportExportCommand = new Command(async () => await Shell.Current.GoToAsync("//ImportExportPage"));
            ToItemDetailsCommand = new Command<string>(async (id) =>
                await Shell.Current.GoToAsync($"//ItemDetailsPage?id={id}"));
            ToAllRecentCommand = new Command(async () => await Shell.Current.GoToAsync("//RecentPage"));

            RecentManga.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(IsRecentEmpty));
                OnPropertyChanged(nameof(IsRecentNotEmpty));
            };
        }

        public async Task LoadAsync()
        {
            var allItems = await _collectionService.GetAllAsync();

            MangaCount = allItems.Count(m => m.Type.Equals("Manga", StringComparison.OrdinalIgnoreCase));
            LightNovelCount = allItems.Count(m => m.Type.Equals("Light Novel", StringComparison.OrdinalIgnoreCase));

            RecentManga.Clear();
            foreach (var item in allItems.OrderByDescending(m => m.Id).Take(5))
                RecentManga.Add(item);

            OnPropertyChanged(nameof(IsRecentEmpty));
            OnPropertyChanged(nameof(IsRecentNotEmpty));
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
