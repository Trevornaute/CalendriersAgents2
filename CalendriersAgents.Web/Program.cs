using Blazored.LocalStorage;
using CalendriersAgents.Web;
using CalendriersAgents.Web.Pages.Admin;
using CalendriersAgents.Web.Services;
using CalendriersAgents.Web.Services.Calendar;
using CalendriersAgents.Web.Services.CalendarStat;
using CalendriersAgents.Web.Services.EventTask;
using CalendriersAgents.Web.Services.PredefinedTask;
using CalendriersAgents.Web.Services.PublicHoliday;
using CalendriersAgents.Web.Services.Role;
using CalendriersAgents.Web.Services.Team;
using CalendriersAgents.Web.Services.User;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using System.Net.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// LocalStorage (Blazored)
builder.Services.AddBlazoredLocalStorage();

//  Authentification / autorisation
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<CustomAuthStateProvider>(); // Pour utiliser directement dans les pages

// Token handler personnalisé
builder.Services.AddScoped<AuthTokenHandler>();

// HttpClient avec injection automatique du token
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri("https://calagent.online/api/");
    //client.BaseAddress = new Uri("https://localhost:7090/");
})
.AddHttpMessageHandler<AuthTokenHandler>();

// 2. Injection globale via IHttpClientFactory
builder.Services.AddScoped(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return factory.CreateClient("ApiClient");
});




// Enregistrer les services métiers en injectant le bon HttpClient
builder.Services.AddScoped<IAuthService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var localStorage = sp.GetRequiredService<ILocalStorageService>();
    var authProvider = sp.GetRequiredService<CustomAuthStateProvider>();
    return new AuthService(factory.CreateClient("ApiClient"), localStorage, authProvider);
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
    var localStorage = sp.GetRequiredService<ILocalStorageService>();
    return new TeamService(factory.CreateClient("ApiClient"), localStorage);
});

builder.Services.AddScoped<ICalendarService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var localStorage = sp.GetRequiredService<ILocalStorageService>();
    return new CalendarService(factory.CreateClient("ApiClient"), localStorage);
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
builder.Services.AddScoped<INotificationService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new NotificationService(factory.CreateClient("ApiClient"));
});


// pour charger les Services métiers
builder.Services.AddScoped<UserAddState>();
builder.Services.AddScoped<UserEditState>();
builder.Services.AddScoped<TeamAddState>();
builder.Services.AddScoped<TeamEditState>();
builder.Services.AddScoped<PredefinedTaskEditState>();
builder.Services.AddScoped<PredefinedTaskAddState>();
//pour les notifications




await builder.Build().RunAsync();

