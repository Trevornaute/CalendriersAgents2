using CalendriersAgents.MAUI.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using CalendriersAgents.MAUI.Services.Calendar;
using CalendriersAgents.MAUI.Services.CalendarStat;
using CalendriersAgents.MAUI.Services.EventTask;
using CalendriersAgents.MAUI.Services.PredefinedTask;
using CalendriersAgents.MAUI.Services.PublicHoliday;
using CalendriersAgents.MAUI.Services.Role;
using CalendriersAgents.MAUI.Services.Team;
using CalendriersAgents.MAUI.Services.User;
using CalendriersAgents.MAUI.Services.Storage;

namespace CalendriersAgents.MAUI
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
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
            //localStorage
            builder.Services.AddScoped<ILocalStorageService, MauiLocalStorageService>();

            // Authentification / autorisation
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
            builder.Services.AddScoped<CustomAuthStateProvider>();

            // Token handler
            builder.Services.AddScoped<AuthTokenHandler>();

            // HttpClient
            builder.Services.AddHttpClient("ApiClient", client =>
            {
                client.BaseAddress = new Uri("https://calagent.online/");
            }).AddHttpMessageHandler<AuthTokenHandler>();


            // Services métiers
            builder.Services.AddScoped<IAuthService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                var authProvider = sp.GetRequiredService<CustomAuthStateProvider>();
                return new AuthService(factory.CreateClient("ApiClient"), authProvider);
            });

            builder.Services.AddScoped<IUserService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new UserService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<IRoleService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new RoleService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<ITeamService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new TeamService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<ICalendarService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new CalendarService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<IPublicHolidayService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new PublicHolidayService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<IPredefinedTaskService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new PredefinedTaskService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<IEventTaskService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new EventTaskService(factory.CreateClient("ApiClient"));
            });

            builder.Services.AddScoped<ICalendarStatService>(sp =>
            {
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new CalendarStatService(factory.CreateClient("ApiClient"));
            });

            // États Razor
            builder.Services.AddScoped<UserAddState>();
            builder.Services.AddScoped<UserEditState>();
            builder.Services.AddScoped<TeamAddState>();
            builder.Services.AddScoped<TeamEditState>();
            builder.Services.AddScoped<PredefinedTaskAddState>();
            builder.Services.AddScoped<PredefinedTaskEditState>();


            return builder.Build();
        }
    }
}
