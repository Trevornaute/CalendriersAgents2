using Blazored.LocalStorage;
using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;


namespace CalendriersAgents.Web.Services.User
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<UserRoleTeamDto>> GetAllUsersAsync()
        {
            var response = await _httpClient.GetAsync("user");
            //var response = await _httpClient.GetAsync("api/user");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API GetAllUsersAsync : {error}");
            }

            var users = await response.Content.ReadFromJsonAsync<List<UserRoleTeamDto>>();
            return users ?? new List<UserRoleTeamDto>();

        }
        public async Task<List<TeamDto>> GetAllTeamsAsync()
        {
            var response = await _httpClient.GetAsync("team");
            //var response = await _httpClient.GetAsync("api/team");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API GetAllTeamsAsync : {error}");
            }

            var teams = await response.Content.ReadFromJsonAsync<List<TeamDto>>();
            return teams ?? new List<TeamDto>();
        }
        public async Task<List<TeamDto>> GetMyTeamsAsync()
        {
            var response = await _httpClient.GetAsync("team/myTeam");
            //var response = await _httpClient.GetAsync("api/team/myTeam");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API GetMyTeamsAsync : {error}");
            }

            var teams = await response.Content.ReadFromJsonAsync<List<TeamDto>>();
            return teams ?? new List<TeamDto>();
        }

        public async Task UpdateUserAsync(UserDto user)
        {
            var response = await _httpClient.PutAsJsonAsync("user", user);
            //var response = await _httpClient.PutAsJsonAsync("api/user", user);

            if (response.IsSuccessStatusCode)
                return;

            var errorMessage = await response.Content.ReadAsStringAsync();
            throw new Exception(errorMessage);
        }


        public async Task AddUserAsync(UserDto user)
        {
            var response = await _httpClient.PostAsJsonAsync("user", user);
            //var response = await _httpClient.PostAsJsonAsync("api/user", user);
            // Vérifie si la requête a réussi
            if (response.IsSuccessStatusCode)
                return;

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                // Renvoie l'exception UnauthorizedAccessException gérée côté API
                throw new UnauthorizedAccessException("Un manager ne peut pas créer un admin.");
            }

            // Récupère le message d'erreur envoyé par le backend (ex: "Ce Username est déjà utilisé.")
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        public async Task<bool> EnableOrDisableUserAsync(int IdUser)
        {
            var response = await _httpClient.PostAsync($"user/{IdUser}/enableOrDisableUser", null);
            //var response = await _httpClient.PostAsync($"api/user/{IdUser}/enableOrDisableUser", null);
            return response.IsSuccessStatusCode;
        }


        public async Task DeleteUserAsync(int IdUser)
        {
            var response = await _httpClient.DeleteAsync($"user/{IdUser}");
            //var response = await _httpClient.DeleteAsync($"api/user/{IdUser}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API DeleteUserAsync : {error}");
            }
        }
        //concerne les notifications
        public async Task<List<UserDto>> GetMyTeamsUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<UserDto>>("user/myTeamsUsers")
                   ?? new List<UserDto>();
            /*return await _httpClient.GetFromJsonAsync<List<UserDto>>("api/user/myTeamsUsers")
                   ?? new List<UserDto>();*/
        }

    }
}