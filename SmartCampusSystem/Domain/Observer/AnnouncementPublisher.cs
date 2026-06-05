namespace SmartCampusSystem.Domain.Observer;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Observer Pattern — ConcreteSubject: Duyuru Yayıncısı.
///
/// WHY OBSERVER PATTERN:
///   Duyuru yayıncısının, kaç kullanıcının sisteme kayıtlı olduğunu veya kim olduklarını
///   önceden bilmesi gerekmez. Loose coupling sayesinde:
///     - Yeni kullanıcı tipi (AdminObserver) eklemek Publisher'ı değiştirmez.
///     - Kullanıcılar çalışma zamanında sisteme girebilir/çıkabilir.
///     - Manuel foreach + tip kontrolü yerine polimorfik Update() çağrısı kullanılır.
///
/// Sorumluluk:
///   - Observer listesini yönetir (Subscribe / Unsubscribe).
///   - Notify() ile tüm kayıtlı observer'lara duyuruyu iletir.
///   - Uygulama katmanı veya başka bir Subject bu sınıfı IAnnouncementPublisher üzerinden kullanır.
/// </summary>
public class AnnouncementPublisher : IAnnouncementPublisher
{
    // Observer listesi: Yalnızca IUserObserver referansları tutulur; somut tipler bilinmez.
    private readonly List<IUserObserver> _observers = new();
    private readonly AppLogger _logger = AppLogger.Instance;

    /// <summary>
    /// Subscribe: Kullanıcıyı duyuru akışına ekler.
    /// Aynı kullanıcı tekrar eklenmeye çalışırsa uyarı verilir (idempotency).
    /// </summary>
    public void Subscribe(IUserObserver observer)
    {
        if (_observers.Any(o => o.UserId == observer.UserId))
        {
            _logger.Log($"[UYARI] {observer.Name} zaten abone. Tekrar eklenmedi.");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"    ⚠  {observer.Name} zaten abone.");
            Console.ResetColor();
            return;
        }

        _observers.Add(observer);
        _logger.Log($"[ABONE+] {observer.Name} ({observer.NotificationChannel}) " +
                    $"duyuru sistemine abone oldu. Toplam: {_observers.Count}");
    }

    /// <summary>
    /// Unsubscribe: Kullanıcıyı duyuru akışından çıkarır.
    /// Artık bu kullanıcıya Notify() sırasında Update() çağrılmaz.
    /// </summary>
    public void Unsubscribe(IUserObserver observer)
    {
        var removed = _observers.RemoveAll(o => o.UserId == observer.UserId);
        if (removed > 0)
            _logger.Log($"[ABONE-] {observer.Name} abonelikten çıktı. Kalan: {_observers.Count}");
        else
            _logger.Log($"[UYARI] {observer.Name} zaten abone değil.");
    }

    /// <summary>
    /// Notify: Observer Pattern'in çekirdeği.
    /// Publisher, observer'ları tek tek tanımaz; yalnızca Update() arayüzünü çağırır.
    /// Manuel foreach + if/switch yerine saf polimorfik dispatch kullanılır.
    /// </summary>
    public void Notify(IAnnouncement announcement)
    {
        _logger.Log(
            $"[NOTIFY] \"{announcement.Title}\" duyurusu {_observers.Count} observer'a iletiliyor.");

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(
            $"\n  ┌── Observer Pattern: Duyuru İletiliyor ({_observers.Count} abone) ──");
        Console.ResetColor();

        // Polimorfik dispatch — her observer kendi Update() implementasyonunu çalıştırır.
        foreach (var observer in _observers)
        {
            observer.Update(announcement);
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("  └── Observer bildirimi tamamlandı.");
        Console.ResetColor();
    }

    /// <summary>Anlık abone sayısını döndürür.</summary>
    public int SubscriberCount => _observers.Count;

    /// <summary>Kayıtlı observer listesinin salt-okunur kopyasını döndürür.</summary>
    public IReadOnlyList<IUserObserver> GetSubscribers() => _observers.AsReadOnly();
}
