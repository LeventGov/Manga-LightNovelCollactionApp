using Microsoft.Maui.Controls.PlatformConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Services
{
    public static class ExportFileService
    {
#if ANDROID
        public static Action<Android.Net.Uri>? OnExportFileSavePicked { get; set; }
        public static Action? OnExportFileSaveCancelled { get; set; }

        public static Action<Android.Net.Uri>? OnAndroidFileSaveResult { get; set; }

        public static void OnFileSavePicked(Android.Net.Uri uri)
        {
            OnExportFileSavePicked?.Invoke(uri);
            OnAndroidFileSaveResult?.Invoke(uri);
        }

        public static void OnFileSaveCancelled()
        {
            OnExportFileSaveCancelled?.Invoke();
            OnAndroidFileSaveResult?.Invoke(null);
        }
#endif
    }
}
