using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Models
{
    public class ImportExportResult
    {

        public bool Success { get; set; }
        public string Message { get; set; }
        public int ImportedCount { get; set; }
        public int ExportedCount { get; set; }
    }
}
