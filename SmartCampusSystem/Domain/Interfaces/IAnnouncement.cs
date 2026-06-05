namespace SmartCampusSystem.Domain.Interfaces;

/// <summary>
/// Tüm duyuru tiplerinin uyması gereken temel kontrat.
///
/// Tasarım Kararı:
///   - Interface Segregation Principle (ISP): Yalnızca duyuruya özgü davranışlar burada tanımlanmıştır.
///   - Dependency Inversion Principle (DIP): Üst katmanlar (Service, Observer) somut duyuru
///     sınıflarına değil, bu soyutlamaya bağlanır; böylece yeni duyuru tipi eklemek mevcut
///     kodu kırmaz.
/// </summary>
public interface IAnnouncement
{
    /// <summary>Duyurunun başlığı.</summary>
    string Title { get; }

    /// <summary>Duyurunun içeriği.</summary>
    string Content { get; }

    /// <summary>Duyuru tipi etiketi (örn. "SINAV", "ETKİNLİK").</summary>
    string Type { get; }

    /// <summary>Duyurunun yayınlandığı zaman damgası.</summary>
    DateTime PublishedAt { get; }

    /// <summary>Duyurunun kısa özetini üretir (Template Method için genişletme noktası).</summary>
    string GetSummary();
}
