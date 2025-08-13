using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IRepository
    {
        Task<List<Manga>> GetAllAsync();
        Task<Manga?> GetByIdAsync(int id);
        Task AddAsync(Manga manga);
        Task UpdateAsync(Manga manga);
        Task DeleteAsync(int id);
    }
}
