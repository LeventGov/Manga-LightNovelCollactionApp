using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Models;
using Mde.Project.Mobile.Core.Interfaces;
using System.Text.Json;

namespace Mde.Project.Mobile.Core.Services
{
    public class AniListService : IAniListService
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<List<Manga>> SearchMangaAsync(string searchTitle)
        {
            var query = @"
                query ($search: String) {
                  Media(search: $search, type: MANGA) {
                    id
                    title { romaji }
                    description
                    coverImage { large }
                    staff { nodes { name { full } } }
                    volumes
                    genres
                  }
                }";
            var payload = JsonSerializer.Serialize(new { query, variables = new { search = searchTitle } });
            var resp = await _http.PostAsync("https://graphql.anilist.co",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("data", out var data) || !data.TryGetProperty("Media", out var media))
                return new();

            var genElem = media.GetProperty("genres");
            var genres = genElem.ValueKind == JsonValueKind.Array
                ? genElem.EnumerateArray().Select(g => g.GetString()).Where(g => g != null).ToList()
                : new List<string>();

            string author = "";
            if (media.TryGetProperty("staff", out var staffNode))
            {
                var staffArr = staffNode.GetProperty("nodes").EnumerateArray();
                if (staffArr.Any())
                    author = staffArr.First().GetProperty("name").GetProperty("full").GetString();
            }

            return new List<Manga>
            {
                new Manga
                {
                    Title = media.GetProperty("title").GetProperty("romaji").GetString(),
                    Description = media.TryGetProperty("description", out var desc) ? desc.GetString() : "",
                    Author = author,
                    CoverUrl = media.TryGetProperty("coverImage", out var cover) ? cover.GetProperty("large").GetString() : "",
                    TotalVolumes = media.TryGetProperty("volumes", out var vols) ? vols.GetInt32() : 0,
                    Genres = genres
                }
            };
        }

        public async Task<Manga?> GetMangaDetailsAsync(int anilistId) 
        {
            var query = @"
                query ($id: Int) {
                  Media(id: $id, type: MANGA) {
                    id
                    title { romaji english native }
                    description
                    coverImage { large }
                    staff { nodes { name { full } } }
                    volumes
                    genres
                  }
                }";
            var variables = new { id = anilistId };
            var requestBody = JsonSerializer.Serialize(new { query, variables });

            var resp = await _http.PostAsync(
                "https://graphql.anilist.co",
                new StringContent(requestBody, Encoding.UTF8, "application/json")
            );

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var media = doc.RootElement
                .GetProperty("data")
                .GetProperty("Media");

            var staff = "";
            if (media.TryGetProperty("staff", out var staffNode))
            {
                var nodes = staffNode.GetProperty("nodes");
                if (nodes.GetArrayLength() > 0)
                    staff = nodes[0].GetProperty("name").GetProperty("full").GetString();
            }

            var genres = media.TryGetProperty("genres", out var genElem) ?
                genElem.EnumerateArray().Select(x => x.GetString()).Where(x => x != null).ToList()
                : new List<string>();

            return new Manga
            {
                Title = media.GetProperty("title").GetProperty("romaji").GetString(),
                Description = media.TryGetProperty("description", out var desc) ? desc.GetString() ?? "" : "",
                Author = staff,
                CoverUrl = media.TryGetProperty("coverImage", out var cover) ? cover.GetProperty("large").GetString() ?? "" : "",
                TotalVolumes = media.TryGetProperty("volumes", out var vols) ? vols.GetInt32() : 0,
                Genres = genres
            };
        }

        public async Task<List<string>> SearchCharactersAsync(string characterName)
        {
            var query = @"
                query ($search: String) {
                  Character(search: $search) {
                    image { large }
                  }
                }";
            var payload = JsonSerializer.Serialize(new { query, variables = new { search = characterName } });
            var resp = await _http.PostAsync("https://graphql.anilist.co",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("data", out var data) || !data.TryGetProperty("Character", out var charNode))
                return new();

            var img = charNode.GetProperty("image").GetProperty("large").GetString();
            return !string.IsNullOrEmpty(img) ? new List<string> { img } : new List<string>();
        }

        public async Task<List<string>> GetPopularCharacterImagesAsync()
        {
            var query = @"
                query {
                  Page(perPage: 3) {
                    characters(sort: FAVOURITES_DESC) {
                      image { large }
                    }
                  }
                }";
            var payload = JsonSerializer.Serialize(new { query });
            var resp = await _http.PostAsync("https://graphql.anilist.co",
                new StringContent(payload, Encoding.UTF8, "application/json"));
            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("data", out var data) || !data.TryGetProperty("Page", out var page))
                return new();

            var chars = page.GetProperty("characters").EnumerateArray();
            return chars.Select(c => c.GetProperty("image").GetProperty("large").GetString()).Where(img => !string.IsNullOrEmpty(img)).ToList();
        }
    }
}
