using CalendriersAgents.Core.Data;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CalendriersAgents.API.Services.CalendarStat
{
    public class CalendarStatService : ICalendarStatService
    {
        private readonly DBCalendrierAgentContext _context;

        public CalendarStatService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<CalendarStatResultDto>> GetPredefinedTasksStatsAsync(CalendarStatFilterDto filter)
        {
            var team = await _context.Teams.FindAsync(filter.IdTeam);
            if (team == null) return [];

            var calendar = await _context.Calendars.FirstOrDefaultAsync(c => c.Year == filter.StartDate.Year);
            if (calendar == null) return [];

            var publicHolidayDates = await _context.PublicHolidays
                .Where(h => h.IdCalendar == calendar.IdCalendar)
                .Select(h => h.HolidayDate)
                .ToListAsync();

            var query = _context.EventTasks
                .Include(e => e.IdUserAgentNavigation)
                .Include(e => e.IdPredefinedTaskNavigation)
                .Where(e =>
                    e.IdTeam == filter.IdTeam &&
                    e.StartDate >= filter.StartDate &&
                    e.StartDate <= filter.EndDate &&
                    e.IdPredefinedTask != null);

            if (filter.IdPredefinedTask.HasValue)
                query = query.Where(e => e.IdPredefinedTask == filter.IdPredefinedTask);

            var grouped = await query
                .GroupBy(e => new
                {
                    e.IdUserAgentNavigation.UserName,
                    e.IdPredefinedTaskNavigation.Title
                })
                .Select(g => new CalendarStatResultDto
                {
                    TeamName = team.TeamName,
                    Username = g.Key.UserName,
                    TaskTitle = g.Key.Title,

                    WeekDates = g
                        .Where(e =>
                         e.StartDate.DayOfWeek >= DayOfWeek.Monday &&
                         e.StartDate.DayOfWeek <= DayOfWeek.Friday &&
                         !publicHolidayDates.Contains(DateOnly.FromDateTime(e.StartDate)))
                        .Select(e => e.StartDate.Date)
                        .ToList(),

                                        WeekendDates = g
                        .Where(e => e.StartDate.DayOfWeek == DayOfWeek.Saturday || e.StartDate.DayOfWeek == DayOfWeek.Sunday)
                        .Select(e => e.StartDate.Date)
                        .ToList(),

                                        HolidayDates = g
                        .Where(e => publicHolidayDates.Contains(DateOnly.FromDateTime(e.StartDate)))
                        .Select(e => e.StartDate.Date)
                        .ToList(),
                                    })
                .ToListAsync();

            return grouped;
        }

        public async Task<List<DateOnly>> GetPublicHolidaysBetweenAsync(DateOnly start, DateOnly end)
        {
            return await _context.PublicHolidays
                .Where(h => h.HolidayDate >= start && h.HolidayDate <= end)
                .Select(h => h.HolidayDate)
                .ToListAsync();
        }
    }
}
