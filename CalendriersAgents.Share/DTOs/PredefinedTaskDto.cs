using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class PredefinedTaskDto
    {
        public int IdPredefinedTask { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Duration { get; set; }
        public string Color { get; set; } = "#cccccc";
        public int IdTeam { get; set; }
        public string TeamName { get; set; } = string.Empty;
    }
   
}
