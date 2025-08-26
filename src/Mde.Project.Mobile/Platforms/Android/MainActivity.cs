using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Content;
using AndroidX.Activity.Result;
using AndroidX.Activity.Result.Contract;
using Microsoft.Maui;
using System;
using Mde.Project.Mobile.Core.Services;

namespace Mde.Project.Mobile
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                              ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        public static ActivityResultLauncher FileSaveLauncher { get; private set; }
        public static MainActivity Instance { get; private set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Instance = this;

            FileSaveLauncher = RegisterForActivityResult(
                new ActivityResultContracts.CreateDocument("text/csv"),
                new FileSaveCallback());
        }
    }

    public class FileSaveCallback : Java.Lang.Object, IActivityResultCallback
    {
        public void OnActivityResult(Java.Lang.Object result)
        {
            var uri = result as Android.Net.Uri;
            if (uri != null)
            {
                ExportFileService.OnFileSavePicked(uri);
            }
            else
            {
                ExportFileService.OnFileSaveCancelled();
            }
        }
    }
}
