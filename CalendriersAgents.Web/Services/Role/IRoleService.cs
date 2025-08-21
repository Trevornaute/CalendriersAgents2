using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services.Role
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllRolesAsync();
    }
}
