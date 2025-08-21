using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class CalendarWeekCalendarEventDtoOld
    {
        public DateTime StartDate { get; set; }          // Lundi de la semaine
        public List<EventTaskDto> Events { get; set; } = new(); // Tous les événements de cette semaine
    }

}
