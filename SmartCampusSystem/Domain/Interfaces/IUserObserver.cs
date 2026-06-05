namespace SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Observer Pattern — Observer rolünü tanımlayan arayüz.
///
/// Tasarım Kararı:
///   - Tüm gözlemciler (StudentObserver, TeacherObserver) bu kontrata uymak zorundadır.
///   - Publisher yalnızca IUserObserver bilir; somut kullanıcı sınıflarına bağımlı değildir
///     (Loose Coupling).
///   - Yeni bir kullanıcı tipi (örn. AdminObserver) eklendiğinde Publisher kodu değişmez
///     (Open/Closed Principle).
/// </summary>
public interface IUserObserver
{
    /// <summary>Kullanıcının benzersiz kimliği.</summary>
    string UserId { get; }

    /// <summary>Kullanıcının görünen adı.</summary>
    string Name { get; }

    /// <summary>
    /// Kullanıcının tercih ettiği bildirim kanalı ("Email", "SMS", "Push").
    /// NotificationFactory bu değeri kullanarak doğru kanalı üretir.
    /// </summary>
    string NotificationChannel { get; }

    /// <summary>
    /// Publisher tarafından çağrılan Observer güncelleme metodu.
    /// Her kullanıcı tipi duyuruyu farklı şekilde işleyebilir (Polimorfizm).
    /// </summary>
    void Update(IAnnouncement announcement);
}
