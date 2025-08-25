using CsvHelper.Configuration;
using CsvHelper;
using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;

#if ANDROID
using Mde.Project.Mobile.Core.Services;
using Android.Net;
using Android.App;
#endif

namespace Mde.Project.Mobile.ViewModels
{
    public class ImportExportViewModel : INotifyPropertyChanged
    {
        private readonly IImportExportService _importExportService;
        private readonly ICollectionService _collectionService;
        private readonly IFileSavePickerService _fileSavePickerService;

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand ImportCommand { get; }
        public ICommand ImportExtendedCommand { get; }
        public ICommand ExportCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public ImportExportViewModel(IImportExportService importExportService, ICollectionService collectionService, IFileSavePickerService fileSavePickerService)
        {
            _importExportService = importExportService;
            _collectionService = collectionService;
            _fileSavePickerService = fileSavePickerService;

            ImportCommand = new Command(async () => await ImportAsync());
            ImportExtendedCommand = new Command(async () => await ImportExtendedAsync());
            ExportCommand = new Command(async () => await ExportAsync());

#if ANDROID
ExportFileService.OnExportFileSavePicked = async (uri) =>
{
    try
    {
        var collection = (await _collectionService.GetAllAsync()).ToList();

        if (collection.Count == 0)
        {
            StatusMessage = "Collectie is leeg, niks om te exporteren.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Title,amount,category,next vol to buy,completed");
        foreach (var m in collection)
        {
            var complete = m.IsComplete ? "yes" : "no";
            sb.AppendLine($"\"{m.Title.Replace("\"", "\"\"")}\",{m.TotalVolumes},{m.Type},,{complete}");
        }
        string csvData = sb.ToString();

        using (var stream = Android.App.Application.Context.ContentResolver.OpenOutputStream(uri))
        using (var writer = new System.IO.StreamWriter(stream))
        {
            await writer.WriteAsync(csvData);
            await writer.FlushAsync();
        }

        StatusMessage = "Export succesvol!";
    }
    catch (Exception ex)
    {
        StatusMessage = $"Export mislukt: {ex.Message}";
    }
};

ExportFileService.OnExportFileSaveCancelled = () =>
{
    StatusMessage = "Export geannuleerd.";
};
#endif
        }

        private async Task<bool> CheckStorageWritePermissionAsync()
        {
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                var status = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.StorageWrite>();
                }
                return status == PermissionStatus.Granted;
            }
            return true;
        }

        private async Task ImportAsync()
        {
            StatusMessage = string.Empty;

            try
            {
                var fileResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecteer CSV bestand om te importeren",
                    FileTypes = null
                });

                if (fileResult == null)
                {
                    StatusMessage = "Import geannuleerd.";
                    return;
                }

                if (!fileResult.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    StatusMessage = "Fout: Geen geldig CSV-bestand geselecteerd.";
                    return;
                }

                var filePath = fileResult.FullPath;

                var newItems = await ReadMangaFromCsvAsync(filePath);

                var existingCollection = (await _collectionService.GetAllAsync()).ToList();

                int mangasAdded = 0;
                int lightNovelsAdded = 0;
                int duplicates = 0;

                foreach (var item in newItems)
                {
                    if (string.IsNullOrWhiteSpace(item.Title))
                        continue;

                    string normType = (item.Type ?? "").Trim().ToLowerInvariant();

                    if (normType == "manga")
                        item.Type = "Manga";
                    else if (normType == "light novel")
                        item.Type = "Light Novel";
                    else
                        item.Type = "Manga";

                    bool exists = existingCollection.Any(m =>
                        string.Equals(m.Title.Trim(), item.Title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(m.Type, item.Type));

                    if (exists)
                    {
                        duplicates++;
                        continue;
                    }

                    if (item.TotalVolumes > 0)
                        item.OwnedVolumes = Enumerable.Range(1, item.TotalVolumes).ToList();
                    else
                        item.OwnedVolumes = new List<int>();

                    item.Author ??= string.Empty;
                    item.Description = string.Empty;
                    item.PublicationStatus = string.Empty;
                    item.Rating = 0;
                    item.CoverUrl = string.Empty;
                    item.Notes = string.Empty;
                    item.Genres = new List<string>();

                    try
                    {
                        await _collectionService.AddAsync(item);

                        if (item.Type == "Manga")
                            mangasAdded++;
                        else if (item.Type == "Light Novel")
                            lightNovelsAdded++;
                    }
                    catch
                    {
                        duplicates++;
                    }
                }

                StatusMessage = $"Import klaar: {mangasAdded} mangas en {lightNovelsAdded} light novels toegevoegd. {duplicates} duplicaten overgeslagen.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Import mislukt: {ex.Message}";
            }
        }

        private async Task ImportExtendedAsync()
        {
            StatusMessage = string.Empty;

            try
            {
                var fileResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecteer CSV bestand om te importeren",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, new[] { "text/csv" } },
                { DevicePlatform.WinUI, new[] { ".csv" } },
                { DevicePlatform.iOS, new[] { "public.comma-separated-values-text" } }
            })
                });

                if (fileResult == null)
                {
                    StatusMessage = "Import geannuleerd.";
                    return;
                }

                if (!fileResult.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    StatusMessage = "Fout: Geen geldig CSV-bestand geselecteerd.";
                    return;
                }

                var filePath = fileResult.FullPath;

                var newItems = await ReadExtendedMangaFromCsvAsync(filePath);

                var existingCollection = (await _collectionService.GetAllAsync()).ToList();

                int mangasAdded = 0;
                int lightNovelsAdded = 0;
                int duplicates = 0;

                foreach (var item in newItems)
                {
                    if (string.IsNullOrWhiteSpace(item.Title))
                        continue;

                    string normType = (item.Type ?? "").Trim();

                    if (normType.ToLower() == "manga")
                        item.Type = "Manga";
                    else if (normType.ToLower() == "light novel")
                        item.Type = "Light Novel";
                    else
                        item.Type = "Manga";

                    bool exists = existingCollection.Any(m =>
                        string.Equals(m.Title.Trim(), item.Title.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(m.Type, item.Type));

                    if (exists)
                    {
                        duplicates++;
                        continue;
                    }

                    if (!string.IsNullOrWhiteSpace(item.OwnedVolumesJson))
                    {
                        try
                        {
                            item.OwnedVolumes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<int>>(item.OwnedVolumesJson) ?? new List<int>();
                        }
                        catch
                        {
                            item.OwnedVolumes = new List<int>();
                        }
                    }
                    else if (item.TotalVolumes > 0)
                    {
                        item.OwnedVolumes = Enumerable.Range(1, item.TotalVolumes).ToList();
                    }
                    else
                    {
                        item.OwnedVolumes = new List<int>();
                    }

                    if (!string.IsNullOrWhiteSpace(item.GenresJson))
                    {
                        try
                        {
                            item.Genres = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(item.GenresJson) ?? new List<string>();
                        }
                        catch
                        {
                            item.Genres = new List<string>();
                        }
                    }
                    else
                    {
                        item.Genres = new List<string>();
                    }

                    item.Author ??= string.Empty;
                    item.Description ??= string.Empty;
                    item.PublicationStatus ??= string.Empty;
                    item.Rating = item.Rating;
                    item.CoverUrl ??= string.Empty;
                    item.Notes ??= string.Empty;
                    item.IsComplete = item.IsComplete;

                    try
                    {
                        await _collectionService.AddAsync(item);

                        if (item.Type == "Manga")
                            mangasAdded++;
                        else if (item.Type == "Light Novel")
                            lightNovelsAdded++;
                    }
                    catch
                    {
                        duplicates++;
                    }
                }

                StatusMessage = $"Import klaar: {mangasAdded} mangas en {lightNovelsAdded} light novels toegevoegd. {duplicates} duplicaten overgeslagen.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Import mislukt: {ex.Message}";
            }
        }

        private async Task<List<Manga>> ReadExtendedMangaFromCsvAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                using var reader = new System.IO.StreamReader(filePath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    IgnoreBlankLines = true,
                    HeaderValidated = null,
                    MissingFieldFound = null,
                });

                csv.Context.RegisterClassMap<ExtendedMangaCsvMap>();
                return csv.GetRecords<Manga>().ToList();
            });
        }
        
        public sealed class ExtendedMangaCsvMap : ClassMap<Manga>
        {
            public ExtendedMangaCsvMap()
            {
                Map(m => m.Id).Name("Id");
                Map(m => m.Title).Name("Title");
                Map(m => m.Description).Name("Description");
                Map(m => m.Type).Name("Type");
                Map(m => m.Author).Name("Author");
                Map(m => m.TotalVolumes).Name("TotalVolumes");
                Map(m => m.IsComplete).Name("IsComplete");
                Map(m => m.PublicationStatus).Name("PublicationStatus");
                Map(m => m.Rating).Name("Rating");
                Map(m => m.CoverUrl).Name("CoverUrl");
                Map(m => m.Notes).Name("Notes");
                Map(m => m.OwnedVolumesJson).Name("OwnedVolumes");
                Map(m => m.GenresJson).Name("Genres");
            }
        }


        private async Task<List<Manga>> ReadMangaFromCsvAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                using var reader = new System.IO.StreamReader(filePath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    IgnoreBlankLines = true,
                    HeaderValidated = null,
                    MissingFieldFound = null
                });

                csv.Context.RegisterClassMap<MangaCsvMap>();
                return csv.GetRecords<Manga>().ToList();
            });
        }

        private async Task ExportAsync()
        {
            StatusMessage = string.Empty;

            try
            {
                var collection = (await _collectionService.GetAllAsync()).ToList();

                if (collection.Count == 0)
                {
                    StatusMessage = "Collectie is leeg, niks om te exporteren.";
                    return;
                }

                if (DeviceInfo.Platform == DevicePlatform.WinUI)
                {
                    string? savePath = await _fileSavePickerService.PickSaveFilePathAsync(
                        $"manga_collection_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv", "text/csv");

                    if (string.IsNullOrEmpty(savePath))
                    {
                        StatusMessage = "Export geannuleerd.";
                        return;
                    }

                    var exportResult = await _importExportService.ExportToCsvAsync(collection, savePath);

                    StatusMessage = exportResult.Success
                        ? $"Export succesvol: {exportResult.ExportedCount} series geëxporteerd naar '{savePath}'."
                        : "Export mislukt.";
                }
                else if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    string? contentUri = await _fileSavePickerService.PickSaveFilePathAsync(
                        $"manga_collection_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv", "text/csv");

                    if (string.IsNullOrEmpty(contentUri))
                    {
                        StatusMessage = "Export geannuleerd.";
                        return;
                    }

#if ANDROID
var uri = Android.Net.Uri.Parse(contentUri);
using var stream = Android.App.Application.Context.ContentResolver.OpenOutputStream(uri);
if(stream == null)
{
    StatusMessage = "Kon bestand niet openen om te schrijven.";
    return;
}

bool success = await _importExportService.ExportToCsvAsync(collection, stream);
StatusMessage = success ? "Export succesvol naar gekozen locatie." : "Export mislukt.";
return;
#endif
                }
                else
                {
                    string path = System.IO.Path.Combine(FileSystem.Current.AppDataDirectory,
                        $"manga_collection_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

                    var exportResult = await _importExportService.ExportToCsvAsync(collection, path);

                    StatusMessage = exportResult.Success
                        ? $"Export succesvol: {exportResult.ExportedCount} series geëxporteerd naar '{path}'."
                        : "Export mislukt.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Export mislukt: {ex.Message}";
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class MangaCsvMap : ClassMap<Manga>
    {
        public MangaCsvMap()
        {
            Map(m => m.Title).Name("Title");
            Map(m => m.TotalVolumes).Name("amount").Convert(args =>
            {
                var raw = args.Row.GetField("amount");
                return int.TryParse(raw?.Trim(), out var val) ? val : 0;
            });
            Map(m => m.Type).Name("category").Convert(args =>
            {
                var cat = args.Row.GetField("category")?.Trim().ToLowerInvariant() ?? "";
                return cat switch
                {
                    "manga" => "Manga",
                    "light novel" => "Light Novel",
                    _ => "Manga"
                };
            });
            Map(m => m.IsComplete).Name("completed").Convert(args =>
                string.Equals(args.Row.GetField("completed"), "yes", StringComparison.OrdinalIgnoreCase));
        }
    }
}