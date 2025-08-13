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
        public int MissingVolumes { get; set; }
        public List<string> MostOwnedSeries { get; set; }
    }
}
