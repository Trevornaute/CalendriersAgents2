using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class CalendarDayDto
    {
        public DateTime Date { get; set; }
        public string Name => Date.ToString("dddd"); // Lundi, Mardi...
    }
}
