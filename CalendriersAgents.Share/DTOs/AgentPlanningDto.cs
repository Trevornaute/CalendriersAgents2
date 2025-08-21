using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class AgentPlanningDto
    {
        public int IdUser { get; set; }
        public string UserName { get; set; } = string.Empty;

        // Liste des groupes (teams) auxquels il appartient
        public List<string> Teams { get; set; } = new();
    }
}
