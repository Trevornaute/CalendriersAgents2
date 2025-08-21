using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class CalendarDto
    {
        public int IdCalendar { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Year { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? HasPublicHolidays { get; set; }
    }
}
