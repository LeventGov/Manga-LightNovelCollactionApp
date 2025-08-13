using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface ICollectionService : IRepository
    {
        Task<List<Manga>> FindByTitleAsync(string title);
        Task<List<Manga>> FindByAuthorAsync(string author);
        Task<List<Manga>> FindByTypeAsync(string type);
        Task<int> CountAsync(string type = null);
        Task ClearAsync();
    }
}
