using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Models;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IStatsService
    {
        SeriesStats CalculateStats(List<Manga> collection);
        List<int> GetMissingVolumes(Manga manga);
        List<string> GetMostOwnedSeries(List<Manga> collection, int topN = 3);
    }
}
