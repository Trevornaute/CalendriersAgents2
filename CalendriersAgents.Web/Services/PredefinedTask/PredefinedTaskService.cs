using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Json;

namespace CalendriersAgents.Web.Services.PredefinedTask
{
    public class PredefinedTaskService : IPredefinedTaskService
    {
        private readonly HttpClient _http;

        public PredefinedTaskService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<PredefinedTaskDto>> GetAllPredefinedTasksAsync()
        {
            try
            {
                var response = await _http.GetAsync("predefinedTask");
                //var response = await _http.GetAsync("api/predefinedTask");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur API GetAllPredefinedTasksAsync : {error}");
                }

                var result = await response.Content.ReadFromJsonAsync<List<PredefinedTaskDto>>();
                return result ?? new List<PredefinedTaskDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération des tâches prédéfinies : {ex.Message}", ex);
            }
        }
        //pour les statistiques et predefined tasks de l'équipe
        public async Task<List<PredefinedTaskDto>> GetMyTeamsPredefinedTasksAsync()
        {
            try
            {
                var response = await _http.GetAsync("predefinedTask/myTeam");
                //var response = await _http.GetAsync("api/predefinedTask/myTeam");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur API GetMyTeamsPredefinedTasksAsync : {error}");
                }

                var result = await response.Content.ReadFromJsonAsync<List<PredefinedTaskDto>>();
                return result ?? new List<PredefinedTaskDto>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération des tâches prédéfinies : {ex.Message}", ex);
            }
        }



        /*public async Task<List<TeamDto>> GetMyTeamsAsync()
        {
            var result = await _http.GetFromJsonAsync<List<TeamDto>>("api/team/myTeam");
            return result ?? new List<TeamDto>();
        }*/
        public async Task AddPredefinedTaskAsync(PredefinedTaskDto predefinedTaskDto)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("predefinedTask", predefinedTaskDto);
                //var response = await _http.PostAsJsonAsync("api/predefinedTask", predefinedTaskDto);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur API AddAsync : {error}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'ajout de la tâche prédéfinie : {ex.Message}", ex);
            }
        }

        public async Task UpdateAsync(PredefinedTaskDto predefinedTaskDto)
        {
            try
            {
                var response = await _http.PutAsJsonAsync(
                    $"predefinedTask/{predefinedTaskDto.IdPredefinedTask}",
                    predefinedTaskDto);
                /*var response = await _http.PutAsJsonAsync(
                    $"api/predefinedTask/{predefinedTaskDto.IdPredefinedTask}",
                    predefinedTaskDto);*/

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur API UpdateAsync : {error}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la mise à jour de la tâche : {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(int IdTask)
        {
            try
    {
        var response = await _http.DeleteAsync($"PredefinedTask/{IdTask}");
        //var response = await _http.DeleteAsync($"api/PredefinedTask/{IdTask}");

                if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Erreur API DeleteAsync : {error}");
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Erreur lors de la suppression de la tâche : {ex.Message}", ex);
    }
        }
    }
}
