using CalendriersAgents.Share.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Maui.Storage;

namespace CalendriersAgents.MAUI.Services.Team
{
    public class TeamService : ITeamService
    {
        private readonly HttpClient _httpClient;

        public TeamService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<TeamDto>> GetAllTeamsAsync()
        {
            var response = await _httpClient.GetAsync("api/team");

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
            var token = Preferences.Get("authToken", string.Empty);

            if (string.IsNullOrWhiteSpace(token))
                throw new UnauthorizedAccessException("Token JWT manquant.");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/team/myTeam");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur API GetMyTeamsAsync : {error}");
            }

            var result = await response.Content.ReadFromJsonAsync<List<TeamDto>>();
            return result ?? new List<TeamDto>();
        }

        public async Task AddTeamAsync(TeamDto team)
        {
            var response = await _httpClient.PostAsJsonAsync("api/team", team);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de l'ajout du groupe : {error}");
            }
        }

        public async Task UpdateTeamAsync(TeamDto team)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/team/{team.IdTeam}", team);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de la mise à jour du groupe : {error}");
            }
        }

        public async Task<bool> EnableOrDisableTeamAsync(int IdTeam)
        {
            var response = await _httpClient.PostAsync($"api/teams/{IdTeam}/enableOrDisableTeam", null);
            return response.IsSuccessStatusCode;
        }

        public async Task DeleteTeamAsync(int IdTeam)
        {
            var response = await _httpClient.DeleteAsync($"api/team/{IdTeam}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de la suppression du groupe : {error}");
            }
        }
    }
}
