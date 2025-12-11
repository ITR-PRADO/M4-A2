namespace NotificationSystem
{
    public class EmailMessageFactory : MessageFactory
    {
        public override IMessage CreateMessage()
        {
            return new EmailMessage();
        }
    }
}
