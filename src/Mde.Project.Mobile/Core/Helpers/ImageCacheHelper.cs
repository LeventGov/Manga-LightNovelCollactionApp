using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Helpers
{
    public static class ImageCacheHelper
    {
        public static async Task<string> DownloadAndCacheImageAsync(string url)
        {
            var fileName = "img_" + Guid.NewGuid().ToString("N") + Path.GetExtension(url);
            var path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            if (File.Exists(path))
                return path;

            using var http = new HttpClient();
            var bytes = await http.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(path, bytes);

            return path;
        }
    }
}
