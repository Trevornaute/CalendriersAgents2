using CalendriersAgents.API.Services.EventTask;
using CalendriersAgents.API.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;


namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("ics")]
    [Authorize(Roles = "manager,admin,agent")]
    public class CalendarExportController : ControllerBase
    {
        private readonly IEventTaskService _eventService;
        private readonly IUserService _userService;

        public CalendarExportController(IEventTaskService eventService, IUserService userService)
        {
            _eventService = eventService;
            _userService = userService;
        }

        [HttpGet("{token}")]
        public async Task<IActionResult> GetCalendarByToken(string token)
        {
            var user = await _userService.GetUserByCalendarTokenAsync(token);
            if (user == null)
                return NotFound("Utilisateur introuvable ou token invalide.");

            var events = await _eventService.GetEventsForUserAsync(user.IdUser);

            var calendar = new StringBuilder();
            calendar.AppendLine("BEGIN:VCALENDAR");
            calendar.AppendLine("VERSION:2.0");
            calendar.AppendLine("PRODID:-//CalendriersAgents//FR");

            foreach (var ev in events)
            {
                calendar.AppendLine("BEGIN:VEVENT");
                calendar.AppendLine($"UID:{Guid.NewGuid()}");
                calendar.AppendLine($"DTSTAMP:{ev.StartDate:yyyyMMddTHHmmssZ}");
                calendar.AppendLine($"DTSTART:{ev.StartDate:yyyyMMddTHHmmssZ}");
                calendar.AppendLine($"DTEND:{ev.EndDate:yyyyMMddTHHmmssZ}");
                calendar.AppendLine($"SUMMARY:{ev.Title}");
                calendar.AppendLine("END:VEVENT");
            }

            calendar.AppendLine("END:VCALENDAR");

            return File(Encoding.UTF8.GetBytes(calendar.ToString()), "text/calendar", "planning.ics");
        }
    }
}