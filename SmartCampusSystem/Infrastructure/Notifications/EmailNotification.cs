namespace SmartCampusSystem.Infrastructure.Notifications;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Factory Pattern — ConcreteProduct: E-posta bildirim implementasyonu.
///
/// Tasarım Kararı:
///   - INotification interface'ini uygular; NotificationFactory tarafından üretilir.
///   - Doğrudan new EmailNotification() kullanılmaz; fabrika üzerinden erişilir.
///   - Gerçek sistemde bu sınıf bir SMTP istemcisini sarmalayacaktır;
///     demo'da konsola formatlı çıktı verilir.
///   - Infrastructure katmanında bulunur çünkü gerçek dış servis (SMTP) bağımlılığı buradadır.
/// </summary>
public class EmailNotification : INotification
{
    public string NotificationType => "EMAIL";
    private readonly AppLogger _logger = AppLogger.Instance;

    /// <summary>
    /// E-posta kanalı üzerinden bildirim gönderir.
    /// </summary>
    public void Send(string recipient, string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"    📧 [E-POSTA] ─────────────────────────────────");
        Console.WriteLine($"       Alıcı  : {recipient}");
        Console.WriteLine($"       Mesaj  : {message}");
        Console.ResetColor();

        _logger.Log($"[EMAIL] Gönderildi → {recipient} | {Truncate(message, 60)}");
    }

    private static string Truncate(string s, int maxLen) =>
        s.Length <= maxLen ? s : s[..maxLen] + "...";
}
