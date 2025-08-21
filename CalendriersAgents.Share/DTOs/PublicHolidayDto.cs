using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class PublicHolidayDto
    {
        public int? IdPublicHoliday { get; set; } // null pour les nouveaux
        public required DateOnly HolidayDate { get; set; }
        public required string HolidayName { get; set; }
        public bool IsWeekEnd { get; set; } 
        public bool IsWorkingDay { get; set; } 
        public int IdCalendar { get; set; }
        
    }
}
