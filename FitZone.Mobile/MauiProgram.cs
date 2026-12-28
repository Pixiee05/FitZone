using FitZone.Mobile.Services;
using FitZone.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace FitZone.Mobile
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

            // One shared HttpClient that points at the FitZone.Web API
            builder.Services.AddSingleton(_ => new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            });

            // All API calls go through this service
            builder.Services.AddSingleton<ApiService>();

            // Menu pages
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<MembersPage>();
            builder.Services.AddTransient<CheckInPage>();
            builder.Services.AddTransient<ClassesPage>();
            builder.Services.AddTransient<BookingsPage>();
            builder.Services.AddTransient<PlansPage>();

            // Form pages (add / edit / delete)
            builder.Services.AddTransient<MemberFormPage>();
            builder.Services.AddTransient<CheckInFormPage>();
            builder.Services.AddTransient<BookingFormPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
