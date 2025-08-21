using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.MAUI.Services.Role
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllRolesAsync();
    }
}
