using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginModelDto loginModel);
        Task LogoutAsync();
        Task<AuthenticatedUserDto?> GetCurrentUserAsync();
        Task<string?> ChangePassword(int idUser, string newPassword, string confirmPassword);
        Task SendFcmTokenAsync(int idUser, string fcmToken);

    }
}
