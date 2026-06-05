namespace SmartCampusSystem.Domain.Models;

/// <summary>
/// Factory Pattern — ConcreteProduct: Kütüphane duyurusu.
///
/// Tasarım Kararı:
///   - AnnouncementFactory.Create(AnnouncementType.Library, ...) tarafından üretilir.
///   - Yeni kaynak, bakım, çalışma saati değişikliği gibi kütüphane bilgilerini taşır.
/// </summary>
public class LibraryAnnouncement : BaseAnnouncement
{
    public override string Type => "KÜTÜPHANe";

    /// <summary>Duyuru kategorisi (Yeni Kaynak, Bakım, Saat Değişikliği vb.)</summary>
    public string Category { get; }

    /// <summary>İlgili kütüphanenin adı.</summary>
    public string LibraryName { get; }

    public LibraryAnnouncement(
        string title,
        string content,
        string publishedBy,
        string category,
        string libraryName)
        : base(title, content, publishedBy)
    {
        Category = category;
        LibraryName = libraryName;
    }

    public override string GetSummary() =>
        base.GetSummary() +
        $"\n         Kütüphane: {LibraryName} | Kategori: {Category}";
}
