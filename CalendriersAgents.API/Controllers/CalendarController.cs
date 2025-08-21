using CalendriersAgents.API.Services.Calendar;
using CalendriersAgents.Share.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class CalendarController : ControllerBase
    {
        private readonly ICalendarService _calendarService;

        public CalendarController(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        // GET: Tous les calendriers avec HasPublicHolidays
        [HttpGet]
        public async Task<ActionResult<List<CalendarDto>>> GetAllCalendars()
        {
            var calendars = await _calendarService.GetAllCalendarsAsync();
            return Ok(calendars);
        }

        // GET: Un calendrier par ID
        [HttpGet("{IdCalendar}")]
        public async Task<ActionResult<CalendarDto>> GetCalendarById(int IdCalendar)
        {
            var calendar = await _calendarService.GetCalendarByIdAsync(IdCalendar);
            return calendar is null ? NotFound() : Ok(calendar);
        }

        // POST: Ajouter un calendrier
        [HttpPost]
        public async Task<IActionResult> CreateCalendar([FromBody] CalendarDto calendarDto)
        {
            var IdCalendar = await _calendarService.CreateCalendarAsync(calendarDto);
            return IdCalendar is null
                ? Conflict($"Un calendrier pour l’année {calendarDto.Year} existe déjà.")
                : Ok(IdCalendar);
        }

        // PUT: Modifier un calendrier
        [HttpPut("{IdCalendar}")]
        public async Task<IActionResult> UpdateCalendar(int IdCalendar, [FromBody] CalendarDto calendarDto)
        {
            var success = await _calendarService.UpdateCalendarAsync(IdCalendar, calendarDto);
            return success ? Ok() : NotFound();
        }

        // GET semaine de planning pour l'utilisateur connecté
        [HttpGet("week")]
        public async Task<ActionResult<PlanningWeekDto>> GetWeek([FromQuery] DateTime start)
        {
            if (start.DayOfWeek != DayOfWeek.Monday)
                return BadRequest("La date de début doit être un lundi.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var week = await _calendarService.GetWeekAsync(start, userId);
            return week is null ? NotFound("Aucun calendrier ou événements trouvés.") : Ok(week);
        }

        // GET ou création par année
        [HttpGet("by-year/{year}")]
        public async Task<ActionResult<int>> GetOrCreateCalendarIdByYear(int year)
        {
            var id = await _calendarService.GetOrCreateCalendarIdByYearAsync(year);
            return Ok(id);
        }

        // GET jour de planning pour l'utilisateur connecté
        [HttpGet("day")]
        public async Task<ActionResult<PlanningDayDto>> GetDay([FromQuery] DateTime start)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized();

            var day = await _calendarService.GetDayAsync(start, userId);
            return day is null ? NotFound("Aucun calendrier ou événements trouvés.") : Ok(day);
        }
    }
}
