using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class EventTaskDto
    {

        public int IdEventTask { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
        public int Duration { get; set; }

        public int? IdUserAgent { get; set; }

        public int? IdUserCreator { get; set; }

        public int? IdTeam { get; set; }

        public int IdCalendar { get; set; }
        public int? IdPredefinedTask { get; set; }

        // Optionnel : Pour afficher les noms dans la vue
        public string AgentUsername { get; set; } = string.Empty;

        public string CreatorUsername { get; set; } = string.Empty;

        public string TeamName { get; set; } = string.Empty;
        public bool Confirmed { get; set; } = false;
    }
}
