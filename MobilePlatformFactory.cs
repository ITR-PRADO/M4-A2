namespace NotificationSystem
{
    public class MobilePlatformFactory : ICrossPlatformFactory
    {
        public INotifier CreateNotifier()
        {
            return new MobileNotifier();
        }
    }
}
