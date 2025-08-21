using CalendriersAgents.API.Services.CalendarStat;
using CalendriersAgents.Share.DTOs;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]

    public class CalendarStatController : ControllerBase
    {
        private readonly ICalendarStatService _calendarStatService;

        public CalendarStatController(ICalendarStatService calendarStatService)
        {
            _calendarStatService = calendarStatService;
        }

        // Obtenir les statistiques des tâches prédéfinies
        [HttpPost("predefined-tasks-stats")]
        public async Task<ActionResult<List<CalendarStatResultDto>>> GetPredefinedTaskStatsAsync([FromBody] CalendarStatFilterDto filter)
        {
            var stats = await _calendarStatService.GetPredefinedTasksStatsAsync(filter);
            return Ok(stats);
        }

        // Exporter les statistiques au format Excel
        [HttpGet("export")]
        //[AllowAnonymous]
        public async Task<IActionResult> ExportPredefinedTaskStatsToExcel(
            [FromQuery] int teamId,
            [FromQuery] int taskId,
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            var filter = new CalendarStatFilterDto
            {
                IdTeam = teamId,
                IdPredefinedTask = taskId,
                StartDate = start,
                EndDate = end
            };

            var stats = await _calendarStatService.GetPredefinedTasksStatsAsync(filter);
            var holidays = await _calendarStatService.GetPublicHolidaysBetweenAsync(
                DateOnly.FromDateTime(start), DateOnly.FromDateTime(end));

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Statistiques");

            worksheet.Cell(1, 1).Value = "Groupe";
            worksheet.Cell(1, 2).Value = "Période";
            worksheet.Cell(1, 3).Value = "Agent";
            worksheet.Cell(1, 4).Value = "Tâche";
            worksheet.Cell(1, 5).Value = "Semaine";
            worksheet.Cell(1, 6).Value = "Week-end";
            worksheet.Cell(1, 7).Value = "Jour férié";

            int row = 2;
            foreach (var stat in stats)
            {
                worksheet.Cell(row, 1).Value = stat.TeamName;
                worksheet.Cell(row, 2).Value = $"{start:dd/MM/yyyy} - {end:dd/MM/yyyy}";
                worksheet.Cell(row, 3).Value = stat.Username;
                worksheet.Cell(row, 4).Value = stat.TaskTitle;
                worksheet.Cell(row, 5).Value = stat.WeekdayCount;
                worksheet.Cell(row, 6).Value = stat.WeekendCount;
                worksheet.Cell(row, 7).Value = stat.HolidayCount;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Statistiques_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }


    }
}
