using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text;


namespace CalendriersAgents.API.Services.Ics
{
    public class IcsService : IIcsService
    {
        private readonly DBCalendrierAgentContext _context;

        public IcsService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<string?> GenerateIcsAsync(Guid calendarToken)
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.CalendarAccessToken == calendarToken.ToString());

            if (user == null)
                return null;

            var events = await _context.EventTasks
                .AsNoTracking()
                .Where(e => e.IdUserAgent == user.IdUser)
                .OrderBy(e => e.StartDate)
                .ToListAsync();

            return BuildIcs(user.UserName ?? $"user-{user.IdUser}", events);
        }

        private static string BuildIcs(string calendarName, IEnumerable<CalendriersAgents.Core.Models.EventTask> events)
        {
            var sb = new StringBuilder();
            sb.AppendLine("BEGIN:VCALENDAR");
            sb.AppendLine("PRODID:-//CalendriersAgents//ICS 1.0//FR");
            sb.AppendLine("VERSION:2.0");
            sb.AppendLine("CALSCALE:GREGORIAN");
            sb.AppendLine("METHOD:PUBLISH");
            sb.AppendLine($"X-WR-CALNAME:{Escape(calendarName)}");

            foreach (var ev in events)
            {
                var dtStamp = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'");
                var dtStart = ev.StartDate.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'");
                var dtEnd = ev.EndDate.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'");
                var uid = $"evt-{ev.IdEventTask}@calagent.online";

                sb.AppendLine("BEGIN:VEVENT");
                sb.AppendLine($"UID:{uid}");
                sb.AppendLine($"DTSTAMP:{dtStamp}");
                sb.AppendLine($"DTSTART:{dtStart}");
                sb.AppendLine($"DTEND:{dtEnd}");
                sb.AppendLine($"SUMMARY:{Escape(ev.Title)}");
                if (!string.IsNullOrWhiteSpace(ev.Description))
                    sb.AppendLine($"DESCRIPTION:{Escape(ev.Description)}");
                sb.AppendLine("END:VEVENT");
            }

            sb.AppendLine("END:VCALENDAR");
            return sb.ToString();
        }

        private static string Escape(string s) =>
            s.Replace(@"\", @"\\")
             .Replace(";", @"\;")
             .Replace(",", @"\,")
             .Replace("\n", "\\n")
             .Replace("\r", "");
    }
}
