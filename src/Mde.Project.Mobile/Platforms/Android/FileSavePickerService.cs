using AndroidX.Activity.Result.Contract;
using AndroidX.Activity.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Services;
using Uri = Android.Net.Uri;
using AndroidX.Activity;

namespace Mde.Project.Mobile.Platforms.Android
{
    public class FileSavePickerService : IFileSavePickerService
    {
        TaskCompletionSource<string?> _completionSource;

        public Task<string?> PickSaveFilePathAsync(string suggestedFileName, string mimeType)
        {
            _completionSource = new TaskCompletionSource<string?>();

            ExportFileService.OnAndroidFileSaveResult = (uri) => {
                _completionSource.TrySetResult(uri?.ToString());
            };

            MainActivity.FileSaveLauncher.Launch(suggestedFileName);
            return _completionSource.Task;
        }
    }
}
