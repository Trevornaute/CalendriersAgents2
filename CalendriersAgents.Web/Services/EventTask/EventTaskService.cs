using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CalendriersAgents.Web.Services.EventTask
{
    public class EventTaskService : IEventTaskService
    {
        private readonly HttpClient _httpClient;

        public EventTaskService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task AddCalendarsEventsAsync(EventTaskDto eventTaskDto)
        {
            var response = await _httpClient.PostAsJsonAsync("eventTask", eventTaskDto);
            //var response = await _httpClient.PostAsJsonAsync("api/eventTask", eventTaskDto);

            response.EnsureSuccessStatusCode();
        }
        public async Task UpdateEventAsync(EventTaskDto eventTaskDto)
        {
   
            var response = await _httpClient.PutAsJsonAsync("eventTask", eventTaskDto);
            //var response = await _httpClient.PutAsJsonAsync("api/eventTask", eventTaskDto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteEventAsync(int IdEventTask)
        {
            var response = await _httpClient.DeleteAsync($"eventTask/{IdEventTask}");
            //var response = await _httpClient.DeleteAsync($"api/eventTask/{IdEventTask}");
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

            var response = await _httpClient.PostAsJsonAsync("eventTask/duplicateEvent", payload);
            //var response = await _httpClient.PostAsJsonAsync("api/eventTask/duplicateEvent", payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new ApplicationException($"Erreur duplication événements : {error}");
            }
        }

        public async Task<bool> ConfirmerTachesGroupeSemaineAsync(DateTime weekStart, string groupName)
        {
            var payload = new
            {
                StartDate = weekStart,
                GroupName = groupName
            };

            var response = await _httpClient.PostAsJsonAsync("eventTask/confirmerTachesGroupeSemaine", payload);
            //var response = await _httpClient.PostAsJsonAsync("api/eventTask/confirmerTachesGroupeSemaine", payload);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<LogChangeDto>> GetLogChangesByCalendarAsync(int idCalendar)
        {
            var response = await _httpClient.GetAsync($"eventTask/logs/{idCalendar}");
            //var response = await _httpClient.GetAsync($"api/eventTask/logs/{idCalendar}");

            if (response.IsSuccessStatusCode)
            {
                var logs = await response.Content.ReadFromJsonAsync<List<LogChangeDto>>();
                return logs ?? new List<LogChangeDto>();
            }

            return new List<LogChangeDto>();
        }
    }
}
