using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Share.DTOs
{
    public class PlanningWeekDto
    {
        public int IdCalendar { get; set; }
        public DateTime StartDate { get; set; }
        public List<CalendarDayDto> Days { get; set; } = new();
        public List<AgentPlanningDto> Agents { get; set; } = new();
        public List<EventTaskDto> Events { get; set; } = new();
    }
}
