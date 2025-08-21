using CalendriersAgents.Share.DTOs;
using Blazored.LocalStorage;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;


namespace CalendriersAgents.Web.Services.Calendar
{
    public class CalendarService : ICalendarService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public CalendarService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        public async Task<List<CalendarDto>> GetAllCalendarsAsync() =>
         await _httpClient.GetFromJsonAsync<List<CalendarDto>>("calendar") ?? new();
        //await _httpClient.GetFromJsonAsync<List<CalendarDto>>("api/calendar") ?? new();

        public async Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar) =>
         await _httpClient.GetFromJsonAsync<CalendarDto>($"calendar/{IdCalendar}");
        //await _httpClient.GetFromJsonAsync<CalendarDto>($"api/calendar/{IdCalendar}");

        public Task AddCalendarAsync(CalendarDto calendarDto) =>
         _httpClient.PostAsJsonAsync("calendar", calendarDto);
        //_httpClient.PostAsJsonAsync("api/calendar", calendarDto);

        public Task UpdateCalendarAsync(CalendarDto calendarDto) =>
         _httpClient.PutAsJsonAsync($"calendar/{calendarDto.IdCalendar}", calendarDto);
        //_httpClient.PutAsJsonAsync($"api/calendar/{calendarDto.IdCalendar}", calendarDto);

        public async Task<PlanningWeekDto> GetWeekAsync(DateTime startDate)
        {
            var result = await _httpClient.GetFromJsonAsync<PlanningWeekDto?>($"calendar/week?start={startDate:yyyy-MM-dd}");
            //var result = await _httpClient.GetFromJsonAsync<PlanningWeekDto?>($"api/calendar/week?start={startDate:yyyy-MM-dd}");
            return result ?? new PlanningWeekDto(); // garantit un retour non null
        }

        public async Task<PlanningDayDto> GetDayAsync(DateTime startDate)
        {
           var result = await _httpClient.GetFromJsonAsync<PlanningDayDto?>($"calendar/day?start={startDate:yyyy-MM-dd}");
           //var result = await _httpClient.GetFromJsonAsync<PlanningDayDto?>($"api/calendar/day?start={startDate:yyyy-MM-dd}");
            return result ?? new PlanningDayDto(); // garantit un retour non null
        }

    }
}

