namespace NotificationSystem
{
    public class WebNotifier : INotifier
    {
        public string DisplayNotification(string messageContent, MessageType messageType)
        {
            MessageFactory factory;
            if (messageType == MessageType.Email)
            {
                factory = new EmailMessageFactory();
            }
            else
            {
                factory = new SMSMessageFactory();
            }
            IMessage message = factory.CreateMessage();
            return $"Web Notification: {messageContent} - {message.Send()}";
        }
    }
}
