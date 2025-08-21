using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using CalendriersAgents.API.Services.User;
using Microsoft.AspNetCore.Authorization;



namespace CalendriersAgents.API.Hubs
{

    public class NotificationHub : Hub
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationHub(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        // Méthode appelée par le client pour rejoindre un groupe SignalR
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public override async Task OnConnectedAsync()
        {
            var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier); //Récupéle l'id de l'utilisateur connecté à partir du token JWT
            if (userIdClaim != null) //vérifie si l'utilisateur est bien connecté
            {
                var userId = int.Parse(userIdClaim.Value);//extrait l'id de l'utilisateur connecté

                using var scope = _scopeFactory.CreateScope();// crér un scope DI pour récupérer IUserService
                var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

                var teamIds = await userService.GetUserTeamIdsAsync(userId); // Récupère la liste des ID des groupes auxquels appartient l'utilisateur connecté

                foreach (var teamId in teamIds)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"team-{teamId}");// Pour chaque groupe, il ajoute l'utilisateur au groupe SignalR nommé "team-{id}".
                }

                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");// Ajoute l'utilisateur dans un groupe privé individuel nommé "user-{id}", pour pouvoir lui envoyer un message ciblé personnellement.
            }

            await base.OnConnectedAsync();
        }
    }
}
