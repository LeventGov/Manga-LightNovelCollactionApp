using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IFileSavePickerService
    {
        Task<string?> PickSaveFilePathAsync(string suggestedFileName, string mimeType);
    }
}
