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

        public async Task<List<Manga>> SearchBookAsync(string searchTitle, string type)
        {
            var query = @"
                query ($search: String) {
                  Page(perPage: 5) {
                    media(search: $search, type: MANGA) {
                      id
                      title { romaji english native }
                      description(asHtml: false)
                      coverImage { large }
                      staff {
                        edges {
                          role
                          node { name { full } }
                        }
                      }
                      volumes
                      genres
                      status
                      format
                    }
                  }
                }";

            var variables = new { search = searchTitle };
            var payload = JsonSerializer.Serialize(new { query, variables });

            try
            {
                var resp = await _http.PostAsync("https://graphql.anilist.co",
                    new StringContent(payload, Encoding.UTF8, "application/json"));

                if (!resp.IsSuccessStatusCode)
                    return new();

                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("data", out var data))
                    return new();

                if (!data.TryGetProperty("Page", out var page) || page.ValueKind == JsonValueKind.Null)
                    return new();

                if (!page.TryGetProperty("media", out var mediaArray) || mediaArray.ValueKind != JsonValueKind.Array)
                    return new();

                var result = new List<Manga>();

                foreach (var media in mediaArray.EnumerateArray())
                {
                    var format = media.TryGetProperty("format", out var formatElem) ? formatElem.GetString() ?? "" : "";

                    if (!(string.Equals(format, "MANGA", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(format, "NOVEL", StringComparison.OrdinalIgnoreCase)))
                        continue;

                    var genElem = media.GetProperty("genres");
                    var genres = genElem.ValueKind == JsonValueKind.Array
                        ? genElem.EnumerateArray().Select(g => g.GetString()).Where(g => g != null).ToList()
                        : new List<string>();

                    string author = "";
                    if (media.TryGetProperty("staff", out var staffNode) && staffNode.TryGetProperty("edges", out var staffEdges))
                    {
                        foreach (var edge in staffEdges.EnumerateArray())
                        {
                            var role = edge.GetProperty("role").GetString() ?? "";
                            if (role.Contains("Original Story"))
                            {
                                author = edge.GetProperty("node").GetProperty("name").GetProperty("full").GetString() ?? "";
                                break;
                            }
                        }
                        if (string.IsNullOrEmpty(author))
                        {
                            var firstEdge = staffEdges.EnumerateArray().FirstOrDefault();
                            if (firstEdge.ValueKind != JsonValueKind.Undefined)
                                author = firstEdge.GetProperty("node").GetProperty("name").GetProperty("full").GetString() ?? "";
                        }
                    }

                    int totalVolumes = 0;
                    if (media.TryGetProperty("volumes", out var volsElem) && volsElem.ValueKind == JsonValueKind.Number)
                        totalVolumes = volsElem.GetInt32();

                    var titleNode = media.GetProperty("title");
                    var titleEnglish = titleNode.TryGetProperty("english", out var eng) && eng.ValueKind != JsonValueKind.Null ? eng.GetString() : null;
                    var titleRomaji = titleNode.TryGetProperty("romaji", out var rom) && rom.ValueKind != JsonValueKind.Null ? rom.GetString() : null;
                    string title = !string.IsNullOrWhiteSpace(titleEnglish) ? titleEnglish : titleRomaji ?? "";

                    result.Add(new Manga
                    {
                        Title = title,
                        Description = media.TryGetProperty("description", out var desc) ? desc.GetString() ?? "" : "",
                        Author = author,
                        CoverUrl = media.TryGetProperty("coverImage", out var cover) ? cover.GetProperty("large").GetString() ?? "" : "",
                        TotalVolumes = totalVolumes,
                        Genres = genres,
                        PublicationStatus = media.TryGetProperty("status", out var stat) ? stat.GetString() ?? "" : "",
                        Type = MapFormatToType(format)
                    });
                }

                return result;
            }
            catch
            {
                return new();
            }
        }

        public async Task<Manga?> GetBookDetailsAsync(int anilistId, string type)
        {
            var query = @"
                query ($id: Int) {
                  Media(id: $id, type: MANGA) {
                    id
                    title { romaji english native }
                    description(asHtml: false)
                    coverImage { large }
                    staff {
                      edges {
                        role
                        node { name { full } }
                      }
                    }
                    volumes
                    genres
                    status
                    format
                  }
                }";
            var variables = new { id = anilistId };
            var requestBody = JsonSerializer.Serialize(new { query, variables });

            try
            {
                var resp = await _http.PostAsync(
                    "https://graphql.anilist.co",
                    new StringContent(requestBody, Encoding.UTF8, "application/json")
                );

                if (!resp.IsSuccessStatusCode) return null;

                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var media = doc.RootElement
                    .GetProperty("data")
                    .GetProperty("Media");

                string staff = "";
                if (media.TryGetProperty("staff", out var staffNode) && staffNode.TryGetProperty("edges", out var staffEdges))
                {
                    foreach (var edge in staffEdges.EnumerateArray())
                    {
                        var role = edge.GetProperty("role").GetString() ?? "";
                        if (role.Contains("Original Story"))
                        {
                            staff = edge.GetProperty("node").GetProperty("name").GetProperty("full").GetString() ?? "";
                            break;
                        }
                    }
                    if (string.IsNullOrEmpty(staff))
                    {
                        var firstEdge = staffEdges.EnumerateArray().FirstOrDefault();
                        if (firstEdge.ValueKind != JsonValueKind.Undefined)
                            staff = firstEdge.GetProperty("node").GetProperty("name").GetProperty("full").GetString() ?? "";
                    }
                }

                var genres = media.TryGetProperty("genres", out var genElem) ?
                    genElem.EnumerateArray().Select(x => x.GetString()).Where(x => x != null).ToList()
                    : new List<string>();

                int totalVolumes = 0;
                if (media.TryGetProperty("volumes", out var volsElem) && volsElem.ValueKind == JsonValueKind.Number)
                    totalVolumes = volsElem.GetInt32();

                var titleNode = media.GetProperty("title");
                var titleEnglish = titleNode.TryGetProperty("english", out var eng) && eng.ValueKind != JsonValueKind.Null ? eng.GetString() : null;
                var titleRomaji = titleNode.TryGetProperty("romaji", out var rom) && rom.ValueKind != JsonValueKind.Null ? rom.GetString() : null;
                string title = !string.IsNullOrWhiteSpace(titleEnglish) ? titleEnglish : titleRomaji ?? "";

                var format = media.TryGetProperty("format", out var formatElem) ? formatElem.GetString() ?? "" : "";

                return new Manga
                {
                    Title = title,
                    Description = media.TryGetProperty("description", out var desc) ? desc.GetString() ?? "" : "",
                    Author = staff,
                    CoverUrl = media.TryGetProperty("coverImage", out var cover) ? cover.GetProperty("large").GetString() ?? "" : "",
                    TotalVolumes = totalVolumes,
                    Genres = genres,
                    PublicationStatus = media.TryGetProperty("status", out var stat) ? stat.GetString() ?? "" : "",
                    Type = MapFormatToType(format)
                };
            }
            catch
            {
                return null;
            }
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

            try
            {
                var resp = await _http.PostAsync("https://graphql.anilist.co",
                    new StringContent(payload, Encoding.UTF8, "application/json"));
                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("data", out var data) || !data.TryGetProperty("Character", out var charNode))
                    return new();

                var img = charNode.GetProperty("image").GetProperty("large").GetString();
                return !string.IsNullOrEmpty(img) ? new List<string> { img } : new List<string>();
            }
            catch
            {
                return new();
            }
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

            try
            {
                var resp = await _http.PostAsync("https://graphql.anilist.co",
                    new StringContent(payload, Encoding.UTF8, "application/json"));
                var json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("data", out var data) || !data.TryGetProperty("Page", out var page))
                    return new();

                var chars = page.GetProperty("characters").EnumerateArray();
                return chars.Select(c => c.GetProperty("image").GetProperty("large").GetString()).Where(img => !string.IsNullOrEmpty(img)).ToList();
            }
            catch
            {
                return new();
            }
        }

        private string MapFormatToType(string format)
        {
            if (string.Equals(format, "NOVEL", StringComparison.OrdinalIgnoreCase))
                return "Light Novel";
            if (string.Equals(format, "MANGA", StringComparison.OrdinalIgnoreCase))
                return "Manga";
            return "Manga";
        }
    }
}
