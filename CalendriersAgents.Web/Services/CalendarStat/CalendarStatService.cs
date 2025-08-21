using CalendriersAgents.Share.DTOs;
using System.Net.Http.Json;

namespace CalendriersAgents.Web.Services.CalendarStat
{
    public class CalendarStatService : ICalendarStatService
    {
        private readonly HttpClient _http;

        public CalendarStatService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<CalendarStatResultDto>> GetPredefinedTasksStatsAsync(CalendarStatFilterDto filter)
        {
            var response = await _http.PostAsJsonAsync("calendarstat/predefined-tasks-stats", filter);
            //var response = await _http.PostAsJsonAsync("api/calendarstat/predefined-tasks-stats", filter);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<CalendarStatResultDto>>();
                return result ?? new List<CalendarStatResultDto>();
            }

            return new List<CalendarStatResultDto>();
        }

    }
}
