namespace SmartCampusSystem.Domain.Models;

/// <summary>
/// Factory Pattern — ConcreteProduct: Etkinlik duyurusu.
///
/// Tasarım Kararı:
///   - AnnouncementFactory.Create(AnnouncementType.Event, ...) tarafından üretilir.
///   - Etkinliğe özgü alanlar (EventDate, Venue, Organizer) kapsüllenir.
/// </summary>
public class EventAnnouncement : BaseAnnouncement
{
    public override string Type => "ETKİNLİK";

    /// <summary>Etkinlik tarihi ve saati.</summary>
    public DateTime EventDate { get; }

    /// <summary>Etkinliğin yapılacağı mekan.</summary>
    public string Venue { get; }

    /// <summary>Organizatör kişi veya topluluk.</summary>
    public string Organizer { get; }

    public EventAnnouncement(
        string title,
        string content,
        string publishedBy,
        DateTime eventDate,
        string venue,
        string organizer)
        : base(title, content, publishedBy)
    {
        EventDate = eventDate;
        Venue = venue;
        Organizer = organizer;
    }

    public override string GetSummary() =>
        base.GetSummary() +
        $"\n         Organizatör: {Organizer} | Mekan: {Venue} | Tarih: {EventDate:dd.MM.yyyy HH:mm}";
}
