using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using SQLite;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Services
{
    public class CollectionService : ICollectionService
    {
        private readonly SQLiteAsyncConnection _db;

        public CollectionService()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "collection.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Manga>().Wait();
        }

        public async Task<List<Manga>> GetAllAsync()
        {
            var list = await _db.Table<Manga>().ToListAsync();
            foreach (var m in list)
                m.GenresJson = m.GenresJson;
            return list;
        }

        public async Task<Manga?> GetByIdAsync(int id)
        {
            var m = await _db.FindAsync<Manga>(id);
            if (m != null)
                m.GenresJson = m.GenresJson;
            return m;
        }

        public async Task AddAsync(Manga manga)
        {
            manga.GenresJson = Newtonsoft.Json.JsonConvert.SerializeObject(manga.Genres ?? new List<string>());
            await _db.InsertAsync(manga);
        }

        public async Task UpdateAsync(Manga manga)
        {
            manga.GenresJson = Newtonsoft.Json.JsonConvert.SerializeObject(manga.Genres ?? new List<string>());
            await _db.UpdateAsync(manga);
        }

        public async Task DeleteAsync(int id)
        {
            var manga = await GetByIdAsync(id);
            if (manga != null)
                await _db.DeleteAsync(manga);
        }

        public async Task<List<Manga>> FindByTitleAsync(string title) =>
            await _db.Table<Manga>().Where(m => m.Title.Contains(title)).ToListAsync();

        public async Task<List<Manga>> FindByAuthorAsync(string author) =>
            await _db.Table<Manga>().Where(m => m.Author.Contains(author)).ToListAsync();

        public async Task<List<Manga>> FindByTypeAsync(string type) =>
            await _db.Table<Manga>().Where(m => m.Type == type).ToListAsync();

        public async Task<int> CountAsync(string type = null)
        {
            if (string.IsNullOrEmpty(type))
                return await _db.Table<Manga>().CountAsync();
            return await _db.Table<Manga>().Where(m => m.Type == type).CountAsync();
        }

        public async Task ClearAsync() =>
            await _db.DeleteAllAsync<Manga>();
    }
}
