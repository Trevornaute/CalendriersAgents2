using BCrypt.Net;
using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace CalendriersAgents.API.Services.User
{
    public class UserService : IUserService
    {
        private readonly DBCalendrierAgentContext _context;

        public UserService(DBCalendrierAgentContext context)
        {
            _context = context;
        }

        public async Task<List<UserRoleTeamDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.IdRoleNavigation)
                .Include(u => u.UserTeams)
                    .ThenInclude(ut => ut.IdTeamNavigation)
                .OrderBy(u => u.FirstName) // Tri par nom
                .ThenBy(u => u.LastName) // Puis par prénom
                .Select(u => new UserRoleTeamDto
                {
                    IdUser = u.IdUser,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Password = u.Password,
                    ResetPassword = u.ResetPassword,
                    IdRole = u.IdRole ?? 0,
                    Role = u.IdRoleNavigation.RoleName,
                    IsActive = u.IsActive,
                    CalendarAccessToken = u.CalendarAccessToken,
                    TeamName = u.UserTeams.Select(ut => ut.IdTeamNavigation.TeamName).ToList()
                })
                .ToListAsync();
            if (users == null || !users.Any())
                throw new Exception("Aucun utilisateur trouvé.");
            return users;
        }

        public async Task AddUserAsync(UserDto userDto, ClaimsPrincipal currentUser)
        {
            var userRoleClaim = currentUser.FindFirst(ClaimTypes.Role)?.Value;

            if (userRoleClaim != "admin")
            {
                var role = await _context.Roles.FindAsync(userDto.IdRole);
                if (role != null && role.RoleName == "Admin")
                    throw new UnauthorizedAccessException("Un manager ne peut pas créer un admin.");
            }

            if (await _context.Users.AnyAsync(u => u.UserName == userDto.UserName))
                throw new Exception("Ce nom d'utilisateur est déjà utilisé.");

            var user = new CalendriersAgents.Core.Models.User
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                UserName = userDto.UserName.ToLower(),
                Email = userDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword("New12345"),
                ResetPassword = true, //pour qu'il soit demandé de changer son mot de passe à la première connexion
                IdRole = userDto.IdRole,
                IsActive = userDto.IsActive,
                CalendarAccessToken = Guid.NewGuid().ToString() //génération du GUID pour lien ICS
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (userDto.SelectedIdTeam != null && userDto.SelectedIdTeam.Any())
            {
                var teams = userDto.SelectedIdTeam
                    .Select(teamId => new UserTeam { IdUser = user.IdUser, IdTeam = teamId })
                    .ToList();
                _context.UserTeams.AddRange(teams);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateUserAsync(UserDto userDto)
        {
            var user = await _context.Users
                .Include(u => u.UserTeams)
                .FirstOrDefaultAsync(u => u.IdUser == userDto.IdUser);
            if (user == null)
                throw new ArgumentException("Utilisateur introuvable.");


            // Vérifie que le UserName est unique
            var usernameExists = await _context.Users
                .AnyAsync(u => u.UserName == userDto.UserName && u.IdUser != userDto.IdUser);

            if (usernameExists)
                throw new ArgumentException("Ce nom d'utilisateur est déjà utilisé par un autre utilisateur.");

            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.UserName = userDto.UserName;
            user.Email = userDto.Email;
            user.IdRole = userDto.IdRole;
            user.IsActive = userDto.IsActive;
            // CalendarAccessToken: NE PAS écraser si vide
            if (!string.IsNullOrWhiteSpace(userDto.CalendarAccessToken))
                user.CalendarAccessToken = userDto.CalendarAccessToken.Trim();

            if (userDto.ResetPassword && !string.IsNullOrWhiteSpace(userDto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(userDto.Password);
                user.ResetPassword = true;
            }

            var existingTeamIds = user.UserTeams.Select(ut => ut.IdTeam).ToList();
            var toRemove = user.UserTeams.Where(ut => !userDto.SelectedIdTeam.Contains(ut.IdTeam)).ToList();
            var toAdd = userDto.SelectedIdTeam
                .Where(id => !existingTeamIds.Contains(id))
                .Select(id => new UserTeam { IdUser = user.IdUser, IdTeam = id }).ToList();

            _context.UserTeams.RemoveRange(toRemove);
            _context.UserTeams.AddRange(toAdd);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EnableOrDisableUserAsync(int IdUser)
        {
            var user = await _context.Users.FindAsync(IdUser);
            if (user == null)
                return false; // Utilisateur introuvable, retourne false
            if (user.IsActive == true)
                user.IsActive = false;
            else
                user.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteUserAsync(int IdUser)
        {
            var user = await _context.Users.FindAsync(IdUser);
            if (user is null)
                throw new Exception("Utilisateur introuvable.");
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        //pour les notification (prend les groupes de l'utilisateur connecté)
        public async Task<List<int>> GetUserTeamIdsAsync(int userId)
        {
            return await _context.UserTeams
                .Where(ut => ut.IdUser == userId)
                .Select(ut => ut.IdTeam)
                .ToListAsync();
        }

        //pour les notification (prend les utilisateurs des groupes de l'utilisateur connecté
        public async Task<List<UserDto>> GetUsersOfMyTeamsAsync(int idUser)
        {
            var teamIds = await _context.UserTeams
                .Where(ut => ut.IdUser == idUser)
                .Select(ut => ut.IdTeam)
                .ToListAsync();

            var users = await _context.UserTeams
                .Where(ut => teamIds.Contains(ut.IdTeam))
                .Select(ut => ut.IdUserNavigation)
                .Where(u => u.IdRoleNavigation.RoleName == "agent")
                .Distinct()
                .ToListAsync();

            return users.Select(u => new UserDto
            {
                IdUser = u.IdUser,
                FirstName = u.FirstName,
                LastName = u.LastName,
                UserName = u.UserName
            }).ToList();
        }
        //Notification FireBase
        public async Task<string?> GetFcmTokenAsync(int idUser)
        {
            return await _context.Users
                .Where(u => u.IdUser == idUser)
                .Select(u => u.FcmToken)
                .FirstOrDefaultAsync();
        }

        //Notification fireBase
        public async Task<bool> SaveFcmTokenAsync(int idUser, string token)
        {
            var user = await _context.Users.FindAsync(idUser);
            if (user == null) return false;

            user.FcmToken = token;
            await _context.SaveChangesAsync();
            return true;
        }
        //Notification firebase pour team
        public async Task<List<string>> GetFcmTokensByTeamAsync(int idTeam)
        {
            return await _context.UserTeams
                .Where(ut => ut.IdTeam == idTeam && ut.IdUserNavigation.IsActive && ut.IdUserNavigation.FcmToken != null)
                .Select(ut => ut.IdUserNavigation.FcmToken!)
                .Distinct()
                .ToListAsync();
        }      
            //pour .ICS
            public async Task<CalendriersAgents.Core.Models.User?> GetUserByCalendarTokenAsync(string token)
            {
                return await _context.Users
                    .FirstOrDefaultAsync(u => u.CalendarAccessToken == token && u.IsActive);
            }
    }
}
