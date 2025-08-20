using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Models
{
    public class Manga
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Author { get; set; }
        public int TotalVolumes { get; set; }

        [Ignore]
        public List<int> OwnedVolumes { get; set; } = new();
        public bool IsComplete { get; set; }
        public string PublicationStatus { get; set; }
        public int Rating { get; set; }
        public string CoverUrl { get; set; }
        public string Notes { get; set; }

        [Ignore]
        public List<string> Genres { get; set; } = new();

        public string OwnedVolumesJson
        {
            get => JsonSerializer.Serialize(OwnedVolumes ?? new List<int>());
            set
            {
                try
                {
                    OwnedVolumes = string.IsNullOrWhiteSpace(value)
                        ? new List<int>()
                        : JsonSerializer.Deserialize<List<int>>(value) ?? new List<int>();
                }
                catch
                {
                    OwnedVolumes = new List<int>();
                }
            }
        }

        public string GenresJson
        {
            get => JsonSerializer.Serialize(Genres ?? new List<string>());
            set
            {
                try
                {
                    Genres = string.IsNullOrWhiteSpace(value)
                        ? new List<string>()
                        : JsonSerializer.Deserialize<List<string>>(value) ?? new List<string>();
                }
                catch
                {
                    Genres = new List<string>();
                }
            }
        }
    }
}
