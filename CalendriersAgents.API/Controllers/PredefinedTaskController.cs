using CalendriersAgents.API.Services.PredefinedTask;
using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class PredefinedTaskController : ControllerBase
    {
        private readonly IPredefinedTaskService _taskService;

        public PredefinedTaskController(IPredefinedTaskService taskService)
        {
            _taskService = taskService;
        }

        // GET : toutes les tâches prédéfinies
        [HttpGet]
        public async Task<ActionResult<List<PredefinedTaskDto>>> GetAllPredefinedTasks()
        {
            try 
            {
                var tasks = await _taskService.GetAllAsync();
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la récupération des tâches prédéfinies : {ex.Message}");
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddPredefinedTask(PredefinedTaskDto predefinedTaskDto)
        {
            try
            {
                var success = await _taskService.AddAsync(predefinedTaskDto);
                return success ? Ok() : BadRequest("Impossible d’ajouter la tâche prédéfinie.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de l'ajout de la tâche prédéfinie : {ex.Message}");
            }
        }

        // modifier une tâche
        [HttpPut("{IdPredefinedTask}")]
        public async Task<IActionResult> Update(int IdPredefinedTask, PredefinedTaskDto predefinedTaskDto)
        {
            try
            {
                var success = await _taskService.UpdateAsync(IdPredefinedTask, predefinedTaskDto);
                return success ? Ok() : NotFound("Tâche prédéfinie introuvable.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la mise à jour de la tâche : {ex.Message}");
            }
        }

        // DELETE : supprimer une tâche
        [HttpDelete("{IdPredefinedTask}")]
        public async Task<IActionResult> Delete(int IdPredefinedTask)
        {
            try
            {
                var success = await _taskService.DeleteAsync(IdPredefinedTask);
                return success ? Ok() : NotFound("Tâche prédéfinie introuvable.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la suppression de la tâche : {ex.Message}");
            }
        }

        // GET : les tâches prédéfinies de mes équipes (statistique et PredefinedTask)
        [HttpGet("myTeam")]
        public async Task<ActionResult<List<PredefinedTaskDto>>> GetMyTeamsPredefinedTasks()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var tasks = await _taskService.GetByUserTeamsPredefinedTasksAsync(userId);
            return Ok(tasks);
        }
    }
}
