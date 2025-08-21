using CalendriersAgents.Share.DTOs;
using static System.Net.WebRequestMethods;

namespace CalendriersAgents.Web.Services.EventTask
{
        public interface IEventTaskService
        {
            Task AddCalendarsEventsAsync(EventTaskDto eventTaskDto);
            Task UpdateEventAsync(EventTaskDto eventTaskDto);
            Task DeleteEventAsync(int IdEventTask);
            //pour afficher les log
            Task<List<LogChangeDto>> GetLogChangesByCalendarAsync(int idCalendar);
            Task DuplicateEventsAsync(int userId, string teamName, DateTime sourceDate, List<DateTime> targetDates);

            //pour confirmer les tâches de la semaine
            Task<bool> ConfirmerTachesGroupeSemaineAsync(DateTime weekStart, string groupName);
    }
}
