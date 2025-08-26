using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Services;
using Mde.Project.Mobile.Pages;
using Mde.Project.Mobile.ViewModels;
using Microsoft.Extensions.Logging;

#if WINDOWS
using Mde.Project.Mobile.Platforms.Windows;
#endif

#if ANDROID
using Mde.Project.Mobile.Platforms.Android;
#endif

namespace Mde.Project.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

#if WINDOWS
            builder.Services.AddTransient<IFileSavePickerService, FileSavePickerService>();
#endif

#if ANDROID
            builder.Services.AddTransient<IFileSavePickerService, FileSavePickerService>();
#endif

            builder.Services.AddSingleton<ICollectionService, CollectionService>();
            builder.Services.AddSingleton<IAniListService, AniListService>();
            builder.Services.AddSingleton<IProfileImageService, ProfileImageService>();
            builder.Services.AddSingleton<IImportExportService, ImportExportService>();
            builder.Services.AddSingleton<IStatsService, StatsService>();
            builder.Services.AddSingleton<IFirebaseAuthService, FirebaseAuthService>();
            builder.Services.AddSingleton<IUserProfileService, UserProfileService>();

            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<App>();

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<LoginViewModel>(provider =>
                new LoginViewModel(
                    provider.GetRequiredService<IFirebaseAuthService>(),
                    provider.GetRequiredService<AppShell>()));
            builder.Services.AddTransient<RegisterViewModel>(provider =>
                new RegisterViewModel(
                    provider.GetRequiredService<IFirebaseAuthService>(),
                    provider.GetRequiredService<AppShell>()));
            builder.Services.AddTransient<AddItemViewModel>();
            builder.Services.AddTransient<CollectionViewModel>();
            builder.Services.AddTransient<StatsViewModel>();
            builder.Services.AddTransient<BookDetailViewModel>();
            builder.Services.AddTransient<BookEditViewModel>();
            builder.Services.AddTransient<ImportExportViewModel>();
            builder.Services.AddTransient<ProfilePageViewModel>();

            builder.Services.AddTransient<Mde.Project.Mobile.Pages.MainPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<AddItemPage>();
            builder.Services.AddTransient<CollectionPage>();
            builder.Services.AddTransient<StatsPage>();
            builder.Services.AddTransient<BookDetailPage>();
            builder.Services.AddTransient<BookEditPage>();
            builder.Services.AddTransient<ImportExportPage>();
            builder.Services.AddTransient<ProfilePage>();

            return builder.Build();
        }
    }
}
