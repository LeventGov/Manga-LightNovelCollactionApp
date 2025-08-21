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
    public class CollectionViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionService _collectionService;

        private string _searchQuery = "";
        private string _selectedType = "Alle types";
        private string _selectedStatus = "Alle statussen";
        private string _selectedSort = "Titel";
        private bool _useGridView = true;
        private List<Manga> _allItems = new();

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<CollectionMangaViewModel> Filtered { get; } = new();

        public ObservableCollection<string> TypeOptions { get; } = new() { "Alle types", "Manga", "Light Novel" };
        public ObservableCollection<string> StatusOptions { get; } = new() { "Alle statussen", "Lopend", "Voltooid" };
        public ObservableCollection<string> SortOptions { get; } = new() { "Titel", "Auteur", "Status" };

        public string SearchQuery
        {
            get => _searchQuery;
            set { if (_searchQuery != value) { _searchQuery = value; OnPropertyChanged(); ApplyFilter(); } }
        }

        public string SelectedType
        {
            get => _selectedType;
            set { if (_selectedType != value) { _selectedType = value; OnPropertyChanged(); ApplyFilter(); } }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set { if (_selectedStatus != value) { _selectedStatus = value; OnPropertyChanged(); ApplyFilter(); } }
        }

        public string SelectedSort
        {
            get => _selectedSort;
            set { if (_selectedSort != value) { _selectedSort = value; OnPropertyChanged(); ApplyFilter(); } }
        }

        public bool UseGridView
        {
            get => _useGridView;
            set { if (_useGridView != value) { _useGridView = value; OnPropertyChanged(); } }
        }

        public ICommand ToggleViewCommand { get; }
        public ICommand ResetFilterCommand { get; }
        public ICommand ToDetailsCommand { get; }

        public CollectionViewModel(ICollectionService collectionService)
        {
            _collectionService = collectionService;

            ToggleViewCommand = new Command(() => UseGridView = !UseGridView);
            ResetFilterCommand = new Command(() =>
            {
                SearchQuery = "";
                SelectedType = "Alle types";
                SelectedStatus = "Alle statussen";
                SelectedSort = "Titel";
            });
            ToDetailsCommand = new Command<int>(async (id) =>
            {
                await Shell.Current.GoToAsync($"//ItemDetailsPage?id={id}");
            });
        }

        public async Task LoadAsync()
        {
            _allItems = (await _collectionService.GetAllAsync()).ToList();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Manga> items = _allItems;

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var query = SearchQuery.ToLowerInvariant();
                items = items.Where(m =>
                    (m.Title ?? "").ToLowerInvariant().Contains(query) ||
                    (m.Author ?? "").ToLowerInvariant().Contains(query));
            }

            if (SelectedType != null && SelectedType != "Alle types")
                items = items.Where(m => m.Type == SelectedType);

            if (SelectedStatus != null && SelectedStatus != "Alle statussen")
                items = items.Where(m => PublicationStatusToNL(m.PublicationStatus ?? "") == SelectedStatus);

            items = SelectedSort switch
            {
                "Titel" => items.OrderBy(m => m.Title),
                "Auteur" => items.OrderBy(m => m.Author),
                "Status" => items.OrderBy(m => m.PublicationStatus),
                _ => items.OrderBy(m => m.Title)
            };

            Filtered.Clear();
            foreach (var item in items)
                Filtered.Add(new CollectionMangaViewModel(item));
        }

        private static string PublicationStatusToNL(string status)
        {
            return status switch
            {
                "RELEASING" => "Lopend",
                "NOT_YET_RELEASED" => "Lopend",
                "FINISHED" => "Voltooid",
                "CANCELLED" => "Geannuleerd",
                "HIATUS" => "Pauze",
                "Lopend" => "Lopend",
                "Voltooid" => "Voltooid",
                _ => "Onbekend"
            };
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
