using CalendriersAgents.Share.DTOs;

namespace CalendriersAgents.API.Services.PredefinedTask
{
    public interface IPredefinedTaskService
    {
        Task<List<PredefinedTaskDto>> GetAllAsync();
        Task<List<PredefinedTaskDto>> GetByUserTeamsPredefinedTasksAsync(int IdUser);
        Task<bool> AddAsync(PredefinedTaskDto taskDto);
        Task<bool> UpdateAsync(int IdPredefinedTask, PredefinedTaskDto predefinedTaskDto);
        Task<bool> DeleteAsync(int IdPredefinedTask);
    }
}
