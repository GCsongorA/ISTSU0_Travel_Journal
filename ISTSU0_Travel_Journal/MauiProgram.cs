using ISTSU0_Travel_Journal.Services;
using ISTSU0_Travel_Journal.ViewModels;
using ISTSU0_Travel_Journal.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;

namespace ISTSU0_Travel_Journal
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
            builder.Services.AddSingleton<IJournalApi, JournalApiServices>();
            builder.Services.AddSingleton<EntriesViewModel>();
            builder.Services.AddSingleton<EntriesPage>();
            builder.Services.AddTransient<EntryDetailViewModel>();
            builder.Services.AddTransient<EntryDetailPage>();
            //builder.UseMauiApp<App>().UseMauiMaps();
            builder.Services.AddTransient<MapViewModel>();
            builder.Services.AddTransient<MapPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}
