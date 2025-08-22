using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.ViewModels
{
    public class StatsViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionService _collectionService;
        private readonly IStatsService _statsService;

        private SeriesStats _stats;
        public SeriesStats Stats
        {
            get => _stats;
            set { _stats = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public StatsViewModel(ICollectionService collectionService, IStatsService statsService)
        {
            _collectionService = collectionService;
            _statsService = statsService;
        }

        public async Task LoadAsync()
        {
            var all = await _collectionService.GetAllAsync();
            Stats = _statsService.CalculateStats(all);
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
