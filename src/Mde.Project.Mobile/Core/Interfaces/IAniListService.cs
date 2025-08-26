using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IAniListService
    {
        Task<List<Manga>> SearchBookAsync(string searchTitle, string type);
        Task<Manga?> GetBookDetailsAsync(int anilistId, string type);
        Task<List<string>> SearchCharactersAsync(string characterName);
        Task<List<string>> GetPopularCharacterImagesAsync();
    }
}
