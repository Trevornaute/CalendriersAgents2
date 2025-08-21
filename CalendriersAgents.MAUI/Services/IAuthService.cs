using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.MAUI.Services
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginModelDto loginModel);
        Task LogoutAsync();
        Task<AuthenticatedUserDto?> GetCurrentUserAsync();
    }
}
