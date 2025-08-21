using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.Calendar
{
    public interface ICalendarService
    {
        Task<List<CalendarDto>> GetAllCalendarsAsync();
        Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar);
        Task<int?> CreateCalendarAsync(CalendarDto calendarDto);
        Task<bool> UpdateCalendarAsync(int IdCalendar, CalendarDto calendarDto);
        Task<PlanningWeekDto?> GetWeekAsync(DateTime start, int userId);
        Task<PlanningDayDto?> GetDayAsync(DateTime start, int userId);
        Task<int> GetOrCreateCalendarIdByYearAsync(int year);

    }
}
