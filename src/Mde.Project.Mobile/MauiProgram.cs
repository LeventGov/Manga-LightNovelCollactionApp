using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Services;
using Microsoft.Extensions.Logging;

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

            builder.Services.AddSingleton<ICollectionService, CollectionService>();
            builder.Services.AddSingleton<IAniListService, AniListService>();
            builder.Services.AddSingleton<IProfileImageService, ProfileImageService>();
            builder.Services.AddSingleton<IImportExportService, ImportExportService>();
            builder.Services.AddSingleton<IStatsService, StatsService>();
            builder.Services.AddSingleton<IFirebaseAuthService, FirebaseAuthService>();

            return builder.Build();
        }
    }
}
