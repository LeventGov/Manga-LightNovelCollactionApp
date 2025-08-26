using Mde.Project.Mobile.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage.Pickers;
using Windows.Storage;
using WinRT.Interop;
using Microsoft.UI.Xaml;
using MauiApplication = Microsoft.Maui.Controls.Application;

namespace Mde.Project.Mobile.Platforms.Windows
{
    public class FileSavePickerService : IFileSavePickerService
    {
        public async Task<string?> PickSaveFilePathAsync(string suggestedFileName, string mimeType)
        {
            var mauiWindow = MauiApplication.Current.Windows.FirstOrDefault();
            var window = mauiWindow?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
            if (window == null)
                throw new InvalidOperationException("Kan MAUI Window niet achterhalen voor picker");

            var hwnd = WindowNative.GetWindowHandle(window);

            var picker = new FileSavePicker();
            picker.SuggestedStartLocation = PickerLocationId.Downloads;
            picker.FileTypeChoices.Add("CSV bestand", new[] { ".csv" });
            picker.SuggestedFileName = suggestedFileName;

            InitializeWithWindow.Initialize(picker, hwnd);

            StorageFile file = await picker.PickSaveFileAsync();

            return file?.Path;
        }
    }
}
