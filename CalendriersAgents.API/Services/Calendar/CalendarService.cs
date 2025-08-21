using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CalendriersAgents.API.Services.Calendar
{
    public class CalendarService : ICalendarService
    {
        private readonly DBCalendrierAgentContext _context;

        public CalendarService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<CalendarDto>> GetAllCalendarsAsync()
        {
            return await _context.Calendars
                .Select(c => new CalendarDto
                {
                    IdCalendar = c.IdCalendar,
                    Name = c.Name,
                    Description = c.Description,
                    Year = c.Year,
                    CreateDate = c.CreateDate,
                    HasPublicHolidays = c.HasPublicHolidays
                })
                .ToListAsync();
        }

        public async Task<CalendarDto?> GetCalendarByIdAsync(int IdCalendar)
        {
            var calendar = await _context.Calendars.FindAsync(IdCalendar);
            if (calendar == null) return null;

            return new CalendarDto
            {
                IdCalendar = calendar.IdCalendar,
                Name = calendar.Name,
                Description = calendar.Description,
                Year = calendar.Year,
                CreateDate = calendar.CreateDate
            };
        }

        public async Task<int?> CreateCalendarAsync(CalendarDto calendarDto)
        {
            var exists = await _context.Calendars.AnyAsync(c => c.Year == calendarDto.Year);
            if (exists) return null;

            var calendar = new CalendriersAgents.Core.Models.Calendar
            {
                Name = calendarDto.Name,
                Description = calendarDto.Description,
                Year = calendarDto.Year,
                CreateDate = calendarDto.CreateDate
            };

            _context.Calendars.Add(calendar);
            await _context.SaveChangesAsync();
            return calendar.IdCalendar;
        }

        public async Task<bool> UpdateCalendarAsync(int IdCalendar, CalendarDto calendarDto)
        {
            var calendar = await _context.Calendars.FindAsync(IdCalendar);
            if (calendar == null) return false;

            calendar.Name = calendarDto.Name;
            calendar.Description = calendarDto.Description;
            calendar.Year = calendarDto.Year;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PlanningWeekDto?> GetWeekAsync(DateTime start, int userId)
        {
            if (start.DayOfWeek != DayOfWeek.Monday)
                return null;

            var calendar = await _context.Calendars
                .FirstOrDefaultAsync(c => c.Year == start.Year);

            if (calendar == null)
                return null;

            // Étape 1 : Récupérer les groupes du user connecté
            var myTeamIds = await _context.UserTeams
                .Where(ut => ut.IdUser == userId)
                .Select(ut => ut.IdTeam)
                .Distinct()
                .ToListAsync();

            // Étape 2 : Récupérer les agents (avec rôle "Agent") appartenant à ces groupes
            var agentIds = await _context.UserTeams
                .Where(ut => myTeamIds.Contains(ut.IdTeam))
                .Select(ut => ut.IdUser)
                .Distinct()
                .Join(_context.Users,
                    idUser => idUser,
                    u => u.IdUser,
                    (idUser, u) => new { u.IdUser, u.IdRoleNavigation.RoleName, u.IsActive })
                .Where(x => x.RoleName == "Agent" && x.IsActive == true)
                .Select(x => x.IdUser)
                .Distinct()
                .ToListAsync();

            // Étape 3 : Récupérer les événements liés à ces agents et ces groupes uniquement
            var events = await _context.EventTasks
                .Include(e => e.IdUserAgentNavigation)
                .Include(e => e.IdUserCreatorNavigation)
                .Include(e => e.IdTeamNavigation)
                .Where(e =>
                    e.StartDate >= start &&
                    e.StartDate < start.AddDays(7) &&
                    agentIds.Contains(e.IdUserAgent ?? 0) &&
                    myTeamIds.Contains(e.IdTeam ?? 0)) // important : seulement les groupes visibles
                .Select(e => new EventTaskDto
                {
                    IdEventTask = e.IdEventTask,
                    Title = e.Title,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Duration = e.Duration,
                    IdUserAgent = e.IdUserAgent,
                    IdUserCreator = e.IdUserCreator,
                    IdTeam = e.IdTeam,
                    IdCalendar = e.IdCalendar,
                    IdPredefinedTask = e.IdPredefinedTask,
                    AgentUsername = e.IdUserAgentNavigation.UserName,
                    CreatorUsername = e.IdUserCreatorNavigation.UserName,
                    TeamName = e.IdTeamNavigation.TeamName,
                    Confirmed = e.Confirmed
                })
                .ToListAsync();

            // Étape 4 : Récupérer les infos agents avec uniquement les équipes visibles (sans OUTER APPLY)
            // Étape 4 : Agents + équipes visibles (pas de collection imbriquée en SQL)
            var agents = (await (
                from u in _context.Users
                join r in _context.Roles on u.IdRole equals r.IdRole
                join ut in _context.UserTeams on u.IdUser equals ut.IdUser
                join t in _context.Teams on ut.IdTeam equals t.IdTeam
                where agentIds.Contains(u.IdUser)
                      && myTeamIds.Contains(ut.IdTeam)     // seulement les groupes visibles
                      && r.RoleName == "Agent"
                      && u.IsActive == true
                select new { u.IdUser, u.UserName, t.TeamName }
            ).ToListAsync())                                // <-- matérialiser ici
            .GroupBy(x => new { x.IdUser, x.UserName })     // <-- grouper en mémoire
            .OrderBy(g => g.Key.UserName)
            .Select(g => new AgentPlanningDto
            {
                IdUser = g.Key.IdUser,
                UserName = g.Key.UserName,
                Teams = g.Select(x => x.TeamName)
                            .Distinct()
                            .OrderBy(n => n)
                            .ToList()
            })
            .ToList();




            return new PlanningWeekDto
            {
                IdCalendar = calendar.IdCalendar,
                StartDate = start,
                Days = Enumerable.Range(0, 7)
                    .Select(offset => new CalendarDayDto
                    {
                        Date = start.AddDays(offset)
                    }).ToList(),
                Events = events,
                Agents = agents
            };
        }
        //Recherche d'un calendrier existant pour l'année donnée / si pas trouvé, le créer
        public async Task<int> GetOrCreateCalendarIdByYearAsync(int year)
        {
            var calendar = await _context.Calendars
                .FirstOrDefaultAsync(c => c.Year == year);

            if (calendar == null)
            {
                calendar = new CalendriersAgents.Core.Models.Calendar
                {
                    Name = $"Calendrier {year}",
                    Description = $"Jours fériés Belgique {year}",
                    Year = year,
                    TimeZone = "Europe/Brussels",
                    CreateDate = DateTime.Now,
                    HasPublicHolidays = false
                };

                _context.Calendars.Add(calendar);
                await _context.SaveChangesAsync();
            }

            return calendar.IdCalendar;
        }


    public async Task<PlanningDayDto?> GetDayAsync(DateTime start, int userId)
        {


            var calendar = await _context.Calendars
                .FirstOrDefaultAsync(c => c.Year == start.Year);

            if (calendar == null)
                return null;

            // Étape 1 : Récupérer les groupes du user connecté
            var myTeamIds = await _context.UserTeams
                .Where(ut => ut.IdUser == userId)
                .Select(ut => ut.IdTeam)
                .Distinct()
                .ToListAsync();

            // Étape 2 : Récupérer les agents (avec rôle "Agent") appartenant à ces groupes
            var agentIds = await _context.UserTeams
                .Where(ut => myTeamIds.Contains(ut.IdTeam))
                .Select(ut => ut.IdUser)
                .Distinct()
                .Join(_context.Users,
                    idUser => idUser,
                    u => u.IdUser,
                    (idUser, u) => new { u.IdUser, u.IdRoleNavigation.RoleName, u.IsActive })
                .Where(x => x.RoleName == "Agent" && x.IsActive == true)
                .Select(x => x.IdUser)
                .Distinct()
                .ToListAsync();

            // Étape 3 : Récupérer les événements liés à ces agents et ces groupes uniquement
            var events = await _context.EventTasks
                .Include(e => e.IdUserAgentNavigation)
                .Include(e => e.IdUserCreatorNavigation)
                .Include(e => e.IdTeamNavigation)
                .Where(e =>
                    e.StartDate >= start &&
                    e.StartDate < start.AddDays(7) &&
                    agentIds.Contains(e.IdUserAgent ?? 0) &&
                    myTeamIds.Contains(e.IdTeam ?? 0)) // important : seulement les groupes visibles
                .Select(e => new EventTaskDto
                {
                    IdEventTask = e.IdEventTask,
                    Title = e.Title,
                    Description = e.Description,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Duration = e.Duration,
                    IdUserAgent = e.IdUserAgent,
                    IdUserCreator = e.IdUserCreator,
                    IdTeam = e.IdTeam,
                    IdCalendar = e.IdCalendar,
                    IdPredefinedTask = e.IdPredefinedTask,
                    AgentUsername = e.IdUserAgentNavigation.UserName,
                    CreatorUsername = e.IdUserCreatorNavigation.UserName,
                    TeamName = e.IdTeamNavigation.TeamName,
                    Confirmed = e.Confirmed
                })
                .ToListAsync();

            // Étape 4 : Récupérer les infos agents avec uniquement les équipes visibles (sans OUTER APPLY)
            // Étape 4 : Agents + équipes visibles (pas de collection imbriquée en SQL)
            var agents = (await (
                from u in _context.Users
                join r in _context.Roles on u.IdRole equals r.IdRole
                join ut in _context.UserTeams on u.IdUser equals ut.IdUser
                join t in _context.Teams on ut.IdTeam equals t.IdTeam
                where agentIds.Contains(u.IdUser)
                      && myTeamIds.Contains(ut.IdTeam)     // seulement les groupes visibles
                      && r.RoleName == "Agent"
                      && u.IsActive == true
                select new { u.IdUser, u.UserName, t.TeamName }
            ).ToListAsync())                                // <-- matérialiser ici
            .GroupBy(x => new { x.IdUser, x.UserName })     // <-- grouper en mémoire
            .OrderBy(g => g.Key.UserName)
            .Select(g => new AgentPlanningDto
            {
                IdUser = g.Key.IdUser,
                UserName = g.Key.UserName,
                Teams = g.Select(x => x.TeamName)
                            .Distinct()
                            .OrderBy(n => n)
                            .ToList()
            })
            .ToList();




            return new PlanningDayDto
            {
                IdCalendar = calendar.IdCalendar,
                StartDate = start,
                Day = new List<CalendarDayDto>
                {
                    new CalendarDayDto
                    {
                        Date = start
                    }
                },
                Events = events,
                Agents = agents
            };
        }
    }
}
