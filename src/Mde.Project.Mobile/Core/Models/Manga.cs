using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Models
{
    public class Manga
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Author { get; set; }
        public int TotalVolumes { get; set; }
        public List<int> OwnedVolumes { get; set; } = new();
        public bool IsComplete { get; set; }
        public string PublicationStatus { get; set; }
        public int Rating { get; set; }
        public string CoverUrl { get; set; }
        public string Notes { get; set; }
        public List<string> Genres { get; set; } = new();
    }
}
