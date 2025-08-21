using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services.User
{
    public interface IUserService
    {
        Task<List<UserRoleTeamDto>> GetAllUsersAsync();
        Task<List<TeamDto>> GetAllTeamsAsync();
        Task<List<TeamDto>> GetMyTeamsAsync();
        Task<List<UserDto>> GetMyTeamsUsersAsync();


        Task UpdateUserAsync(UserDto user);
        Task AddUserAsync(UserDto user);
        Task<bool> EnableOrDisableUserAsync(int IdUser);
        Task DeleteUserAsync(int IdUser);
    }
}
