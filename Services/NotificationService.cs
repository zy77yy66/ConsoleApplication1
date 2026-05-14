using System;

namespace OnlineStores.Services
{
    public static class NotificationService
    {
        public static void SendNotification(string message)
        {
            Console.WriteLine("Notification: " + message);
        }
    }
}