using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CalendriersAgents.API.Services.PredefinedTask
{
    public class PredefinedTaskService : IPredefinedTaskService
    {
        private readonly DBCalendrierAgentContext _context;

        public PredefinedTaskService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<PredefinedTaskDto>> GetAllAsync()
        {
            try 
            {
                return await _context.PredefinedTasks
                    .Include(t => t.IdTeamNavigation)
                    .Select(t => new PredefinedTaskDto
                    {
                        IdPredefinedTask = t.IdPredefinedTask,
                        Title = t.Title,
                        Description = t.Description,
                        StartTime = t.StartTime,
                        EndTime = t.EndTime,
                        Duration = t.Duration,
                        Color = t.Color,
                        IdTeam = t.IdTeam,
                        TeamName = t.IdTeamNavigation.TeamName
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la récupération des tâches prédéfinies : " + ex.Message, ex);
            }
        }

        public async Task<List<PredefinedTaskDto>> GetByUserTeamsPredefinedTasksAsync(int IdUser)
        {
            try 
            {
                // Récupère les IDs des équipes associées à l'utilisateur
                var teamIds = await _context.UserTeams
                    .Where(ut => ut.IdUser == IdUser)
                    .Select(ut => ut.IdTeam)
                    .ToListAsync();
                // Si l'utilisateur n'appartient à aucun groupe, retourne une liste vide
                if (!teamIds.Any())
                    return [];
                // Récupère les tâches associées aux groupes de l'utilisateur
                return await _context.PredefinedTasks
                    .Where(t => teamIds.Contains(t.IdTeam))
                    .Include(t => t.IdTeamNavigation)
                    .Select(t => new PredefinedTaskDto
                    {
                        IdPredefinedTask = t.IdPredefinedTask,
                        Title = t.Title,
                        Description = t.Description,
                        StartTime = t.StartTime,
                        EndTime = t.EndTime,
                        Duration = t.Duration,
                        Color = t.Color,
                        IdTeam = t.IdTeam,
                        TeamName = t.IdTeamNavigation.TeamName
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de la récupération des tâches liées aux groupes de l'utilisateur : " + ex.Message, ex);
            }
        }

        public async Task<bool> AddAsync(PredefinedTaskDto IdPredefinedTaskDto)
        {
            try 
            {
                var entity = new CalendriersAgents.Core.Models.PredefinedTask
                {
                    Title = IdPredefinedTaskDto.Title,
                    Description = IdPredefinedTaskDto.Description,
                    StartTime = IdPredefinedTaskDto.StartTime,
                    EndTime = IdPredefinedTaskDto.EndTime,
                    Duration = IdPredefinedTaskDto.Duration,
                    Color = IdPredefinedTaskDto.Color,
                    IdTeam = IdPredefinedTaskDto.IdTeam
                };

                _context.PredefinedTasks.Add(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'ajout d'une tâche prédéfinie : " + ex.Message, ex);
            }
        }

        public async Task<bool> UpdateAsync(int IdPredefinedTask, PredefinedTaskDto predefinedTaskDto)
        {
            try
            {
                var entity = await _context.PredefinedTasks.FindAsync(IdPredefinedTask);
                if (entity == null)
                    return false;

                entity.Title = predefinedTaskDto.Title;
                entity.Description = predefinedTaskDto.Description;
                entity.StartTime = predefinedTaskDto.StartTime;
                entity.EndTime = predefinedTaskDto.EndTime;
                entity.Duration = predefinedTaskDto.Duration;
                entity.Color = predefinedTaskDto.Color;
                entity.IdTeam = predefinedTaskDto.IdTeam;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la mise à jour de la tâche prédéfinie (ID: {IdPredefinedTask}) : {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAsync(int IdPredefinedTask)
        {
            try 
            {
                var entity = await _context.PredefinedTasks.FindAsync(IdPredefinedTask);
                if (entity == null)
                    return false;

                _context.PredefinedTasks.Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la suppression de la tâche prédéfinie (ID: {IdPredefinedTask}) : {ex.Message}", ex);
            }
        }
    }
}
