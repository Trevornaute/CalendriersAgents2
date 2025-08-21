using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalendriersAgents.Share.DTOs
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public AuthResponseDto? Data { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
