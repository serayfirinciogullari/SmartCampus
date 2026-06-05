namespace SmartCampusSystem.Infrastructure.Notifications;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Factory Pattern — ConcreteProduct: Push bildirim implementasyonu.
///
/// Tasarım Kararı:
///   - INotification interface'ini uygular; NotificationFactory tarafından üretilir.
///   - Gerçek sistemde Firebase Cloud Messaging veya APNs entegrasyonu yapılır.
/// </summary>
public class PushNotification : INotification
{
    public string NotificationType => "PUSH";
    private readonly AppLogger _logger = AppLogger.Instance;

    public void Send(string recipient, string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"    🔔 [PUSH BİLDİRİM] ──────────────────────────");
        Console.WriteLine($"       Alıcı  : {recipient}");
        Console.WriteLine($"       Mesaj  : {message}");
        Console.ResetColor();

        _logger.Log($"[PUSH] Gönderildi → {recipient} | {Truncate(message, 60)}");
    }

    private static string Truncate(string s, int maxLen) =>
        s.Length <= maxLen ? s : s[..maxLen] + "...";
}
