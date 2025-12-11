namespace NotificationSystem
{
    public interface ICrossPlatformFactory
    {
        INotifier CreateNotifier();
    }
}
