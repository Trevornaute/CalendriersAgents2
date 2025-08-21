using CalendriersAgents.API.Services.Role;
using CalendriersAgents.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // GET: api/Role
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalendriersAgents.Core.Models.Role>>> GetRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        // GET: api/Role/5
        [HttpGet("{IdRole}")]
        public async Task<ActionResult<CalendriersAgents.Core.Models.Role>> GetRole(int IdRole)
        {
            var role = await _roleService.GetRoleByIdAsync(IdRole);
            if (role == null)
                return NotFound();

            return Ok(role);
        }
    }
}
