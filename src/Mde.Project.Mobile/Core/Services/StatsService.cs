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
            int totalVolumes = collection.Sum(m => m.TotalVolumes);
            int ownedVolumes = collection.Sum(m => (m.OwnedVolumes?.Count ?? 0));
            int missingVolumes = collection.Sum(m =>
            {
                if (IsFinished(m.PublicationStatus))
                {
                    var owned = m.OwnedVolumes?.Count ?? 0;
                    return m.TotalVolumes > 0 ? m.TotalVolumes - owned : 0;
                }
                // Ongoing of onbekend → altijd minstens 1 missing tonen
                return (m.TotalVolumes == 0) ? 1 : Math.Max(1, m.TotalVolumes - (m.OwnedVolumes?.Count ?? 0));
            });
            int completeSeries = collection.Count(m => m.IsComplete);
            int mangaCount = collection.Count(m => m.Type == "Manga");
            int lightNovelCount = collection.Count(m => m.Type == "Light Novel");

            int lopend = collection.Count(m => MapStatus(m.PublicationStatus) == "Lopend");
            int voltooid = collection.Count(m => MapStatus(m.PublicationStatus) == "Voltooid");
            int pauze = collection.Count(m => MapStatus(m.PublicationStatus) == "Pauze");

            var ratings = collection.Select(m => m.Rating).Where(r => r > 0).ToList();
            double avgRating = ratings.Count > 0 ? ratings.Average() : 0;

            double percentCompleted = totalVolumes > 0 ? (double)ownedVolumes / totalVolumes * 100 : 0;

            var largest = collection
                .OrderByDescending(m => m.TotalVolumes)
                .Take(5)
                .Select(m => new SeriesStats.LargestSerie
                {
                    Title = m.Title,
                    Owned = m.OwnedVolumes?.Count ?? 0,
                    Total = m.TotalVolumes
                })
                .ToList();

            var recent = collection
                .OrderByDescending(m => m.Id)
                .Take(5)
                .ToList();

            var mostOwned = GetMostOwnedSeries(collection, 3);

            return new SeriesStats
            {
                MangaCount = mangaCount,
                LightNovelCount = lightNovelCount,
                CompletedSeries = completeSeries,
                TotalVolumes = totalVolumes,
                OwnedVolumes = ownedVolumes,
                MissingVolumes = missingVolumes,
                PercentCompleted = percentCompleted,
                AverageRating = avgRating,
                StatusLopend = lopend,
                StatusVoltooid = voltooid,
                StatusPauze = pauze,
                LargestSeries = largest,
                RecentAdded = recent,
                MostOwnedSeries = mostOwned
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

        private static string MapStatus(string status) =>
            status switch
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
}
