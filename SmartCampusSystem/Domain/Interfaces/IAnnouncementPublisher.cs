namespace SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Observer Pattern — Subject (Yayıncı) rolünü tanımlayan arayüz.
///
/// Tasarım Kararı:
///   - Subscribe/Unsubscribe ile observer listesi dinamik olarak yönetilir.
///   - Notify, tüm kayıtlı observer'lara duyuruyu iletir.
///   - AnnouncementPublisher bu interface'i implement eder; test veya farklı yayınlama
///     stratejisi için bu interface mock'lanabilir (Dependency Inversion).
/// </summary>
public interface IAnnouncementPublisher
{
    /// <summary>Bir observer'ı bildirim listesine ekler.</summary>
    void Subscribe(IUserObserver observer);

    /// <summary>Bir observer'ı bildirim listesinden çıkarır.</summary>
    void Unsubscribe(IUserObserver observer);

    /// <summary>
    /// Kayıtlı tüm observer'lara duyuruyu iletir.
    /// Observer Pattern'in çekirdeği: Publisher gözlemcileri tek tek tanımak zorunda değildir.
    /// </summary>
    void Notify(IAnnouncement announcement);
}
