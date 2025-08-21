using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class TeamDto
    {
        public int IdTeam { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
