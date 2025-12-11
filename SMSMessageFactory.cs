namespace NotificationSystem
{
    public class SMSMessageFactory : MessageFactory
    {
        public override IMessage CreateMessage()
        {
            return new SMSMessage();
        }
    }
}
