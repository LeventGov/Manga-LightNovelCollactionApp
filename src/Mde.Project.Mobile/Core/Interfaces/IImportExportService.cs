using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IImportExportService
    {
        Task<ImportExportResult> ImportFromCsvAsync(string filePath);
        Task<ImportExportResult> ExportToCsvAsync(List<Manga> collection, string filePath);
        Task<bool> ExportToCsvAsync(List<Manga> collection, Stream outputStream);
    }
}
