using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CalendriersAgents.API.Services.Ics;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("ics")]                 // → /ics/{token}
    [AllowAnonymous]               // lien public (pas de JWT requis)
    public class IcsController : ControllerBase
    {
        private readonly IIcsService _icsService;

        public IcsController(IIcsService icsService)
        {
            _icsService = icsService;
        }

        /// <summary>
        /// Retourne un calendrier ICS pour l'utilisateur identifié par le token.
        /// Exemple: GET /ics/01234567-89ab-cdef-0123-456789abcdef
        /// </summary>
        [HttpGet("{token:guid}.ics")]
        [Produces("text/calendar")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetByToken(Guid token)
        {
            var ics = await _icsService.GenerateIcsAsync(token);
            if (ics is null)
                return NotFound("Invalid calendar token.");

            // Nom de fichier sympa (facultatif) ; sinon mets "calendar.ics"
            var fileName = "calendar.ics";

            Response.Headers["Cache-Control"] = "no-cache";
            return File(Encoding.UTF8.GetBytes(ics),
                        "text/calendar; charset=utf-8",
                        fileName);
        }
    }
}
