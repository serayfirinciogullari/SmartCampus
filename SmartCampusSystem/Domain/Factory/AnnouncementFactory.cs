namespace SmartCampusSystem.Domain.Factory;

using SmartCampusSystem.Domain.Interfaces;
using SmartCampusSystem.Domain.Models;
using SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Factory Pattern — ConcreteFactory: Duyuru nesnesi üretici.
///
/// WHY FACTORY PATTERN:
///   1. Nesne oluşturma mantığı merkezi hale gelir; client kodun somut sınıf adlarını
///      bilmesi gerekmez (ExamAnnouncement, EventAnnouncement vb.).
///   2. Yeni bir duyuru tipi (örn. ScholarshipAnnouncement) eklendiğinde yalnızca bu
///      fabrika ve AnnouncementType enum güncellenir; çağıran kod değişmez
///      (Open/Closed Principle).
///   3. Nesne oluşturma sırasında loglama, doğrulama gibi çapraz-kesim kaygıları
///      tek noktada yönetilir.
///
/// Uygulama: Static Factory Method — basit factory hiyerarşisi için uygundur.
/// </summary>
public static class AnnouncementFactory
{
    private static readonly AppLogger _logger = AppLogger.Instance;

    /// <summary>
    /// Tip parametresine göre uygun IAnnouncement nesnesi üretir.
    /// Client kod yalnızca AnnouncementType enum'unu ve AnnouncementParameters'ı bilir.
    /// </summary>
    /// <param name="type">Üretilecek duyuru tipi.</param>
    /// <param name="parameters">Duyuruya özgü parametreler (Parameter Object pattern).</param>
    /// <returns>IAnnouncement implementasyonu.</returns>
    /// <exception cref="ArgumentException">Bilinmeyen tip girildiğinde fırlatılır.</exception>
    public static IAnnouncement Create(AnnouncementType type, AnnouncementParameters parameters)
    {
        _logger.Log($"[ANNOUNCEMENT FACTORY] {type} türünde duyuru nesnesi oluşturuluyor.");

        return type switch
        {
            AnnouncementType.Exam => new ExamAnnouncement(
                parameters.Title,
                parameters.Content,
                parameters.PublishedBy,
                parameters.ExamDate       ?? DateTime.Now.AddDays(7),
                parameters.Location       ?? "Ana Bina - Sınav Salonu",
                parameters.CourseName     ?? "Belirtilmemiş"
            ),

            AnnouncementType.Event => new EventAnnouncement(
                parameters.Title,
                parameters.Content,
                parameters.PublishedBy,
                parameters.EventDate      ?? DateTime.Now.AddDays(3),
                parameters.Venue          ?? "Kampüs Amfisi",
                parameters.Organizer      ?? "Öğrenci Topluluğu"
            ),

            AnnouncementType.FoodMenu => new FoodMenuAnnouncement(
                parameters.Title,
                parameters.Content,
                parameters.PublishedBy,
                parameters.MenuDate       ?? DateTime.Today.ToString("dd.MM.yyyy"),
                parameters.MenuItems      ?? new List<string> { "Bilgi mevcut değil" }
            ),

            AnnouncementType.Library => new LibraryAnnouncement(
                parameters.Title,
                parameters.Content,
                parameters.PublishedBy,
                parameters.LibraryCategory ?? "Genel Duyuru",
                parameters.LibraryName     ?? "Merkez Kütüphanesi"
            ),

            _ => throw new ArgumentException(
                $"Desteklenmeyen duyuru tipi: '{type}'. " +
                $"Geçerli tipler: {string.Join(", ", Enum.GetNames<AnnouncementType>())}")
        };
    }
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Üretilebilecek duyuru tiplerini tanımlar.
/// Yeni tip eklendiğinde buraya eklenir ve fabrikaya bir case yazılır.
/// </summary>
public enum AnnouncementType
{
    Exam,
    Event,
    FoodMenu,
    Library
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Parameter Object: AnnouncementFactory.Create() parametrelerini gruplar.
///
/// Tasarım Kararı:
///   Fabrika metoduna 10+ parametre geçmek yerine tek bir nesne kullanılır.
///   Duyuru tipine özgü alanlar null olabilir; fabrika varsayılan değerleri atar.
///   Yeni alan eklendiğinde metodun imzası değişmez (Open/Closed Principle).
/// </summary>
public class AnnouncementParameters
{
    // ── Ortak alanlar ──────────────────────────────────────────────────────────
    public string Title       { get; init; } = string.Empty;
    public string Content     { get; init; } = string.Empty;
    public string PublishedBy { get; init; } = "Sistem";

    // ── ExamAnnouncement ───────────────────────────────────────────────────────
    public DateTime? ExamDate    { get; init; }
    public string?   Location    { get; init; }
    public string?   CourseName  { get; init; }

    // ── EventAnnouncement ──────────────────────────────────────────────────────
    public DateTime? EventDate   { get; init; }
    public string?   Venue       { get; init; }
    public string?   Organizer   { get; init; }

    // ── FoodMenuAnnouncement ───────────────────────────────────────────────────
    public string?        MenuDate  { get; init; }
    public List<string>?  MenuItems { get; init; }

    // ── LibraryAnnouncement ────────────────────────────────────────────────────
    public string? LibraryCategory { get; init; }
    public string? LibraryName     { get; init; }
}
