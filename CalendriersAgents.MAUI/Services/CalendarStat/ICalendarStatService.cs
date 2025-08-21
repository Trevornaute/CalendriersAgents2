using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.MAUI.Services.CalendarStat
{
    public interface ICalendarStatService
    {
        Task<List<CalendarStatResultDto>> GetPredefinedTasksStatsAsync(CalendarStatFilterDto filter);

    }
}
