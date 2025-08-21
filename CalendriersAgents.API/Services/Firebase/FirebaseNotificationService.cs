using CalendriersAgents.API.Services.Firebase;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

public class FirebaseNotificationService : IFirebaseNotificationService
{

    public async Task<string> SendPushNotificationAsync(string token, string title, string body)
    {
        var message = new Message
        {
            Token = token,
            Notification = new Notification
            {
                Title = title,
                Body = body
            }
        };

        try
        {
            var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            Console.WriteLine($"✅ Notification envoyée avec succès : {response}");
            return response;
        }
        catch (FirebaseMessagingException ex)
        {
            Console.WriteLine($"❌ Erreur lors de l'envoi : {ex.Message}");
            return $"Erreur : {ex.Message}";
        }
    }
}
