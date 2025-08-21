using CalendriersAgents.Share.DTOs;
using System.Threading.Tasks;

namespace CalendriersAgents.MAUI.Services.PublicHoliday
{
    public interface IPublicHolidayService
    {
        Task GeneratePublicHolidaysAsync(int IdCalendar);

        Task<List<PublicHolidayDto>> GetPublicHolidaysAsync(int IdCalendar);
    }
}
