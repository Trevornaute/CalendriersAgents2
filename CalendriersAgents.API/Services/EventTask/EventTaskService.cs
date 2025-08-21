using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CalendriersAgents.API.Services.EventTask
{
    public class EventTaskService : IEventTaskService
    {
        private readonly DBCalendrierAgentContext _context;

        public EventTaskService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<bool> AddAsync(EventTaskDto eventTaskDto, int userIdCreator)
        {
            if (eventTaskDto.IdUserCreator != userIdCreator)
                return false;

            var newEvent = new CalendriersAgents.Core.Models.EventTask
            {
                Title = eventTaskDto.Title,
                Description = eventTaskDto.Description,
                StartDate = eventTaskDto.StartDate,
                EndDate = eventTaskDto.EndDate,
                Duration = eventTaskDto.Duration,
                IdUserAgent = eventTaskDto.IdUserAgent ?? 0,
                IdUserCreator = userIdCreator,
                IdTeam = eventTaskDto.IdTeam ?? 0,
                IdCalendar = eventTaskDto.IdCalendar,
                IdPredefinedTask = eventTaskDto.IdPredefinedTask ?? 0
            };

            _context.EventTasks.Add(newEvent);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(EventTaskDto eventTaskDto, int userIdCreator)
        {
            var role = await _context.Users
                        .Where(u => u.IdUser == userIdCreator)
                        .Select(u => u.IdRole)
                        .FirstOrDefaultAsync();

            if (role != 1 && role != 2)
                return false; // agents non autorisés à modifier

            if (eventTaskDto.EndDate <= eventTaskDto.StartDate)
                return false;

            var eventT = await _context.EventTasks.FindAsync(eventTaskDto.IdEventTask);
            if (eventT == null)
                return false;

            // Seulement log si confirmé
            if (eventT.Confirmed)
            {
                // Récupérer le nom du groupe (TeamName) via IdTeam
                var teamName = await _context.Teams
                    .Where(t => t.IdTeam == eventT.IdTeam)
                    .Select(t => t.TeamName)
                    .FirstOrDefaultAsync();
                //Récupéré le nom du manager ou admin
                var userNameCreator = await _context.Users
                    .Where(t => t.IdUser == userIdCreator)
                    .Select(t => t.UserName)
                    .FirstOrDefaultAsync();
                //Récupérer le nom de l'agent
                var userNameAgent = await _context.Users
                    .Where(t => t.IdUser == eventT.IdUserAgent)
                    .Select(t => t.UserName)
                    .FirstOrDefaultAsync();

                _context.LogChanges.Add(new CalendriersAgents.Core.Models.LogChange
                {
                    IdEventTaskLog = eventT.IdEventTask,
                    DateTimeChange = DateTime.Now,
                    IdCalendar = eventT.IdCalendar,
                    Title = eventT.Title,
                    IdUserAgent = eventT.IdUserAgent ?? 0,
                    IdUserCreator = userIdCreator,
                    UserNameCreator = userNameCreator,
                    UserNameAgent = userNameAgent,
                    StarTime = eventT.StartDate,
                    EndTime = eventT.EndDate,
                    IdTeam = eventT.IdTeam ?? 0,
                    TeamName = teamName,
                    StatusModified = true, // Modification
                    StatusDeleted = false
                });
            }

            eventT.Title = eventTaskDto.Title;
            eventT.Description = eventTaskDto.Description;
            eventT.StartDate = eventTaskDto.StartDate;
            eventT.EndDate = eventTaskDto.EndDate;
            eventT.Duration = eventTaskDto.Duration;
            eventT.IdTeam = eventTaskDto.IdTeam;
            eventT.IdUserAgent = eventTaskDto.IdUserAgent;
            eventT.IdUserCreator = userIdCreator;
            eventT.IdCalendar = eventTaskDto.IdCalendar;
            eventT.IdPredefinedTask = eventTaskDto.IdPredefinedTask;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int IdEventTask, int userIdCreator)
        {

            var role = await _context.Users
                       .Where(u => u.IdUser == userIdCreator)
                       .Select(u => u.IdRole)
                       .FirstOrDefaultAsync();

            if (role != 1 && role != 2)
                return false; // agents non autorisés à modifier

            var eventT = await _context.EventTasks.FindAsync(IdEventTask);
            if (eventT == null)
                return false;


            // Seulement log si confirmé
            if (eventT.Confirmed)
            {
                // Récupérer le nom du groupe (TeamName) via IdTeam
                var teamName = await _context.Teams
                    .Where(t => t.IdTeam == eventT.IdTeam)
                    .Select(t => t.TeamName)
                    .FirstOrDefaultAsync();
                //Récupéré le nom du manager ou admin
                var userNameCreator = await _context.Users
                    .Where(t => t.IdUser == userIdCreator)
                    .Select(t => t.UserName)
                    .FirstOrDefaultAsync();
                //Récupérer le nom de l'agent
                var userNameAgent = await _context.Users
                    .Where(t => t.IdUser == eventT.IdUserAgent)
                    .Select(t => t.UserName)
                    .FirstOrDefaultAsync();

                _context.LogChanges.Add(new CalendriersAgents.Core.Models.LogChange
                {
                    IdEventTaskLog = eventT.IdEventTask,
                    IdCalendar = eventT.IdCalendar,
                    DateTimeChange = DateTime.Now,
                    Title = eventT.Title,
                    IdUserAgent = eventT.IdUserAgent ?? 0,
                    IdUserCreator = eventT.IdUserCreator ?? 0,
                    UserNameCreator = userNameCreator,
                    UserNameAgent = userNameAgent,
                    StarTime = eventT.StartDate,
                    EndTime = eventT.EndDate,
                    IdTeam = eventT.IdTeam ?? 0,
                    TeamName = teamName,
                    StatusModified = false,
                    StatusDeleted = true// ❌ Suppression
                });
            }

            _context.EventTasks.Remove(eventT);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string? Message)> DuplicateEventsAsync(DuplicateEventDto duplicateEventDto)
        {
            var team = await _context.Teams.FirstOrDefaultAsync(t => t.TeamName == duplicateEventDto.TeamName);
            if (team == null)
                return (false, $"Équipe '{duplicateEventDto.TeamName}' non trouvée.");

            var idTeam = team.IdTeam;
            var sourceDate = duplicateEventDto.SourceDate.Date;
            var targetDates = duplicateEventDto.TargetDates.Select(d => d.Date).Distinct().ToList();

            var sourceEvents = await _context.EventTasks
                .Where(e => e.IdUserAgent == duplicateEventDto.IdUser && e.IdTeam == idTeam && e.StartDate.Date == sourceDate)
                .ToListAsync();

            if (!sourceEvents.Any())
                return (false, "Aucun événement à dupliquer pour ce jour.");

            foreach (var targetDate in targetDates)
            {
                foreach (var ev in sourceEvents)
                {
                    var newStart = targetDate.Add(ev.StartDate.TimeOfDay);
                    var newEnd = targetDate.Add(ev.EndDate.TimeOfDay);

                    var duplicated = new CalendriersAgents.Core.Models.EventTask
                    {
                        IdCalendar = ev.IdCalendar,
                        IdUserAgent = ev.IdUserAgent,
                        IdTeam = ev.IdTeam,
                        IdUserCreator = ev.IdUserCreator,
                        Title = ev.Title,
                        Description = ev.Description,
                        StartDate = newStart,
                        EndDate = newEnd,
                        Duration = ev.Duration,
                        IdPredefinedTask = ev.IdPredefinedTask
                    };

                    _context.EventTasks.Add(duplicated);
                }
            }

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<bool> ConfirmerTachesGroupeSemaineAsync(DateTime startDate, string groupName)
        {
            var endDate = startDate.AddDays(7);

            var events = await _context.EventTasks
                .Include(e => e.IdTeamNavigation)
                .Where(e =>
                    e.StartDate >= startDate &&
                    e.StartDate < endDate &&
                    e.IdTeamNavigation.TeamName == groupName)
                .ToListAsync();

            if (!events.Any())
                return false;

            foreach (var e in events)
                e.Confirmed = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<LogChangeDto>> GetLogChangesByCalendarAsync(int IdCalendar)
        {
            var logs = await _context.LogChanges
                .Where(log => log.IdCalendar == IdCalendar)
                .Select(log => new LogChangeDto
                {
                    IdLogChange = log.IdLogChange,
                    IdEventTaskLog = log.IdEventTaskLog,
                    DateTimeChange = log.DateTimeChange,
                    IdCalendar = log.IdCalendar,
                    Title = log.Title,
                    IdUserAgent = log.IdUserAgent,
                    IdUserCreator = log.IdUserCreator,
                    UserNameCreator = log.UserNameCreator,
                    UserNameAgent = log.UserNameAgent,
                    StarTime = log.StarTime,
                    EndTime = log.EndTime,
                    IdTeam = log.IdTeam,
                    TeamName = log.TeamName,
                    StatusModified = log.StatusModified,
                    StatusDeleted = log.StatusDeleted
                })
                .ToListAsync();

            return logs;
        }

        //Pour .ICS
        public async Task<List<EventTaskDto>> GetEventsForUserAsync(int IdUser)
        {
            return await _context.EventTasks
                .Where(e => e.IdUserAgent == IdUser)
                .Select(e => new EventTaskDto
                {
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Title = e.Title
                })
                .ToListAsync();
        }

    }
}
