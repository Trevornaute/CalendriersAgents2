using CalendriersAgents.Share.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CalendriersAgents.Web.Services.PublicHoliday
{
    public class PublicHolidayService : IPublicHolidayService
    {
        private readonly HttpClient _http;

        public PublicHolidayService(HttpClient http)
        {
            _http = http;
        }

        public async Task GeneratePublicHolidaysAsync(int IdCalendar)
        {
            await _http.PostAsync($"publicHoliday/generate/{IdCalendar}", null);
            //await _http.PostAsync($"api/publicHoliday/generate/{IdCalendar}", null);
        }

        public async Task<List<PublicHolidayDto>> GetPublicHolidaysAsync(int IdCalendar)
        {
            var result = await _http.GetFromJsonAsync<List<PublicHolidayDto>>($"PublicHoliday/IdCalendar?IdCalendar={IdCalendar}");
            //var result = await _http.GetFromJsonAsync<List<PublicHolidayDto>>($"api/PublicHoliday/IdCalendar?IdCalendar={IdCalendar}");
            return result ?? new List<PublicHolidayDto>(); // Retourne une liste vide si le résultat est null
        }
        
    }
}
