using CalendriersAgents.API.Hubs;
using CalendriersAgents.API.Services;
using CalendriersAgents.API.Services.Calendar;
using CalendriersAgents.API.Services.CalendarStat;
using CalendriersAgents.API.Services.EventTask;
using CalendriersAgents.API.Services.Firebase;
using CalendriersAgents.API.Services.Ics;
using CalendriersAgents.API.Services.Jwt;
using CalendriersAgents.API.Services.PredefinedTask;
using CalendriersAgents.API.Services.PublicHoliday;
using CalendriersAgents.API.Services.Role;
using CalendriersAgents.API.Services.Team;
using CalendriersAgents.API.Services.User;
using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text;




var builder = WebApplication.CreateBuilder(args);

// Initialiser Firebase Admin SDK
if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("Firebase/serviceAccountKey.json")
    });
}

//--Pour activation CORS (cross-origin request blocked)
/*
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        builder => builder.WithOrigins("https://calendriersagents-web-geasdug2b3g6bhed.francecentral-01.azurewebsites.net") // port de ton client Blazor
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials()); // Permettre les credentials (cookies, autorisations, etc.)
});
*/

/*builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        builder => builder.WithOrigins("https://localhost:7103") // port de ton client Blazor
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials()); // Permettre les credentials (cookies, autorisations, etc.)
});*/

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor",
        builder => builder.WithOrigins("https://calagent.online") // port de ton client Blazor
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials()); // Permettre les credentials (cookies, autorisations, etc.)
});


//-----fin d'activation-----

//-- DbContext MySQL
builder.Services.AddDbContext<DBCalendrierAgentContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

//--fin DbContext MySQL
//Pour Authentification

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<AuthService>();
//service pour le Token JWT
builder.Services.AddScoped<IJwtService, JwtService>();
//service pour les statistiques de calendrier
builder.Services.AddScoped<ICalendarStatService, CalendarStatService>();
//service pour les utilisateurs
builder.Services.AddScoped<IUserService, UserService>();
//service pour l'authentification
builder.Services.AddScoped<IAuthService, AuthService>();
//service pour les équipes
builder.Services.AddScoped<ITeamService, TeamService>();
//service pour les rôles
builder.Services.AddScoped<IRoleService, RoleService>();
//service pour les jours fériés
builder.Services.AddScoped<IPublicHolidayService, PublicHolidayService>();
//service pour les tâches prédéfinies
builder.Services.AddScoped<IPredefinedTaskService, PredefinedTaskService>();
//service pour les événements et tâches
builder.Services.AddScoped<IEventTaskService, EventTaskService>();
//service pour les calendriers
builder.Services.AddScoped<ICalendarService, CalendarService>();
//pour les notifications
builder.Services.AddSignalR();
// Enregistrer le service pour l'injection
builder.Services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();
//pour le lien ics
builder.Services.AddScoped<IIcsService, IcsService>();





// Add services pour les controleurs API.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// --- Configure the HTTP request pipeline. ---
var app = builder.Build();

// 1) Faire confiance aux en-têtes du proxy (NGINX)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    // Optionnel mais conseillé : décommente et remplace par l'IP interne de ton conteneur NGINX
    KnownProxies = { IPAddress.Parse("172.19.0.5") } // IP du proxy Docker NGINX
});

// 2) Swagger (HTTP & HTTPS via NGINX)
app.UseSwagger();
//app.UseSwaggerUI();
app.UseSwaggerUI(c =>
{
    c.RoutePrefix = "swagger"; // ton NGINX mappe /api/swagger -> /swagger
});

// Ne pas forcer HTTPS côté API pour accepter HTTP via NGINX
//app.UseHttpsRedirection();
//app.UseHsts();

app.UseRouting();// construit la route à partir de l’URL

app.UseCors("AllowBlazor"); // doit être entre UseRouting et UseAuthorization



//doit être avant app.Run()
app.UseAuthentication();// Vérifie le token JWT dans les requêtes entrantes
app.UseAuthorization();//Vérifie les régle [Authorize]


// Lancement de l'application
app.MapControllers(); // Permet de déclencher les actions d'API
//pour les notifications à placer juste avant app.Run()
app.MapHub<NotificationHub>("/notificationhub");


app.Run();


