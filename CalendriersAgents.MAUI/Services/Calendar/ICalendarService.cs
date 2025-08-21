using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.MAUI.Services.Calendar
{
    public interface ICalendarService
    {
        Task<List<CalendarDto>> GetAllCalendarsAsync();

        Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar);

        Task AddCalendarAsync(CalendarDto calendar);

        Task UpdateCalendarAsync(CalendarDto calendar);

        Task<CalendarWeekDto> GetWeekAsync(DateTime startDate);

    }
}
