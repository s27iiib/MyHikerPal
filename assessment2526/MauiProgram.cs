using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using CommunityToolkit.Maui;
using assessment2526.Services; // Add this using
using assessment2526.Views;    // Add this using

namespace assessment2526
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiMaps()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCamera()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                });

           
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<StepCounterService>();
            builder.Services.AddSingleton<FirebaseDbService>();

            
            builder.Services.AddTransient<AuthPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<TrailSessionPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}