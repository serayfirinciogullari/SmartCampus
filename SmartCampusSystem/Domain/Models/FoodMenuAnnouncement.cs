namespace SmartCampusSystem.Domain.Models;

/// <summary>
/// Factory Pattern — ConcreteProduct: Yemek menüsü duyurusu.
///
/// Tasarım Kararı:
///   - AnnouncementFactory.Create(AnnouncementType.FoodMenu, ...) tarafından üretilir.
///   - MenuItems listesi, yemekhanenin günlük menüsünü taşır.
/// </summary>
public class FoodMenuAnnouncement : BaseAnnouncement
{
    public override string Type => "YEMEK MENÜSÜ";

    /// <summary>Menünün geçerli olduğu tarih.</summary>
    public string MenuDate { get; }

    /// <summary>Günün yemek listesi.</summary>
    public List<string> MenuItems { get; }

    public FoodMenuAnnouncement(
        string title,
        string content,
        string publishedBy,
        string menuDate,
        List<string> menuItems)
        : base(title, content, publishedBy)
    {
        MenuDate = menuDate;
        MenuItems = menuItems;
    }

    public override string GetSummary() =>
        base.GetSummary() +
        $"\n         Tarih: {MenuDate} | Menü: {string.Join(", ", MenuItems)}";
}
