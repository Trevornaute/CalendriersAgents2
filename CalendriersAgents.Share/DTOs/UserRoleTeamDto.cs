using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class UserRoleTeamDto
    {
        public int IdUser { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public bool ResetPassword { get; set; } = false;

        public int IdRole { get; set; } // accepte les valeurs nullables
        public bool IsActive { get; set; } = true;

        public required string Role { get; set; }
        public required string CalendarAccessToken { get; set; }

        public required List<string> TeamName { get; set; }
    }
}
