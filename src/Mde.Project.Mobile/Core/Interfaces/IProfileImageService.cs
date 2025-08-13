using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IProfileImageService
    {
        Task<string> PickImageFromDeviceAsync();
        Task<List<string>> GetCharacterImageSuggestionsAsync();
        Task<string> DownloadImageAsync(string url);
    }
}
