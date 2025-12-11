namespace NotificationSystem
{
    public class WebPlatformFactory : ICrossPlatformFactory
    {
        public INotifier CreateNotifier()
        {
            return new WebNotifier();
        }
    }
}
