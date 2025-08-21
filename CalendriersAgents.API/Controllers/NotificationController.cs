using CalendriersAgents.API.Hubs;
using CalendriersAgents.API.Services.Firebase;
using CalendriersAgents.API.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;


namespace CalendriersAgents.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IFirebaseNotificationService _firebaseService;
        private readonly IUserService _userService;
        public NotificationController(IHubContext<NotificationHub> hubContext, IFirebaseNotificationService firebaseService, IUserService userService)
        {
            _hubContext = hubContext;
            _firebaseService = firebaseService;
            _userService = userService;
        }

        // Envoi à un groupe (SignalR)
        [HttpPost("team/{idTeam}")]
        public async Task<IActionResult> SendToTeam(int idTeam, [FromBody] string message)
        {
            //SignalR
            await _hubContext.Clients.Group($"team-{idTeam}").SendAsync("ReceiveNotification", message);

            // FCM : envoyer aux agents même s’ils ne sont pas connectés
            var tokens = await _userService.GetFcmTokensByTeamAsync(idTeam);

            foreach (var token in tokens)
            {
                if (!string.IsNullOrWhiteSpace(token))
                {
                    await _firebaseService.SendPushNotificationAsync(token, "Notification", message);
                }
            }

            return Ok();
        }


        // Envoi à un utilisateur 
        [HttpPost("user/{idUser}")]
        public async Task<IActionResult> SendToUser(int idUser, [FromBody] string message)
        {
            //SignalR
            await _hubContext.Clients.Group($"user-{idUser}").SendAsync("ReceiveNotification", message);


            //Firebase FCM
            var token = await _userService.GetFcmTokenAsync(idUser);
            if (!string.IsNullOrWhiteSpace(token))
            {
                await _firebaseService.SendPushNotificationAsync(token, "Notification", message);
            }
            return Ok();
        }
    }
}

