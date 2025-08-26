using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using CsvHelper.Configuration;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public enum CsvFormat
    {
        Basic,
        Extended
    }

    public interface IImportExportService
    {
        Task<ImportExportResult> ImportFromCsvAsync(string filePath, CsvFormat format);
        Task<ImportExportResult> ExportToCsvAsync(List<Manga> collection, string filePath, CsvFormat format);
        Task<bool> ExportToCsvAsync(List<Manga> collection, Stream outputStream, CsvFormat format);
        Task<string> ExportCsvToStringAsync(List<Manga> collection, CsvConfiguration config);
    }
}
