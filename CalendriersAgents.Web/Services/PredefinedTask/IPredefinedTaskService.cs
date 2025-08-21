using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.Web.Services.PredefinedTask
{
    public interface IPredefinedTaskService
    {
        Task<List<PredefinedTaskDto>> GetAllPredefinedTasksAsync();
        Task<List<PredefinedTaskDto>> GetMyTeamsPredefinedTasksAsync();
        //Task<List<TeamDto>> GetAllTeamsAsync();
        //Task<List<TeamDto>> GetMyTeamsAsync();

        Task AddPredefinedTaskAsync(PredefinedTaskDto predefinedTask);
        Task UpdateAsync(PredefinedTaskDto predefinedTask);
        Task DeleteAsync(int IdPredefinedTask);
    }
}
