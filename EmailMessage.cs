namespace NotificationSystem
{
    public class EmailMessage : IMessage
    {
        public string Send()
        {
            return "Sending Email Message.";
        }
    }
}
