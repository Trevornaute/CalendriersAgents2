using System.Threading.Tasks;

namespace CalendriersAgents.API.Services.Ics
{
    public interface IIcsService
    {
        /// <summary>
        /// Génère le contenu ICS pour l’utilisateur identifié par son token.
        /// </summary>
        /// <param name="calendarToken">Token unique stocké dans la table users (calendar_access_token).</param>
        /// <returns>Chaîne ICS (text/calendar) ou null si pas trouvé.</returns>
        Task<string?> GenerateIcsAsync(Guid calendarToken);
    }
}
