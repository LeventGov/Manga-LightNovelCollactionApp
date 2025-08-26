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

        public string TotalItemsDisplay => $"• {Stats?.TotalSeries ?? 0} items totaal";
        public string MangaCountDisplay => $"• {Stats?.MangaCount ?? 0} manga";
        public string LightNovelCountDisplay => $"• {Stats?.LightNovelCount ?? 0} light novels";
        public string TotalVolumesDisplay => $"• {Stats?.OwnedVolumes ?? 0} volumes in bezit";
        public string CompletedSeriesDisplay => $"• {Stats?.CompletedSeries ?? 0} complete series";

        private SeriesStats _stats;
        public SeriesStats Stats
        {
            get => _stats;
            set { _stats = value; OnPropertyChanged(); UpdateStatsDisplays(); }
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

#if ANDROID
            ExportFileService.OnExportFileSavePicked = async (Android.Net.Uri uri) =>
            {
                if (uri == null)
                {
                    StatusMessage = "Export geannuleerd.";
                    return;
                }
                var collection = await _collectionService.GetAllAsync();
                var stream = Android.App.Application.Context.ContentResolver.OpenOutputStream(uri);
                if (stream != null)
                {
                    bool success = await _importExportService.ExportToCsvAsync(collection, stream, CsvFormat.Extended);
                    await stream.FlushAsync();
                    stream.Close();
                    StatusMessage = success ? "Export succesvol" : "Export mislukt";
                }
            };

            ExportFileService.OnExportFileSaveCancelled = () =>
            {
                StatusMessage = "Export geannuleerd";
            };
#endif

            ImportCommand = new Command(async () => await ImportAsync());
            ImportExtendedCommand = new Command(async () => await ImportExtendedAsync());
            ExportCommand = new Command(async () => await ExportAsync());
            _ = LoadStatsAsync();
        }

        private void UpdateStatsDisplays()
        {
            OnPropertyChanged(nameof(TotalItemsDisplay));
            OnPropertyChanged(nameof(MangaCountDisplay));
            OnPropertyChanged(nameof(LightNovelCountDisplay));
            OnPropertyChanged(nameof(TotalVolumesDisplay));
            OnPropertyChanged(nameof(CompletedSeriesDisplay));
        }

        private async Task LoadStatsAsync()
        {
            try
            {
                var collection = (await _collectionService.GetAllAsync()).ToList();
                Stats = new SeriesStats
                {
                    TotalSeries = collection.Count,
                    MangaCount = collection.Count(m => m.Type == "Manga"),
                    LightNovelCount = collection.Count(m => m.Type == "Light Novel"),
                    CompletedSeries = collection.Count(m => m.IsComplete),
                    OwnedVolumes = collection.Sum(m => m.OwnedVolumes?.Count ?? 0)
                };
            }
            catch
            {
                Stats = new SeriesStats();
            }
        }

        private async Task ImportAsync()
        {
            StatusMessage = string.Empty;
            try
            {
                var fileResult = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Selecteer CSV bestand om te importeren"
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

                var importResult = await _importExportService.ImportFromCsvAsync(fileResult.FullPath, CsvFormat.Basic);

                StatusMessage = importResult.Message;
                await LoadStatsAsync();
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
                    PickerTitle = "Selecteer CSV-bestand om te importeren",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.Android, new[] { "text/csv", "application/csv", "*/*" } },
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

                var importResult = await _importExportService.ImportFromCsvAsync(fileResult.FullPath, CsvFormat.Extended);
                StatusMessage = importResult.Message;
                await LoadStatsAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Import mislukt: {ex.Message}";
            }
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

                string fileName = $"manga_collection_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
#if ANDROID
                Mde.Project.Mobile.MainActivity.FileSaveLauncher.Launch(fileName);
                StatusMessage = "Export gestart.";
                return;
#else
                string? savePath = null;
                if (DeviceInfo.Platform == DevicePlatform.WinUI)
                {
                    savePath = await _fileSavePickerService.PickSaveFilePathAsync(fileName, "text/csv");
                }
                else
                {
                    savePath = System.IO.Path.Combine(FileSystem.Current.AppDataDirectory, fileName);
                }

                if (string.IsNullOrEmpty(savePath))
                {
                    StatusMessage = "Export geannuleerd.";
                    return;
                }

                var exportResult = await _importExportService.ExportToCsvAsync(collection, savePath, CsvFormat.Extended);
                StatusMessage = exportResult.Success
                    ? $"Export succesvol: {exportResult.ExportedCount} series geëxporteerd naar '{savePath}'."
                    : "Export mislukt.";
#endif
                await LoadStatsAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Export mislukt: {ex.Message}";
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}