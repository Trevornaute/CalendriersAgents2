using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class ConfirmWeekGroupEventTask
    {
        public DateTime StartDate { get; set; }
        public string GroupName { get; set; } = string.Empty;
    }
}
