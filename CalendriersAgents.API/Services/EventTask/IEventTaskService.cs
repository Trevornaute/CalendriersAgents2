using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.EventTask
{
    public interface IEventTaskService
    {
        Task<bool> AddAsync(EventTaskDto eventTaskDto, int userIdCreator);
        Task<bool> UpdateAsync(EventTaskDto eventTaskDto, int userIdCreator);
        Task<bool> DeleteAsync(int IdEventTask, int userIdCreator);
        //pour les logs des tâches
        Task<List<LogChangeDto>> GetLogChangesByCalendarAsync(int IdCalendar);
        Task<(bool Success, string? Message)> DuplicateEventsAsync(DuplicateEventDto duplicateEventDto);
        //Pour confirmer les tâches de la semaine pour un groupe
        Task<bool> ConfirmerTachesGroupeSemaineAsync(DateTime startDate, string groupName);
        Task<List<EventTaskDto>> GetEventsForUserAsync(int IdUser); //pour .ICS
    }
}
