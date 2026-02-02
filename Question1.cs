using System;
using System.Collections.Generic;

public abstract class Notification
{
    public abstract void Send();
}

public class EmailNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("📧 Sending Email notification");
    }
}

public class SmsNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("📩 Sending SMS notification");
    }
}

public class PushNotification : Notification
{
    public override void Send()
    {
        Console.WriteLine("🔔 Sending Push notification");
    }
}

public static class Question1
{
    public static void Run()
    {
        List<Notification> notifications = new()
        {
            new EmailNotification(),
            new SmsNotification(),
            new PushNotification()
        };

        foreach (var n in notifications)
        {
            n.Send(); 
        }
    }
}
