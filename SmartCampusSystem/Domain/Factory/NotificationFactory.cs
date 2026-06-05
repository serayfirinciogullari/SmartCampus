namespace SmartCampusSystem.Domain.Factory;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;
using SmartCampusSystem.Infrastructure.Notifications;

/// <summary>
/// Factory Pattern — ConcreteFactory: Bildirim kanalı nesnesi üretici.
///
/// WHY FACTORY PATTERN:
///   1. Hangi bildirim kanalının kullanılacağı çalışma zamanında belirlenir
///      (kullanıcının NotificationChannel tercihine göre).
///   2. NotificationService somut sınıfları (EmailNotification, SMSNotification vb.)
///      bilmek zorunda değildir; yalnızca INotification ile çalışır.
///   3. Yeni bir kanal (WhatsApp, InApp) eklendiğinde yalnızca bu fabrikaya case
///      eklenir; çağıran kod değişmez (Open/Closed Principle).
///
/// Uygulama: Static Factory Method.
/// </summary>
public static class NotificationFactory
{
    private static readonly AppLogger _logger = AppLogger.Instance;

    /// <summary>
    /// Kanal adına göre uygun INotification nesnesi üretir.
    /// Büyük/küçük harf duyarsız karşılaştırma kullanılır.
    /// </summary>
    /// <param name="channel">Kanal adı: "Email", "SMS" veya "Push" (büyük/küçük harf yok sayılır).</param>
    /// <returns>İlgili INotification implementasyonu.</returns>
    /// <exception cref="ArgumentException">Desteklenmeyen kanal girildiğinde fırlatılır.</exception>
    public static INotification Create(string channel)
    {
        _logger.Log($"[NOTIFICATION FACTORY] \"{channel}\" kanalı için bildirim nesnesi üretiliyor.");

        return channel.Trim().ToUpperInvariant() switch
        {
            "EMAIL" => new EmailNotification(),
            "SMS"   => new SMSNotification(),
            "PUSH"  => new PushNotification(),
            _ => throw new ArgumentException(
                $"Desteklenmeyen bildirim kanalı: '{channel}'. " +
                "Geçerli değerler: Email, SMS, Push")
        };
    }
}
