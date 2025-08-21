using Blazored.LocalStorage;
using CalendriersAgents.Share.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CalendriersAgents.Web.Services.Team
{
    public class TeamService : ITeamService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;

        public TeamService(HttpClient httpClient, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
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

            var result = await response.Content.ReadFromJsonAsync<List<TeamDto>>();
            return result ?? new List<TeamDto>();
        }

        public async Task<List<TeamDto>> GetMyTeamsAsync()
        {
            //Récupération du token JWT depuis le stockage local 
            var token = await _localStorage.GetItemAsync<string>("authToken");

            //Si aucun token trouvé, on lève une exception pour signaler une absence d'authentification
            if (string.IsNullOrWhiteSpace(token))
                throw new UnauthorizedAccessException("Token JWT manquant.");

            //Ajout du token dans l'en-tête Authorization pour authentifier la requête auprès de l'API
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            //Envoi d'une requête GET vers l'API pour obtenir les groupes (teams) de l'utilisateur connecté
            var response = await _httpClient.GetAsync("team/myTeam");
            //var response = await _httpClient.GetAsync("api/team/myTeam");

            //Si la réponse n'est pas un succès (200 OK), on lit le message d'erreur et on lève une exception
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API GetMyTeamsAsync : {error}");
            }
            //Si tout s’est bien passé, on lit et désérialise la réponse JSON en liste de TeamDto
            var result = await response.Content.ReadFromJsonAsync<List<TeamDto>>();
            return result ?? new List<TeamDto>();
        }
        public async Task AddTeamAsync(TeamDto team)
        {
            
            var response = await _httpClient.PostAsJsonAsync("team", team);
            //var response = await _httpClient.PostAsJsonAsync("api/team", team);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de l'ajout du groupe : {error}");
            }
        }


        public async Task UpdateTeamAsync(TeamDto team)
        {

            var response = await _httpClient.PutAsJsonAsync($"team/{team.IdTeam}", team);
            //var response = await _httpClient.PutAsJsonAsync($"api/team/{team.IdTeam}", team);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de la mise à jour du groupe : {error}");
            }
        }

        public async Task<bool> EnableOrDisableTeamAsync(int IdTeam)
        {
            var response = await _httpClient.PostAsync($"team/{IdTeam}/enableOrDisableTeam", null);
            //var response = await _httpClient.PostAsync($"api/team/{IdTeam}/enableOrDisableTeam", null);
            return response.IsSuccessStatusCode;
        }
        public async Task DeleteTeamAsync(int IdTeam)
        {

            var response = await _httpClient.DeleteAsync($"team/{IdTeam}");
            //var response = await _httpClient.DeleteAsync($"api/team/{IdTeam}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de la suppression du groupe : {error}");
            }
        }
    }
}
