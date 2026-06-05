namespace SmartCampusSystem.Domain.Entities;

using SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Observer Pattern — ConcreteObserver: Öğrenci kullanıcı.
///
/// Tasarım Kararı:
///   - User soyut sınıfından türer; Update() metodunu öğrenciye özgü davranışla doldurur.
///   - Publisher yalnızca IUserObserver bilir, Student'a doğrudan bağımlı değildir.
///   - Öğrenciye özgü alanlar (StudentNumber, Department) domain bilgisini taşır.
/// </summary>
public class Student : User
{
    /// <summary>Öğrenci numarası.</summary>
    public string StudentNumber { get; }

    /// <summary>Öğrencinin bölümü.</summary>
    public string Department { get; }

    public Student(
        string userId,
        string name,
        string email,
        string phone,
        string studentNumber,
        string department,
        string notificationChannel)
        : base(userId, name, email, phone, notificationChannel)
    {
        StudentNumber = studentNumber;
        Department = department;
    }

    /// <summary>
    /// Observer.Update() implementasyonu:
    /// Publisher bir duyuru yayınladığında bu metot çağrılır.
    /// Öğrenci, duyuruyu aldığını bildirir; gerçek bildirim gönderimi
    /// NotificationService tarafından yönetilir (Single Responsibility).
    /// </summary>
    public override void Update(IAnnouncement announcement)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(
            $"    📚 Öğrenci [{Name} / {StudentNumber}] duyuru aldı: " +
            $"\"{announcement.Title}\" [{announcement.Type}]");
        Console.ResetColor();
    }
}
