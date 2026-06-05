namespace SmartCampusSystem.Domain.Models;

using SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Tüm duyuru tiplerinin türetileceği soyut taban sınıf.
///
/// Tasarım Kararı:
///   - IAnnouncement interface'ini implement eder; ortak state (Title, Content, PublishedAt)
///     tek yerde tanımlanır (DRY — Don't Repeat Yourself).
///   - GetSummary() sanal metodudur: alt sınıflar override ederek tip-özgü bilgiler ekleyebilir
///     (Template Method / Open/Closed Principle).
///   - abstract class tercih edildi çünkü BaseAnnouncement'ın doğrudan örneklenmesi anlamsızdır;
///     her duyurunun bir tipi olmalıdır.
/// </summary>
public abstract class BaseAnnouncement : IAnnouncement
{
    public string Title { get; }
    public string Content { get; }

    /// <summary>Alt sınıf kendi tip etiketini döndürür.</summary>
    public abstract string Type { get; }

    public DateTime PublishedAt { get; }

    /// <summary>Duyuruyu yayınlayan kişi/birim.</summary>
    public string PublishedBy { get; }

    protected BaseAnnouncement(string title, string content, string publishedBy)
    {
        Title = title;
        Content = content;
        PublishedBy = publishedBy;
        PublishedAt = DateTime.Now;
    }

    /// <summary>
    /// Temel özet: Alt sınıflar bu metodu override ederek ek bilgi ekleyebilir.
    /// </summary>
    public virtual string GetSummary() =>
        $"[{Type}] {Title} | Yayınlayan: {PublishedBy} | Tarih: {PublishedAt:dd.MM.yyyy HH:mm}";
}
