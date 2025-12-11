using System;

namespace NotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Factory Method Pattern Demo ---");
            MessageFactory emailFactory = new EmailMessageFactory();
            IMessage emailMessage = emailFactory.CreateMessage();
            Console.WriteLine(emailMessage.Send());

            MessageFactory smsFactory = new SMSMessageFactory();
            IMessage smsMessage = smsFactory.CreateMessage();
            Console.WriteLine(smsMessage.Send());

            Console.WriteLine("\n--- Abstract Factory Pattern Demo ---");
            ICrossPlatformFactory webFactory = new WebPlatformFactory();
            INotifier webNotifier = webFactory.CreateNotifier();
            Console.WriteLine(webNotifier.DisplayNotification("Hello from Web!", MessageType.Email));
            Console.WriteLine(webNotifier.DisplayNotification("Urgent SMS for Web!", MessageType.SMS));

            ICrossPlatformFactory mobileFactory = new MobilePlatformFactory();
            INotifier mobileNotifier = mobileFactory.CreateNotifier();
            Console.WriteLine(mobileNotifier.DisplayNotification("Hello from Mobile!", MessageType.Email));
            Console.WriteLine(mobileNotifier.DisplayNotification("Urgent SMS for Mobile!", MessageType.SMS));

            Console.ReadKey();
        }
    }
}
