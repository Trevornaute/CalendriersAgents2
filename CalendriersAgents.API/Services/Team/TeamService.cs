using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CalendriersAgents.API.Services.Team
{
    public class TeamService(DBCalendrierAgentContext context) : ITeamService
    {
        private readonly DBCalendrierAgentContext _context = context;

        public async Task<List<TeamDto>> GetAllTeamsAsync()
        {
            var teams = await _context.Teams
                .OrderBy(t => t.TeamName) // Tri alphabétique
                .Select(t => new TeamDto
                {
                    IdTeam = t.IdTeam,
                    TeamName = t.TeamName,
                    IsActive = t.IsActive
                })
                .ToListAsync();

            if (teams == null || !teams.Any())
                throw new Exception("Aucune équipe trouvée.");

            return teams;
        }

        public async Task<List<TeamDto>> GetMyTeamsAsync(int IdUser)
        {
            var myTeams = await _context.UserTeams
                .Where(ut => ut.IdUser == IdUser && ut.IdTeamNavigation.IsActive == true)
                .Include(ut => ut.IdTeamNavigation)
                .OrderBy(ut => ut.IdTeamNavigation.TeamName) // Tri alphabétique
                .Select(ut => new TeamDto
                {
                    IdTeam = ut.IdTeam,
                    TeamName = ut.IdTeamNavigation.TeamName
                })
                .ToListAsync();

            if (myTeams == null || !myTeams.Any())
                throw new Exception("Aucune équipe associée à cet utilisateur.");

            return myTeams;
        }

        public async Task AddTeamAsync(TeamDto teamDto, int? IdUser, string? role)
        {
            if (string.IsNullOrWhiteSpace(teamDto.TeamName))
                throw new Exception("Le nom de l'équipe ne peut pas être vide.");

            await _context.Teams.AnyAsync(t => t.TeamName == teamDto.TeamName);

            var team = new CalendriersAgents.Core.Models.Team { TeamName = teamDto.TeamName };
            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            if (role == "manager" && IdUser.HasValue)
            {
                _context.UserTeams.Add(new UserTeam
                {
                    IdUser = IdUser.Value,
                    IdTeam = team.IdTeam
                });

                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> UpdateTeamAsync(int IdTeam, TeamDto teamDto)
        {
            var team = await _context.Teams.FindAsync(IdTeam);
            if (team == null)
                throw new Exception("L'équipe à modifier est introuvable.");

            team.TeamName = teamDto.TeamName;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EnableOrDisableTeamAsync(int IdTeam)
        {
            var team = await _context.Teams.FindAsync(IdTeam);
            if (team == null)
                return false; // Groupe introuvable, retourne false
            if (team.IsActive == true)
                team.IsActive = false;
            else
                team.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTeamAsync(int IdTeam)
        {
            var team = await _context.Teams.FindAsync(IdTeam);
            if (team is null)
                throw new Exception("L'équipe à supprimer est introuvable.");

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
