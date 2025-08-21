using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.SignalR.Client;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace CalendriersAgents.Web.Services
{
    public class NotificationService : INotificationService
    {
        private HubConnection? _hubConnection;
        private readonly HttpClient _httpClient;

        public event Action<string>? OnNotificationReceived;
        public NotificationService(HttpClient http)
        {
            _httpClient = http;
        }

        public async Task StartNotificationAsync()
        {
            if (_hubConnection is not null && _hubConnection.State == HubConnectionState.Connected)
                return;
            
            _hubConnection = new HubConnectionBuilder()
            .WithUrl("https://calagent.online/notificationhub")
            .WithAutomaticReconnect()
            .Build();
            /*
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7090/notificationhub") // adapte si nécessaire
                .WithAutomaticReconnect()
                .Build();
            */
            _hubConnection.On<string>("ReceiveNotification", message =>
            {
                OnNotificationReceived?.Invoke(message);
            });

            await _hubConnection.StartAsync();

            var myTeams = await _httpClient.GetFromJsonAsync<List<TeamDto>>("team/myTeam");
            // var myTeams = await _httpClient.GetFromJsonAsync<List<TeamDto>>("api/team/myTeam");
            if (myTeams != null)
            {
                foreach (var team in myTeams)
                {
                    await _hubConnection.SendAsync("JoinGroup", $"team-{team.IdTeam}");
                }
            }
        }
    }
}
