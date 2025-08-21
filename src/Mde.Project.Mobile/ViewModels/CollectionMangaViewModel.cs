using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.ViewModels
{
    public class CollectionMangaViewModel
    {
        public Manga Manga { get; }
        public string VolumesDisplay => $"{(Manga.OwnedVolumes?.Count ?? 0)} volumes";
        public string Title => Manga.Title;
        public string Author => Manga.Author;
        public string CoverUrl => Manga.CoverUrl;
        public string Type => Manga.Type;
        public bool IsComplete => Manga.IsComplete;

        public string StatusDisplay => PublicationStatusToNL(Manga.PublicationStatus);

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

        public CollectionMangaViewModel(Manga m) { Manga = m; }
    }
}
