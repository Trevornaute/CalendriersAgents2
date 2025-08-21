namespace CalendriersAgents.API.Services.Firebase
{
    public interface IFirebaseNotificationService
    {
          Task<string> SendPushNotificationAsync(string token, string title, string body);
        
    }
}
