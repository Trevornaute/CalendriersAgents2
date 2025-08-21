using CalendriersAgents.Share.DTOs;
using static System.Net.WebRequestMethods;

namespace CalendriersAgents.MAUI.Services.EventTask
{
        public interface IEventTaskService
        {
            Task AddCalendarsEventsAsync(EventTaskDto eventTaskDto);
            Task UpdateEventAsync(EventTaskDto eventTaskDto);
            Task DeleteEventAsync(int IdEventTask);
            Task DuplicateEventsAsync(int userId, string teamName, DateTime sourceDate, List<DateTime> targetDates);
    }
}
