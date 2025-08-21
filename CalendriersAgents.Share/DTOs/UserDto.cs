using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class UserDto
    {
        public int IdUser { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool ResetPassword { get; set; }
        public int IdRole { get; set; }
        public bool IsActive { get; set; } = true;
        public string CalendarAccessToken { get; set; } = string.Empty;
        public string FcmToken { get; set; } = string.Empty;
        public List<int> SelectedIdTeam { get; set; } = new();
    }
}