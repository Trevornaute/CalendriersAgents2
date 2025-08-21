using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class CalendarStatFilterDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int IdTeam { get; set; }
        public int? IdPredefinedTask { get; set; }
    }
    public class CalendarStatResultDto
    {
        public string TeamName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string TaskTitle { get; set; } = string.Empty;
        public List<DateTime> WeekDates { get; set; } = new();
        public List<DateTime> WeekendDates { get; set; } = new();
        public List<DateTime> HolidayDates { get; set; } = new();

        public int WeekdayCount => WeekDates.Count;
        public int WeekendCount => WeekendDates.Count;
        public int HolidayCount => HolidayDates.Count;

    }

}
