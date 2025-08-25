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
        public async Task<ImportExportResult> ImportFromCsvAsync(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
            var records = csv.GetRecords<Manga>().ToList();
            return new ImportExportResult
            {
                Success = true,
                ImportedCount = records.Count,
                Message = $"Succesvol {records.Count} manga's geïmporteerd."
            };
        }

        public async Task<ImportExportResult> ExportToCsvAsync(List<Manga> collection, string filePath)
        {
            using var writer = new StreamWriter(filePath);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));
            await csv.WriteRecordsAsync(collection);
            return new ImportExportResult
            {
                Success = true,
                ExportedCount = collection.Count,
                Message = $"Succesvol {collection.Count} manga's geëxporteerd."
            };
        }

        public async Task<bool> ExportToCsvAsync(List<Manga> collection, Stream outputStream)
        {
            try
            {
                using var writer = new StreamWriter(outputStream);
                using var csv = new CsvHelper.CsvWriter(writer, CultureInfo.InvariantCulture);

                csv.WriteRecords(collection);
                await writer.FlushAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
