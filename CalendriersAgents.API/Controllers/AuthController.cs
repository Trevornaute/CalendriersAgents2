using CalendriersAgents.API.Services;
using CalendriersAgents.Core.Data;
using CalendriersAgents.Share.DTOs;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {

            private readonly IAuthService _authService;

            public AuthController(IAuthService authService)
            {
                _authService = authService;
            }

            [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginModelDto login)

        {
            try { 
            var result = await _authService.AuthenticateAsync(login);

            if (result == null)
                return Unauthorized(new { message = "Nom d'utilisateur ou mot de passe incorrect." });

            return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("changePassword/{IdUser}")]
        public async Task<IActionResult> ChangePassword(int IdUser, [FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                await _authService.ChangePasswordAsync(IdUser, changePasswordDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("update-fcm-token")]
        public async Task<IActionResult> UpdateFcmToken([FromBody] FcmTokenDto fcmTokenDto)
        {
            var success = await _authService.UpdateFcmTokenAsync(fcmTokenDto.IdUser, fcmTokenDto.Token);

            if (!success)
                return NotFound();

            return Ok();
        }

    }
}
