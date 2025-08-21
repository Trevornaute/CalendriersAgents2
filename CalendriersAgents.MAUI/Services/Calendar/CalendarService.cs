using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Maui.Storage;

namespace CalendriersAgents.MAUI.Services.Calendar
{
    public class CalendarService : ICalendarService
    {
        private readonly HttpClient _httpClient;

        public CalendarService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CalendarDto>> GetAllCalendarsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CalendarDto>>("api/calendar") ?? new();
        }

        public async Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar)
        {
            return await _httpClient.GetFromJsonAsync<CalendarDto>($"api/calendar/{IdCalendar}");
        }

        public Task AddCalendarAsync(CalendarDto calendarDto)
        {
            return _httpClient.PostAsJsonAsync("api/calendar", calendarDto);
        }

        public Task UpdateCalendarAsync(CalendarDto calendarDto)
        {
            return _httpClient.PutAsJsonAsync($"api/calendar/{calendarDto.IdCalendar}", calendarDto);
        }

        public async Task<CalendarWeekDto> GetWeekAsync(DateTime startDate)
        {
            var result = await _httpClient.GetFromJsonAsync<CalendarWeekDto?>($"api/calendar/week?start={startDate:yyyy-MM-dd}");
            return result ?? new CalendarWeekDto();
        }
    }
}
