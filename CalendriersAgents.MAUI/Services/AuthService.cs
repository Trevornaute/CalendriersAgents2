using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace CalendriersAgents.MAUI.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly CustomAuthStateProvider _authProvider;

        public AuthService(HttpClient httpClient, CustomAuthStateProvider authProvider)
        {
            _httpClient = httpClient;
            _authProvider = authProvider;
        }

        public async Task<LoginResultDto> LoginAsync(LoginModelDto loginModel)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginModel);

                if (!response.IsSuccessStatusCode)
                {
                    var errorObj = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                    var errorMessage = errorObj?["message"] ?? "Échec de la connexion.";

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

                // Enregistrer token et utilisateur dans les préférences
                Preferences.Set("authToken", authResult.Token);
                var userJson = JsonSerializer.Serialize(authResult.User);
                Preferences.Set("authUser", userJson);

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
                    ErrorMessage = $"Erreur réseau ou serveur : {ex.Message}"
                };
            }
        }

        public async Task LogoutAsync()
        {
            Preferences.Remove("authToken");
            Preferences.Remove("authUser");
            await _authProvider.NotifyUserLogout();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public Task<AuthenticatedUserDto?> GetCurrentUserAsync()
        {
            if (!Preferences.ContainsKey("authUserJson"))
                return Task.FromResult<AuthenticatedUserDto?>(null);

            var userJson = Preferences.Get("authUserJson", null);
            if (string.IsNullOrWhiteSpace(userJson))
                return Task.FromResult<AuthenticatedUserDto?>(null);

            try
            {
                var user = JsonSerializer.Deserialize<AuthenticatedUserDto>(userJson);
                return Task.FromResult<AuthenticatedUserDto?>(user);
            }
            catch
            {
                return Task.FromResult<AuthenticatedUserDto?>(null);
            }
        }

    }
}
