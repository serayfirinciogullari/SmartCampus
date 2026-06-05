namespace SmartCampusSystem.Domain.Entities;

using SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Observer Pattern — ConcreteObserver: Öğretim üyesi kullanıcı.
///
/// Tasarım Kararı:
///   - User soyut sınıfından türer; öğretim üyesine özgü Update() davranışını sağlar.
///   - Öğrenci ile aynı Observer arayüzüne (IUserObserver) uyar; Publisher bunları
///     eşit muameleyle işler (Liskov Substitution Principle).
/// </summary>
public class Teacher : User
{
    /// <summary>Akademik unvan (Prof. Dr., Doç. Dr. vb.)</summary>
    public string Title { get; }

    /// <summary>Bağlı olduğu fakülte.</summary>
    public string Faculty { get; }

    public Teacher(
        string userId,
        string name,
        string email,
        string phone,
        string title,
        string faculty,
        string notificationChannel)
        : base(userId, name, email, phone, notificationChannel)
    {
        Title = title;
        Faculty = faculty;
    }

    /// <summary>
    /// Observer.Update() implementasyonu:
    /// Öğretim üyesine özgü bilgilendirme formatı kullanılır.
    /// </summary>
    public override void Update(IAnnouncement announcement)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(
            $"    🎓 Öğretim Üyesi [{Title} {Name} / {Faculty}] duyuru aldı: " +
            $"\"{announcement.Title}\" [{announcement.Type}]");
        Console.ResetColor();
    }
}
