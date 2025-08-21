using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class PlanningDayDto
    {
        public int IdCalendar { get; set; }
        public DateTime StartDate { get; set; }
        public List<CalendarDayDto> Day { get; set; } = new();
        public List<AgentPlanningDto> Agents { get; set; } = new();
        public List<EventTaskDto> Events { get; set; } = new();
    }
}
