namespace SmartCampusSystem.Domain.Entities;

using SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Tüm kullanıcı tiplerinin türetileceği soyut taban sınıf.
///
/// Tasarım Kararı:
///   - IUserObserver'ı implement eder; hem Observer Pattern'e dahildir hem de
///     kullanıcı kimliğini barındırır.
///   - abstract class tercih edilmiştir çünkü User'ın ortak state'i (Name, Email vb.)
///     ve Update() davranışının polimorfik olması gerekir.
///   - Dependency Inversion: Üst katmanlar User sınıfına değil, IUserObserver'a bağlanır.
///   - Single Responsibility: Yalnızca kullanıcı kimliğini ve temel davranışı yönetir.
/// </summary>
public abstract class User : IUserObserver
{
    public string UserId { get; }
    public string Name { get; }
    public string Email { get; }
    public string Phone { get; }

    /// <summary>
    /// Kullanıcının tercih ettiği bildirim kanalı.
    /// SetNotificationChannel() ile çalışma zamanında değiştirilebilir.
    /// </summary>
    public string NotificationChannel { get; private set; }

    protected User(
        string userId,
        string name,
        string email,
        string phone,
        string notificationChannel)
    {
        UserId = userId;
        Name = name;
        Email = email;
        Phone = phone;
        NotificationChannel = notificationChannel;
    }

    /// <summary>Bildirim kanalını günceller (örn. Email → SMS).</summary>
    public void SetNotificationChannel(string channel) => NotificationChannel = channel;

    /// <summary>
    /// Observer Pattern: Her kullanıcı tipi duyuruya kendi davranışıyla yanıt verir.
    /// Alt sınıflar (Student, Teacher) bunu override eder.
    /// </summary>
    public abstract void Update(IAnnouncement announcement);

    public override string ToString() => $"[{GetType().Name}] {Name} (ID: {UserId})";
}
