namespace SmartCampusSystem.Application.Services;

using SmartCampusSystem.Domain.Factory;
using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Domain.Observer;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Application Layer: Duyuru iş mantığını orkestre eden servis.
///
/// Tasarım Kararı:
///   - Presentation katmanının tek iletişim noktasıdır; Domain detayları gizlenir.
///   - AnnouncementFactory + AnnouncementPublisher + NotificationService üçlüsünü
///     tek bir use case akışına dönüştürür.
///   - Constructor injection ile bağımlılıklar dışarıdan verilir; test edilebilirlik artar
///     (Dependency Inversion Principle).
///   - Single Responsibility: Yalnızca "duyuru yönetimi iş akışı" sorumluluğu burada.
///
/// SOLID Uyum Özeti:
///   S - Tek sorumluluk: duyuru oluşturma + yayımlama akışı.
///   O - Yeni duyuru tipi eklemek bu sınıfı değiştirmez (Factory sayesinde).
///   D - Somut sınıflara değil, interface'lere ve servislere bağımlı.
/// </summary>
public class AnnouncementService
{
    private readonly AnnouncementPublisher    _publisher;
    private readonly NotificationService      _notificationService;
    private readonly AppLogger                _logger = AppLogger.Instance;
    private readonly List<IAnnouncement>      _history = new();

    public AnnouncementService(
        AnnouncementPublisher publisher,
        NotificationService   notificationService)
    {
        _publisher           = publisher;
        _notificationService = notificationService;
    }

    // ── Abone Yönetimi ────────────────────────────────────────────────────────

    /// <summary>Kullanıcıyı Publisher'a abone eder.</summary>
    public void RegisterUser(IUserObserver user)
    {
        _publisher.Subscribe(user);
    }

    /// <summary>Kullanıcının aboneliğini sonlandırır.</summary>
    public void UnregisterUser(IUserObserver user)
    {
        _publisher.Unsubscribe(user);
    }

    // ── Duyuru Yönetimi ───────────────────────────────────────────────────────

    /// <summary>
    /// Tam duyuru akışını yürütür:
    ///   1. AnnouncementFactory ile duyuru nesnesi üret.
    ///   2. AnnouncementPublisher.Notify() ile Observer'ları bilgilendir.
    ///   3. NotificationService ile tercih edilen kanal üzerinden bildirim gönder.
    ///   4. Duyuruyu geçmişe kaydet.
    /// </summary>
    public IAnnouncement CreateAndPublish(
        AnnouncementType       type,
        AnnouncementParameters parameters)
    {
        _logger.Log($"[ANNOUNCEMENT SERVICE] CreateAndPublish → Tip: {type}, Başlık: \"{parameters.Title}\"");

        // Adım 1: Factory ile nesne üretimi (new kullanılmaz)
        var announcement = AnnouncementFactory.Create(type, parameters);
        _history.Add(announcement);

        // Adım 2: Observer Pattern — Publisher tüm aboneleri bilgilendirir
        _publisher.Notify(announcement);

        // Adım 3: NotificationService — her abonenin kanalına bildirim gönder
        _notificationService.SendToSubscribers(_publisher.GetSubscribers(), announcement);

        _logger.Log($"[ANNOUNCEMENT SERVICE] Akış tamamlandı: \"{announcement.Title}\"");
        return announcement;
    }

    /// <summary>Yayınlanan tüm duyuruların geçmişini döndürür.</summary>
    public IReadOnlyList<IAnnouncement> GetHistory() => _history.AsReadOnly();

    /// <summary>Mevcut abone sayısını döndürür.</summary>
    public int SubscriberCount => _publisher.SubscriberCount;
}
