using Blazored.LocalStorage;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace CalendriersAgents.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly CustomAuthStateProvider _authProvider;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage, CustomAuthStateProvider authProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authProvider = authProvider;
        }

        public async Task<LoginResultDto> LoginAsync(LoginModelDto loginModel)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("auth/login", loginModel);
                //var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginModel);

                if (!response.IsSuccessStatusCode)
                {

                    // Lire le message d'erreur retourné par l'API
                    var error = await response.Content.ReadFromJsonAsync<ApiAuthErrorDto>();
                    // Vérifie si l'objet est nul
                    string errorMessage = error?.Message ?? "Erreur inconnue.";

                    return new LoginResultDto
                    {
                        Success = false,
                        ErrorMessage = errorMessage
                    };
                }

                var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (authResult == null)
                {
                    return new LoginResultDto
                    {
                        Success = false,
                        ErrorMessage = "Réponse serveur invalide."
                    };
                }

                await _localStorage.SetItemAsync("authToken", authResult.Token);
                await _localStorage.SetItemAsync("authUser", authResult.User);
                await _authProvider.NotifyUserAuthentication(authResult.Token);

                return new LoginResultDto
                {
                    Success = true,
                    Data = authResult
                };
            }
            catch (Exception ex)
            {
                return new LoginResultDto
                {
                    Success = false,
                    ErrorMessage = $"{ex.Message}"
                };
            }
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("authUser");
            await _authProvider.NotifyUserLogout();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<AuthenticatedUserDto?> GetCurrentUserAsync()
        {
            return await _localStorage.GetItemAsync<AuthenticatedUserDto>("authUser");
        }

        public async Task<string?> ChangePassword(int idUser, string newPassword, string confirmPassword)
        {
            var changePasswordDto = new ChangePasswordDto
            {
                NewPassword = newPassword,
                ConfirmPassword = confirmPassword
            };

            var response = await _httpClient.PutAsJsonAsync($"auth/changePassword/{idUser}", changePasswordDto);
            //var response = await _httpClient.PutAsJsonAsync($"api/auth/changePassword/{idUser}", changePasswordDto);

            if (response.IsSuccessStatusCode)
                return null; // tout s’est bien passé

            // Lire le message d’erreur retourné par l’API
            var error = await response.Content.ReadAsStringAsync();
            return error; // retourne l’erreur lisible (BadRequest ou NotFound)
        }
        //NotificationService fcmbase
        public async Task SendFcmTokenAsync(int idUser, string fcmToken)
        {
            var fcmTokenDto = new FcmTokenDto
            {
                IdUser = idUser,
                Token = fcmToken
            };

            await _httpClient.PostAsJsonAsync("auth/update-fcm-token", fcmTokenDto);
            //await _httpClient.PostAsJsonAsync("api/auth/update-fcm-token", fcmTokenDto);
        }

    }

}
