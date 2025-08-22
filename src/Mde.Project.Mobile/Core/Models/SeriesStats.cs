using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Models
{
    public class SeriesStats
    {
        public int MangaCount { get; set; }
        public int LightNovelCount { get; set; }
        public int CompletedSeries { get; set; }
        public int TotalVolumes { get; set; }
        public int OwnedVolumes { get; set; }
        public int MissingVolumes { get; set; }
        public double PercentCompleted { get; set; }
        public double AverageRating { get; set; }
        public int StatusLopend { get; set; }
        public int StatusVoltooid { get; set; }
        public int StatusPauze { get; set; }
        public List<LargestSerie> LargestSeries { get; set; } = new();
        public List<Manga> RecentAdded { get; set; } = new();
        public List<string> MostOwnedSeries { get; set; } = new();

        public class LargestSerie
        {
            public string Title { get; set; }
            public int Owned { get; set; }
            public int Total { get; set; }
            public string OwnedDisplay => $"{Owned}/{Total} volumes";
        }
    }
}
