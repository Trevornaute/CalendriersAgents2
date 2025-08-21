using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CalendriersAgents.API.Services.Team;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class TeamController(ITeamService teamService) : ControllerBase
    {
        private readonly ITeamService _teamService = teamService;

        [HttpGet]
        public async Task<ActionResult<List<TeamDto>>> GetAllTeams()
        { 
            try
            {
                var teams = await _teamService.GetAllTeamsAsync();
                return Ok(teams);
            }
            catch (Exception ex)
            {
            return BadRequest(ex.Message);
            }
        }

        [HttpGet("myTeam")]
        
        public async Task<ActionResult<IEnumerable<TeamDto>>> GetMyTeams()
        {
            var IdUser = GetIdUser();
            if (IdUser == null) return Unauthorized();

            try
            {
                var teams = await _teamService.GetMyTeamsAsync(IdUser.Value);
                return Ok(teams);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddTeam([FromBody] TeamDto teamDto)
        {
            var IdUser = GetIdUser();
            var IdRole = GetIdRole();
            try
            {
                await _teamService.AddTeamAsync(teamDto, IdUser, IdRole);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{IdTeam}")]
        public async Task<IActionResult> UpdateTeam(int IdTeam, [FromBody] TeamDto teamDto)
        { 
            try
            {
                var success = await _teamService.UpdateTeamAsync(IdTeam, teamDto);
                return success? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{IdTeam}/enableOrDisableTeam")]
        public async Task<IActionResult> EnableOrDisableTeamAsync(int IdTeam)
        {
            var success = await _teamService.EnableOrDisableTeamAsync(IdTeam);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{IdTeam}")]
        public async Task<IActionResult> DeleteTeam(int IdTeam) 
        {
            try
            {
                var success = await _teamService.DeleteTeamAsync(IdTeam);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private int? GetIdUser()
        {
            // Cherche la revendication (claim) contenant l'identifiant de l'utilisateur
            Claim? userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            // Vérifie si la revendication existe et contient une valeur
            if (userIdClaim != null && !string.IsNullOrWhiteSpace(userIdClaim.Value))
            {
                // Essaie de convertir la valeur du claim en entier
                if (int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId; // Retourne l'ID si la conversion a réussi
                }
            }

            // Si le claim est absent ou invalide, retourne null
            return null;

        }

        private string? GetIdRole()
        {
            // Cherche la revendication (claim) de type "Role" dans le token JWT
            var roleClaim = User.FindFirst(ClaimTypes.Role);

            // Si cette revendication existe, retourne sa valeur (ex: "admin", "manager", etc.)
            // Sinon, retourne null
            if (roleClaim != null)
            {
                return roleClaim.Value;
            }

            return null;
        }



    }

}
