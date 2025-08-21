using CalendriersAgents.API.Services.PublicHoliday;
using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class PublicHolidayController : ControllerBase
    {
        private readonly IPublicHolidayService _publicHolidayService;

        public PublicHolidayController(IPublicHolidayService publicHolidayService)
        {
            _publicHolidayService = publicHolidayService;
        }

        //Liste des jours fériés pour un calendrier donné
        [HttpGet("IdCalendar")]
        public async Task<ActionResult<List<PublicHolidayDto>>> GetPublicHolidays(int IdCalendar)
        {
            var holidays = await _publicHolidayService.GetPublicHolidaysAsync(IdCalendar);
            return Ok(holidays);
        }

        //Générer automatiquement les jours fériés pour la Belgique
        [HttpPost("generate/{IdCalendar}")]
        public async Task<IActionResult> GenerateBelgianHolidays(int IdCalendar)
        {
            var success = await _publicHolidayService.GenerateBelgianHolidaysAsync(IdCalendar);
            if (!success)
                return NotFound("Calendrier introuvable.");

            return Ok();
        }
    }
}