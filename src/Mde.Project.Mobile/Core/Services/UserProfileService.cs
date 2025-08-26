using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Services
{
    public class UserProfileService : IUserProfileService
    {
        private const string ProfileFilePrefix = "user_";
        private const string ProfileFileExt = ".json";

        public async Task<UserProfile?> GetProfileAsync(string uid)
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, $"{ProfileFilePrefix}{uid}{ProfileFileExt}");
            if (!File.Exists(path)) return null;
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<UserProfile>(json);
        }

        public async Task SaveProfileAsync(UserProfile profile)
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, $"{ProfileFilePrefix}{profile.Id}{ProfileFileExt}");
            var json = JsonSerializer.Serialize(profile);
            await File.WriteAllTextAsync(path, json);
        }

        public Task DeleteProfileAsync(string uid)
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, $"{ProfileFilePrefix}{uid}{ProfileFileExt}");
            if (File.Exists(path)) File.Delete(path);
            return Task.CompletedTask;
        }
    }
}
