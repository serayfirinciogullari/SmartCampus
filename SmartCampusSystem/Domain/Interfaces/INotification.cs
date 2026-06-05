namespace SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Tüm bildirim kanallarının uyması gereken kontrat.
///
/// Tasarım Kararı:
///   - Open/Closed Principle: EmailNotification, SMSNotification, PushNotification bu interface'i
///     uygular. Yeni bir kanal (örn. WhatsAppNotification) eklemek mevcut kodu değiştirmez.
///   - NotificationFactory bu interface üzerinden çalışır; somut sınıfları bilmez.
///   - Liskov Substitution Principle: Her implementation Send() metodunu tam anlamıyla yerine getirir.
/// </summary>
public interface INotification
{
    /// <summary>Bildirim kanalının adı ("EMAIL", "SMS", "PUSH").</summary>
    string NotificationType { get; }

    /// <summary>
    /// Belirtilen alıcıya mesajı gönderir.
    /// Gerçek sistemde bu metot gerçek API çağrısı yapar; demo'da konsola yazar.
    /// </summary>
    /// <param name="recipient">Alıcı adresi (e-posta, telefon numarası vb.)</param>
    /// <param name="message">Gönderilecek mesaj metni.</param>
    void Send(string recipient, string message);
}
