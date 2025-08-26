using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Models;
using Mde.Project.Mobile.Core.Interfaces;
using static Mde.Project.Mobile.Core.Helpers.PublicationStatusHelper;

namespace Mde.Project.Mobile.Core.Services
{
    public class StatsService : IStatsService
    {
        public SeriesStats CalculateStats(List<Manga> collection)
        {
            int totalVolumes = collection.Sum(m => m.TotalVolumes);
            int ownedVolumes = collection.Sum(m => (m.OwnedVolumes?.Count ?? 0));
            int missingVolumes = collection.Sum(m =>
            {
                if (IsFinished(m.PublicationStatus))
                {
                    var owned = m.OwnedVolumes?.Count ?? 0;
                    return m.TotalVolumes > 0 ? m.TotalVolumes - owned : 0;
                }
                return (m.TotalVolumes == 0) ? 1 : Math.Max(1, m.TotalVolumes - (m.OwnedVolumes?.Count ?? 0));
            });
            int completeSeries = collection.Count(m => m.IsComplete);
            int mangaCount = collection.Count(m => m.Type == "Manga");
            int lightNovelCount = collection.Count(m => m.Type == "Light Novel");
            int totalSeries = collection.Count;

            int statusVoltooid = collection.Count(m => IsFinished(m.PublicationStatus));
            int statusLopend = collection.Count(m => ToNL(m.PublicationStatus) == "Lopend");
            int statusPauze = collection.Count(m => ToNL(m.PublicationStatus) == "Pauze");

            var ratings = collection.Select(m => m.Rating).Where(r => r > 0).ToList();
            double avgRating = ratings.Count > 0 ? ratings.Average() : 0;

            double percentCompleted = (totalSeries > 0) ? (double)completeSeries / totalSeries * 100 : 0;

            var largest = collection
                .GroupBy(m => m.Title)
                .Select(g => new SeriesStats.LargestSerie
                {
                    Title = g.Key,
                    Owned = g.Sum(x => x.OwnedVolumes?.Count ?? 0)
                })
                .OrderByDescending(x => x.Owned)
                .Take(5)
                .ToList();

            var recent = collection
                .OrderByDescending(m => m.Id)
                .Take(5)
                .ToList();

            return new SeriesStats
            {
                MangaCount = mangaCount,
                LightNovelCount = lightNovelCount,
                CompletedSeries = completeSeries,
                TotalSeries = totalSeries,
                TotalVolumes = totalVolumes,
                OwnedVolumes = ownedVolumes,
                MissingVolumes = missingVolumes,
                PercentCompleted = percentCompleted,
                AverageRating = avgRating,
                StatusLopend = statusLopend,
                StatusVoltooid = statusVoltooid,
                StatusPauze = statusPauze,
                LargestSeries = largest,
                RecentAdded = recent,
                MostOwnedSeries = GetMostOwnedSeries(collection)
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
                .OrderByDescending(g => g.Sum(m => m.OwnedVolumes?.Count ?? 0))
                .Take(topN)
                .Select(g => g.Key)
                .ToList();
        }

        private static bool IsFinished(string status) =>
            status == "FINISHED" || status == "Voltooid";
    }
}
