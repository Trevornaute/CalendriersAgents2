using CalendriersAgents.Share.DTOs;
using DocumentFormat.OpenXml.Drawing;

namespace CalendriersAgents.API.Services.Team
{
    public interface ITeamService
    {
        Task<List<TeamDto>> GetAllTeamsAsync();
        Task<List<TeamDto>> GetMyTeamsAsync(int userId);
        Task AddTeamAsync(TeamDto teamDto, int? userId, string? role);
        Task<bool> UpdateTeamAsync(int IdTeam, TeamDto teamDto);
        Task<bool> EnableOrDisableTeamAsync(int IdTeam);
        Task<bool> DeleteTeamAsync(int IdTeam);
    }
}
