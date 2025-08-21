namespace CalendriersAgents.Web.Services
{
    public interface INotificationService
    {
        Task StartNotificationAsync();
        event Action<string> OnNotificationReceived;
    }
}
