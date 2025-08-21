using CalendriersAgents.API.Services.EventTask;
using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class EventTaskController : ControllerBase
    {
        private readonly IEventTaskService _eventTaskService;

        public EventTaskController(IEventTaskService eventTaskService)
        {
            _eventTaskService = eventTaskService;
        }

        // Ajouter un événement
        [HttpPost]
        public async Task<IActionResult> AddEventTask([FromBody] EventTaskDto eventTaskDto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Utilisateur non identifié.");

            var success = await _eventTaskService.AddAsync(eventTaskDto, userId);
            return success ? Ok() : BadRequest("Créateur non valide ou erreur d’enregistrement.");
        }

        // Modifier un événement
        [HttpPut]
        public async Task<IActionResult> UpdateEvent([FromBody] EventTaskDto eventTaskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Utilisateur non identifié.");

            var success = await _eventTaskService.UpdateAsync(eventTaskDto, userId);
            return success ? NoContent() : BadRequest("Échec de la modification.");
        }

        // Supprimer un événement
        [HttpDelete("{IdEventTask}")]
        public async Task<IActionResult> DeleteEvent(int IdEventTask)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Utilisateur non identifié.");

            var success = await _eventTaskService.DeleteAsync(IdEventTask, userId);
            return success ? NoContent() : NotFound();
        }

        // Dupliquer des événements
        [HttpPost("duplicateEvent")]
        public async Task<IActionResult> DuplicateEvents([FromBody] DuplicateEventDto duplicateEventDto)
        {
            var (success, message) = await _eventTaskService.DuplicateEventsAsync(duplicateEventDto);
            return success ? Ok("Événements dupliqués avec succès.") : BadRequest(message);
        }

        [HttpPost("confirmerTachesGroupeSemaine")]
        public async Task<IActionResult> ConfirmerGroupeSemaine([FromBody] ConfirmWeekGroupEventTask confirmDto)
        {
            var success = await _eventTaskService.ConfirmerTachesGroupeSemaineAsync(confirmDto.StartDate, confirmDto.GroupName);
            return success ? NoContent() : NotFound();
        }

        [HttpGet("logs/{idCalendar}")]
        public async Task<ActionResult<List<LogChangeDto>>> GetLogsByCalendar(int IdCalendar)
        {
            var logs = await _eventTaskService.GetLogChangesByCalendarAsync(IdCalendar);



            return Ok(logs);
        }

    }
}
