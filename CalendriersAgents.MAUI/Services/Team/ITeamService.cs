using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.MAUI.Services.Team
{
    public interface ITeamService
    {
        Task<List<TeamDto>> GetAllTeamsAsync();
        Task<List<TeamDto>> GetMyTeamsAsync();

        Task AddTeamAsync(TeamDto team);
        Task UpdateTeamAsync(TeamDto team);
        Task<bool> EnableOrDisableTeamAsync(int IdTeam);
        Task DeleteTeamAsync(int IdTeam);
    }
}
