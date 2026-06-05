namespace SmartCampusSystem.Domain.Models;

/// <summary>
/// Factory Pattern — ConcreteProduct: Sınav duyurusu.
///
/// Tasarım Kararı:
///   - AnnouncementFactory.Create(AnnouncementType.Exam, ...) tarafından üretilir.
///   - Sınava özgü alanlar (ExamDate, Location, CourseName) bu sınıfa aittir;
///     BaseAnnouncement şişirilmez (Single Responsibility).
///   - GetSummary() override edilerek sınav detayları özete eklenir.
/// </summary>
public class ExamAnnouncement : BaseAnnouncement
{
    public override string Type => "SINAV";

    /// <summary>Sınav tarihi ve saati.</summary>
    public DateTime ExamDate { get; }

    /// <summary>Sınavın yapılacağı mekan.</summary>
    public string Location { get; }

    /// <summary>İlgili ders adı.</summary>
    public string CourseName { get; }

    public ExamAnnouncement(
        string title,
        string content,
        string publishedBy,
        DateTime examDate,
        string location,
        string courseName)
        : base(title, content, publishedBy)
    {
        ExamDate = examDate;
        Location = location;
        CourseName = courseName;
    }

    public override string GetSummary() =>
        base.GetSummary() +
        $"\n         Ders: {CourseName} | Mekan: {Location} | Sınav Tarihi: {ExamDate:dd.MM.yyyy HH:mm}";
}
