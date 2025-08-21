using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.Role
{
    public interface IRoleService
    {
        Task<List<CalendriersAgents.Core.Models.Role>> GetAllRolesAsync();
        Task<CalendriersAgents.Core.Models.Role?> GetRoleByIdAsync(int IdRole);
    }
}
