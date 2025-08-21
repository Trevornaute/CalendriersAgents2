using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.PublicHoliday
{
    public interface IPublicHolidayService
    {
        Task<List<PublicHolidayDto>> GetPublicHolidaysAsync(int IdCalendar);
        Task<bool> GenerateBelgianHolidaysAsync(int IdCalendar);
    }
}
