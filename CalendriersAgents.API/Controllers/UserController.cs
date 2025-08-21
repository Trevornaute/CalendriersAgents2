using CalendriersAgents.API.Services.User;
using CalendriersAgents.Core.Data;
using CalendriersAgents.Core.Models;
using CalendriersAgents.Share.DTOs;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "manager,admin,agent")]
    public class UserController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(UserDto userDto)
        {
            try
            {
                await _userService.AddUserAsync(userDto, User);
                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UserDto userDto)
        {
            try
            {
                await _userService.UpdateUserAsync(userDto);
                return NoContent(); // 204 : succès sans contenu
            }
            catch (ArgumentException ex) // Cas spécifique : username déjà utilisé
            {
                return BadRequest(ex.Message); // ex.Message = "Ce nom d'utilisateur est déjà utilisé par un autre utilisateur."
            }
            catch (Exception)
            {
                return BadRequest("Une erreur est survenue lors de la mise à jour de l'utilisateur."); // message générique
            }
        }

        [HttpPost("{IdUser}/enableOrDisableUser")]
        public async Task<IActionResult> EnableOrDisableUserAsync(int IdUser)
        {
            var success = await _userService.EnableOrDisableUserAsync(IdUser);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{IdUser}")]
        public async Task<IActionResult> DeleteUser(int IdUser)
        {
            try
            {
                await _userService.DeleteUserAsync(IdUser);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //pour les notification
        [HttpGet("myTeamsUsers")]
        public async Task<IActionResult> GetUsersOfMyTeams()
        {
            var idUser = GetIdUser();
            if (idUser == null)
                return Unauthorized();

            var users = await _userService.GetUsersOfMyTeamsAsync(idUser.Value);
            return Ok(users);
        }

        private int? GetIdUser()
        {
            // Cherche la revendication (claim) contenant l'identifiant de l'utilisateur
            Claim? userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            // Vérifie si la revendication existe et contient une valeur
            if (userIdClaim != null && !string.IsNullOrWhiteSpace(userIdClaim.Value))
            {
                // Essaie de convertir la valeur du claim en entier
                if (int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId; // Retourne l'ID si la conversion a réussi
                }
            }

            // Si le claim est absent ou invalide, retourne null
            return null;

        }
        //Pour sauvegarder le token dans fcm_token

        [HttpPost("fcm-token")]
        public async Task<IActionResult> SaveFcmToken([FromBody] FcmTokenDto fcmTokenDto)
        {
            var result = await _userService.SaveFcmTokenAsync(fcmTokenDto.IdUser, fcmTokenDto.Token);
            return result ? Ok() : BadRequest();
        }


    }

}