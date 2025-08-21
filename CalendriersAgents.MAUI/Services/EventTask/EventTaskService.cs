using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Text.Json;

namespace CalendriersAgents.MAUI.Services.EventTask
{
    public class EventTaskService : IEventTaskService
    {
        private readonly HttpClient _http;

        public EventTaskService(HttpClient http)
        {
            _http = http;
        }

        public async Task AddCalendarsEventsAsync(EventTaskDto eventTaskDto)
        {
            var response = await _http.PostAsJsonAsync("api/eventTask", eventTaskDto);

            response.EnsureSuccessStatusCode();
        }
        public async Task UpdateEventAsync(EventTaskDto eventTaskDto)
        {
   
            var response = await _http.PutAsJsonAsync("api/eventTask", eventTaskDto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteEventAsync(int IdEventTask)
        {
            var response = await _http.DeleteAsync($"api/eventTask/{IdEventTask}");
            response.EnsureSuccessStatusCode();
        }

        public async Task DuplicateEventsAsync(int userId, string teamName, DateTime sourceDate, List<DateTime> targetDates)
        {
            var payload = new
            {
                IdUser = userId,
                TeamName = teamName,
                SourceDate = sourceDate,
                TargetDates = targetDates
            };

            var response = await _http.PostAsJsonAsync("api/eventTask/duplicateEvent", payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new ApplicationException($"Erreur duplication événements : {error}");
            }
        }

    }
}
