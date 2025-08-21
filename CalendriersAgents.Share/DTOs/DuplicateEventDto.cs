using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class DuplicateEventDto
    {
        public int IdUser { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public DateTime SourceDate { get; set; }
        public List<DateTime> TargetDates { get; set; } = new();
    }
}
