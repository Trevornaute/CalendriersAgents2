using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> AuthenticateAsync(LoginModelDto loginModel);
        Task ChangePasswordAsync(int IdUser, ChangePasswordDto changePasswordDto);
        Task<bool> UpdateFcmTokenAsync(int idUser, string token);//pour ajout/update de fcmbaseToken 

    }

}
