using CalendriersAgents.Share.DTOs;
using System.Security.Claims;

namespace CalendriersAgents.API.Services.User
{
    public interface IUserService
    {
        Task<List<UserRoleTeamDto>> GetAllUsersAsync();
        Task AddUserAsync(UserDto userDto, ClaimsPrincipal currentUser);
        Task UpdateUserAsync(UserDto userDto);
        Task<bool> EnableOrDisableUserAsync(int IdUser);
        Task DeleteUserAsync(int IdUser);
        Task<List<int>> GetUserTeamIdsAsync(int userId); //pour les notifications, prend les groupes de utilisateur concernés
        Task<List<UserDto>> GetUsersOfMyTeamsAsync(int idUser); //pour les notifications, prend les utilisateurs des groupes concernés 
        Task<string?> GetFcmTokenAsync(int idUser);//notification fireBase
        Task<bool> SaveFcmTokenAsync(int idUser, string token);//notification fireBase user
        Task<List<string>> GetFcmTokensByTeamAsync(int idTeam);//notification firebase Team
        Task<CalendriersAgents.Core.Models.User?> GetUserByCalendarTokenAsync(string token); //pour .ICS



    }
}
