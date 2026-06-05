namespace SmartCampusSystem.Application.Services;

using SmartCampusSystem.Domain.Factory;
using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Application Layer: Bildirim gönderme iş akışını orkestre eder.
///
/// Tasarım Kararı:
///   - Single Responsibility: Yalnızca "doğru kanaldan bildirim gönder" sorumluluğu burada.
///   - Dependency Inversion: IUserObserver ve INotification üzerinden çalışır; somut
///     sınıfları bilmez.
///   - NotificationFactory delegasyonu: Hangi bildirim nesnesinin üretileceğine fabrika
///     karar verir; bu servis karar almaz, orkestre eder.
///   - Hata yönetimi: Desteklenmeyen kanal olduğunda exception yakalanır ve loglanır;
///     diğer kullanıcılar etkilenmez.
/// </summary>
public class NotificationService
{
    private readonly AppLogger _logger = AppLogger.Instance;

    /// <summary>
    /// Tüm abone kullanıcılara, tercih ettikleri kanal üzerinden bildirim gönderir.
    ///
    /// Akış:
    ///   Observer güncellendikten sonra bu metot çağrılır.
    ///   Her subscriber için NotificationFactory uygun kanalı üretir ve Send() çağrılır.
    /// </summary>
    public void SendToSubscribers(
        IReadOnlyList<IUserObserver> subscribers,
        IAnnouncement announcement)
    {
        _logger.Log(
            $"[NOTIFICATION SERVICE] {subscribers.Count} kullanıcıya bildirim gönderimi başlatılıyor.");

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\n  ┌── NotificationFactory: Kanallar Üretiliyor ve Bildirimler Gönderiliyor ──");
        Console.ResetColor();

        foreach (var subscriber in subscribers)
        {
            try
            {
                // NotificationFactory: subscriber'ın tercih ettiği kanala göre nesne üretir.
                // Bu satırda new EmailNotification() / new SMSNotification() yazılmaz;
                // fabrika soyutlaması sayesinde kanal bağımsızlığı sağlanır.
                var notification = NotificationFactory.Create(subscriber.NotificationChannel);
                var message      = BuildMessage(subscriber, announcement);
                var recipient    = ResolveRecipient(subscriber);

                notification.Send(recipient, message);
            }
            catch (ArgumentException ex)
            {
                _logger.Log(
                    $"[HATA] {subscriber.Name} için bildirim gönderilemedi: {ex.Message}");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"    ✗ {subscriber.Name}: {ex.Message}");
                Console.ResetColor();
            }
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  └── Bildirim gönderimi tamamlandı.");
        Console.ResetColor();
    }

    // ── Özel Yardımcılar ──────────────────────────────────────────────────────

    /// <summary>Kullanıcıya ve duyuruya özgü bildirim metnini oluşturur.</summary>
    private static string BuildMessage(IUserObserver user, IAnnouncement announcement) =>
        $"Merhaba {user.Name}, yeni bir duyuru: " +
        $"[{announcement.Type}] {announcement.Title}. " +
        $"{announcement.Content}";

    /// <summary>
    /// Gerçek sistemde kanal tipine göre e-posta/telefon numarası döndürülür.
    /// Demo amaçlı kullanıcı adı kullanılıyor.
    /// </summary>
    private static string ResolveRecipient(IUserObserver user) => user.Name;
}
