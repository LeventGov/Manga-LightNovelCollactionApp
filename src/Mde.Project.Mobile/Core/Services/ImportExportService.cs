using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Mde.Project.Mobile.Core.Models;
using Mde.Project.Mobile.Core.Interfaces;
using System.Globalization;

namespace Mde.Project.Mobile.Core.Services
{
    public class ImportExportService : IImportExportService
    {
        private readonly ICollectionService _collectionService;

        public ImportExportService(ICollectionService collectionService)
        {
            _collectionService = collectionService;
        }

        public async Task<ImportExportResult> ImportFromCsvAsync(string filePath, CsvFormat format)
        {
            var errors = new List<string>();
            List<Manga> records;

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                IgnoreBlankLines = true,
                HeaderValidated = null,
                MissingFieldFound = null
            });

            switch (format)
            {
                case CsvFormat.Extended:
                    csv.Context.RegisterClassMap<ExtendedMangaMap>();
                    break;
                case CsvFormat.Basic:
                    csv.Context.RegisterClassMap<BasicMangaMap>();
                    break;
            }

            try
            {
                records = csv.GetRecords<Manga>().ToList();
            }
            catch (Exception ex)
            {
                return new ImportExportResult
                {
                    Success = false,
                    Message = $"Import mislukt: {ex.Message}"
                };
            }

            if (format == CsvFormat.Basic)
            {
                foreach (var item in records)
                {
                    item.Type = string.IsNullOrWhiteSpace(item.Type) ? "Manga" :
                                (item.Type.Trim().ToLower() == "light novel" ? "Light Novel" : "Manga");

                    if (item.TotalVolumes > 0)
                    {
                        item.OwnedVolumes = Enumerable.Range(1, item.TotalVolumes).ToList();
                    }
                    else
                    {
                        item.OwnedVolumes = new List<int>();
                    }
                    _ = item.OwnedVolumesJson;

                    item.Genres = new List<string>();
                }
            }

            else if (format == CsvFormat.Extended)
            {
                foreach (var item in records)
                {
                    var _ = item.OwnedVolumes; 
                    var __ = item.Genres;
                }
            }

            var currentCollection = (await _collectionService.GetAllAsync()).ToList();

            int added = 0;
            int duplicates = 0;

            foreach (var manga in records)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(manga.Title))
                        continue;

                    bool exists = currentCollection.Any(existing =>
                        !string.IsNullOrWhiteSpace(existing.Title) &&
                        string.Equals(existing.Title.Trim(), manga.Title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(existing.Type ?? "", manga.Type ?? "", StringComparison.OrdinalIgnoreCase));

                    if (exists)
                    {
                        duplicates++;
                        continue;
                    }

                    await _collectionService.AddAsync(manga);
                    added++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Fout bij {manga.Title}: {ex.Message}");
                }
            }

            var message = $"Import voltooid: {added} toegevoegd, {duplicates} duplicaten overgeslagen.";
            if (errors.Any())
            {
                message += "\n" + string.Join(Environment.NewLine, errors);
            }

            return new ImportExportResult
            {
                Success = errors.Count == 0,
                Message = message,
                ImportedCount = added
            };
        }

        public async Task<ImportExportResult> ExportToCsvAsync(List<Manga> collection, string filePath, CsvFormat format)
        {
            try
            {
                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                using var sw = new StreamWriter(fs, Encoding.UTF8, 4096, leaveOpen: true);
                using var csv = new CsvWriter(sw, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    ShouldQuote = args => true
                });

                switch (format)
                {
                    case CsvFormat.Extended:
                        csv.Context.RegisterClassMap<ExtendedMangaMap>();
                        break;
                    case CsvFormat.Basic:
                        csv.Context.RegisterClassMap<BasicMangaMap>();
                        break;
                }

                await csv.WriteRecordsAsync(collection);
                await sw.FlushAsync();
                fs.Position = 0;

                return new ImportExportResult
                {
                    Success = true,
                    Message = $"Export succesvol naar '{filePath}'.",
                    ExportedCount = collection.Count
                };
            }
            catch (Exception ex)
            {
                return new ImportExportResult
                {
                    Success = false,
                    Message = $"Export mislukt: {ex.Message}"
                };
            }
        }

        public async Task<bool> ExportToCsvAsync(List<Manga> collection, Stream outputStream, CsvFormat format)
        {
            try
            {
                using var sw = new StreamWriter(outputStream, Encoding.UTF8, 4096, leaveOpen: true);
                using var csv = new CsvWriter(sw, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    ShouldQuote = args => true
                });

                switch (format)
                {
                    case CsvFormat.Extended:
                        csv.Context.RegisterClassMap<ExtendedMangaMap>();
                        break;
                    case CsvFormat.Basic:
                        csv.Context.RegisterClassMap<BasicMangaMap>();
                        break;
                }

                await csv.WriteRecordsAsync(collection);
                await sw.FlushAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> ExportCsvToStringAsync(List<Manga> collection, CsvConfiguration config)
        {
            using var ms = new MemoryStream();
            using var sw = new StreamWriter(ms, Encoding.UTF8, 1024, leaveOpen: true);
            using var csv = new CsvWriter(sw, config);

            csv.Context.RegisterClassMap<ExtendedMangaMap>();

            await csv.WriteRecordsAsync(collection);
            await sw.FlushAsync();

            ms.Position = 0;

            using var sr = new StreamReader(ms);
            return await sr.ReadToEndAsync();
        }


        private class BasicMangaMap : ClassMap<Manga>
        {
            public BasicMangaMap()
            {
                Map(m => m.Title).Name("Title");
                Map(m => m.TotalVolumes).Name("amount");
                Map(m => m.Type).Name("category");
                Map(m => m.IsComplete).Name("Completed")
                    .TypeConverterOption.BooleanValues(true, true, "true", "True", "yes", "Yes", "1")
                    .TypeConverterOption.BooleanValues(false, true, "false", "False", "no", "No", "0", "");
            }
        }

        private class ExtendedMangaMap : ClassMap<Manga>
        {
            public ExtendedMangaMap()
            {
                Map(m => m.Title).Name("Title");
                Map(m => m.Description).Name("Description");
                Map(m => m.Type).Name("Type");
                Map(m => m.Author).Name("Author");
                Map(m => m.TotalVolumes).Name("TotalVolumes");
                Map(m => m.IsComplete).Name("IsComplete")
                    .TypeConverterOption.BooleanValues(true, true, "true", "True", "yes", "Yes", "1")
                    .TypeConverterOption.BooleanValues(false, true, "false", "False", "no", "No", "0", "");
                Map(m => m.PublicationStatus).Name("PublicationStatus");
                Map(m => m.Rating).Name("Rating");
                Map(m => m.CoverUrl).Name("CoverUrl");
                Map(m => m.Notes).Name("Notes");
                Map(m => m.OwnedVolumesJson).Name("OwnedVolumes");
                Map(m => m.GenresJson).Name("Genres");
            }
        }
    }
}
