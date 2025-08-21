using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services.CalendarStat
{
    public interface ICalendarStatService
    {
        Task<List<CalendarStatResultDto>> GetPredefinedTasksStatsAsync(CalendarStatFilterDto filter);

    }
}
