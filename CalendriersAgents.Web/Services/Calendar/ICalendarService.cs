using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services.Calendar
{
    public interface ICalendarService
    {
        Task<List<CalendarDto>> GetAllCalendarsAsync();

        Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar);

        Task AddCalendarAsync(CalendarDto calendar);

        Task UpdateCalendarAsync(CalendarDto calendar);

        Task<PlanningWeekDto> GetWeekAsync(DateTime startDate);
        Task<PlanningDayDto> GetDayAsync(DateTime startDate);

    }
}
