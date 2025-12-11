namespace NotificationSystem
{
    public interface INotifier
    {
        string DisplayNotification(string messageContent, MessageType messageType);
    }
}
