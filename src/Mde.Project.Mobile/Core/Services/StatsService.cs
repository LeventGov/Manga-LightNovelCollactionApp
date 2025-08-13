using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Models;
using Mde.Project.Mobile.Core.Interfaces;

namespace Mde.Project.Mobile.Core.Services
{
    public class StatsService : IStatsService
    {
        public SeriesStats CalculateStats(List<Manga> collection)
        {
            return new SeriesStats
            {
                MangaCount = collection.Count(m => m.Type == "Manga"),
                LightNovelCount = collection.Count(m => m.Type == "Light Novel"),
                CompletedSeries = collection.Count(m => m.IsComplete),
                MissingVolumes = collection.Sum(m => m.TotalVolumes - (m.OwnedVolumes?.Count ?? 0)),
                MostOwnedSeries = collection
                    .GroupBy(m => m.Title)
                    .OrderByDescending(g => g.Count())
                    .Take(3)
                    .Select(g => g.Key)
                    .ToList()
            };
        }

        public List<int> GetMissingVolumes(Manga manga)
        {
            if (manga.OwnedVolumes == null)
                return Enumerable.Range(1, manga.TotalVolumes).ToList();
            return Enumerable.Range(1, manga.TotalVolumes).Except(manga.OwnedVolumes).ToList();
        }

        public List<string> GetMostOwnedSeries(List<Manga> collection, int topN = 3)
        {
            return collection
                .GroupBy(m => m.Title)
                .OrderByDescending(g => g.Count())
                .Take(topN)
                .Select(g => g.Key)
                .ToList();
        }
    }
}
