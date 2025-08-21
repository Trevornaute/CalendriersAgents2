using CalendriersAgents.Share.DTOs;
using System.Net.Http.Json;

namespace CalendriersAgents.Web.Services.Role
{
    public class RoleService : IRoleService
    {
        private readonly HttpClient _http;

        public RoleService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            var response = await _http.GetAsync("role");
            //var response = await _http.GetAsync("api/role");
            if (response.IsSuccessStatusCode)
            {
                var roles = await response.Content.ReadFromJsonAsync<List<RoleDto>>();
                return roles ?? new List<RoleDto>();
            }

            return new List<RoleDto>();
        }
    }
}
