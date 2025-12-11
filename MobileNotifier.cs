namespace NotificationSystem
{
    public class MobileNotifier : INotifier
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
            return $"Mobile Notification: {messageContent} - {message.Send()}";
        }
    }
}
