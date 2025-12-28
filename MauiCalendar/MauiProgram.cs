using Microsoft.Extensions.Logging;
using MauiCalendar.Repos;
using MauiCalendar.ViewModel;
using MauiCalendar.Views;
using MauiCalendar.Resources.Converters;
using MauiCalendar;


namespace MauiCalendar;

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
                fonts.AddFont("ROCK.TTF", "ROCK");
                fonts.AddFont("Rockwell-Bold.ttf", "RockwellBold");
            });


        RegisterServices(builder.Services);
        RegisterConverters(builder.Services);

        return builder.Build();
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<DatabaseService>();
        services.AddSingleton<CalendarViewModel>();
        services.AddTransient<CalendarPage>();
    }

    private static void RegisterConverters(IServiceCollection services)
    {
        services.AddSingleton<DayColorConverter>();
        services.AddSingleton<TodayColorConverter>();
        services.AddSingleton<MarkedColorConverter>();
        services.AddSingleton<BoolToBoldConverter>();
    }
}