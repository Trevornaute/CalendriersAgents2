using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.CalendarStat
{
    public interface ICalendarStatService
    {
        Task<List<CalendarStatResultDto>> GetPredefinedTasksStatsAsync(CalendarStatFilterDto filter);
        Task<List<DateOnly>> GetPublicHolidaysBetweenAsync(DateOnly start, DateOnly end);
    }
}
