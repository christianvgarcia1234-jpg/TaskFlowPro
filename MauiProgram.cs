
using System.Net.Http;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using TaskFlowPro.Data;
using TaskFlowPro.Services;
using TaskFlowPro.Views;

namespace TaskFlowPro
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont(
                        "OpenSans-Regular.ttf",
                        "OpenSansRegular");

                    fonts.AddFont(
                        "OpenSans-Semibold.ttf",
                        "OpenSansSemibold");
                });

            // DATABASE
            builder.Services.AddSingleton<AppDatabase>();

            // NAVIGATION
            builder.Services.AddSingleton<AppShell>();

            // CLOUD WEATHER SERVICE
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<WeatherService>();

            // LOCAL NOTIFICATIONS
            builder.Services.AddSingleton<NotificationService>();

            // APPLICATION PAGES
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<TasksPage>();
            builder.Services.AddTransient<TaskEditorPage>();
            builder.Services.AddTransient<CoursesPage>();
            builder.Services.AddTransient<CalendarPage>();
            builder.Services.AddTransient<FocusPage>();
            builder.Services.AddTransient<AnalyticsPage>();
            builder.Services.AddTransient<GoalsPage>();
            builder.Services.AddTransient<SettingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
