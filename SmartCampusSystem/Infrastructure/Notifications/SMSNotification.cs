namespace SmartCampusSystem.Infrastructure.Notifications;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Factory Pattern — ConcreteProduct: SMS bildirim implementasyonu.
///
/// Tasarım Kararı:
///   - INotification interface'ini uygular; NotificationFactory tarafından üretilir.
///   - EmailNotification ile değiştirilebilir (Liskov Substitution Principle).
///   - Gerçek sistemde Twilio veya benzeri SMS API sarmalanır.
/// </summary>
public class SMSNotification : INotification
{
    public string NotificationType => "SMS";
    private readonly AppLogger _logger = AppLogger.Instance;

    public void Send(string recipient, string message)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"    📱 [SMS] ────────────────────────────────────");
        Console.WriteLine($"       Alıcı  : {recipient}");
        Console.WriteLine($"       Mesaj  : {message}");
        Console.ResetColor();

        _logger.Log($"[SMS] Gönderildi → {recipient} | {Truncate(message, 60)}");
    }

    private static string Truncate(string s, int maxLen) =>
        s.Length <= maxLen ? s : s[..maxLen] + "...";
}
