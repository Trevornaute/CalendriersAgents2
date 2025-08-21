using BCrypt.Net;

using CalendriersAgents.Core.Data;
using CalendriersAgents.Share.DTOs;
using Microsoft.EntityFrameworkCore;
using CalendriersAgents.API.Services.Jwt;


namespace CalendriersAgents.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly DBCalendrierAgentContext _context;
        private readonly IJwtService _jwtService;
        public AuthService(DBCalendrierAgentContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto?> AuthenticateAsync(LoginModelDto loginModel)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.IdRoleNavigation)
                    //.FirstOrDefaultAsync(u => u.UserName == loginModel.UserName);
                    .FirstOrDefaultAsync(u => u.UserName.ToLower() == loginModel.UserName.ToLower()); //insensible à la casse

                // Vérifie si l'utilisateur existe
                if (user == null)
                    return null;

                // Vérifie le mot de passe
                var passwordOk = BCrypt.Net.BCrypt.Verify(loginModel.Password, user.Password);
                if (!passwordOk)
                    throw new UnauthorizedAccessException("Mot de passe incorrect.");

                //  Vérifie si le compte est désactivé
                if (!user.IsActive)
                    throw new UnauthorizedAccessException("Ce compte est désactivé.");


                var token = _jwtService.GenerateToken(user);

                return new AuthResponseDto
                {
                    Token = token,
                    User = new AuthenticatedUserDto
                    {
                        IdUser = user.IdUser,
                        UserName = user.UserName,
                        Role = user.IdRoleNavigation.RoleName,
                        ResetPassword = user.ResetPassword,
                        IsActive = user.IsActive,
                        CalendarAccessToken = user.CalendarAccessToken
                    }
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw; // On relaisse ces erreurs telles quelles
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur d'accès à la base de données : " + ex.Message);
            }
        }

        public async Task ChangePasswordAsync(int IdUser, ChangePasswordDto changePasswordDto)
        {
            // Vérifier que les deux nouveaux mots de passe correspondent
            if (changePasswordDto.NewPassword != changePasswordDto.ConfirmPassword)
                throw new ArgumentException("Les mots de passe ne correspondent pas.");

            // Rechercher l'utilisateur
            var user = await _context.Users.FindAsync(IdUser);
            if (user == null)
                throw new KeyNotFoundException("Utilisateur introuvable.");

            // Hasher et sauvegarder le nouveau mot de passe
            user.Password = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            user.ResetPassword = false;

            await _context.SaveChangesAsync();
        }
        //ajout/update champ fcmbase
        public async Task<bool> UpdateFcmTokenAsync(int idUser, string token)
        {
            var user = await _context.Users.FindAsync(idUser);
            if (user == null)
                return false;

            user.FcmToken = token;
            await _context.SaveChangesAsync();
            return true;
        }


    }

}
