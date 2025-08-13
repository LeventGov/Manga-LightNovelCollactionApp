using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using Microsoft.Maui.Storage;
using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Services;

namespace Mde.Project.Mobile.Core.Services
{
    public class ProfileImageService : IProfileImageService
    {
        private readonly AniListService _aniListService = new AniListService();
        private readonly HttpClient _http = new HttpClient();

        public async Task<string> PickImageFromDeviceAsync()
        {
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Kies een profielfoto"
            });

            if (result == null)
                return string.Empty;

            var fileName = Path.GetFileName(result.FullPath);
            var destinationPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

            using var stream = await result.OpenReadAsync();
            using var fileStream = File.Create(destinationPath);
            await stream.CopyToAsync(fileStream);

            return destinationPath;
        }

        public async Task<List<string>> GetCharacterImageSuggestionsAsync()
        {
            return await _aniListService.GetPopularCharacterImagesAsync();
        }

        public async Task<string> DownloadImageAsync(string url)
        {
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return string.Empty;

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var fileName = "profile_" + Guid.NewGuid().ToString("N") + Path.GetExtension(url);
            var path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            await File.WriteAllBytesAsync(path, bytes);

            return path; 
        }
    }
}
