namespace NotificationSystem
{
    public class SMSMessage : IMessage
    {
        public string Send()
        {
            return "Sending SMS Message.";
        }
    }
}
