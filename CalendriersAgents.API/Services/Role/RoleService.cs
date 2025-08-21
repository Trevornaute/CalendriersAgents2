using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using Microsoft.EntityFrameworkCore;
using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.Role
{
    public class RoleService : IRoleService
    {
        private readonly DBCalendrierAgentContext _context;

        public RoleService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<CalendriersAgents.Core.Models.Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<CalendriersAgents.Core.Models.Role?> GetRoleByIdAsync(int IdRole)
        {
            return await _context.Roles.FindAsync(IdRole);
        }
    }
}
