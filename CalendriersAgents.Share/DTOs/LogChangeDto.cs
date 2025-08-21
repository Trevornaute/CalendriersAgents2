using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class LogChangeDto
    {
        public int IdLogChange { get; set; }
        public int IdEventTaskLog { get; set; }
        public DateTime DateTimeChange { get; set; }
        public int IdCalendar { get; set; }
        public string Title { get; set; } = string.Empty;
        public int IdUserAgent { get; set; }
        public int IdUserCreator { get; set; }
        public string UserNameCreator { get; set; } = string.Empty;
        public string UserNameAgent { get; set; } = string.Empty;
        public DateTime StarTime { get; set; }
        public DateTime EndTime { get; set; }
        public int IdTeam { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public bool StatusModified { get; set; }
        public bool StatusDeleted { get; set; } 
    }
}
