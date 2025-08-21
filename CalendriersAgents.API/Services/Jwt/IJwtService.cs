using CalendriersAgents.Core.Models;
using DocumentFormat.OpenXml.Spreadsheet;

namespace CalendriersAgents.API.Services.Jwt
{
    public interface IJwtService
    {
        string GenerateToken(CalendriersAgents.Core.Models.User user);
    }
}
