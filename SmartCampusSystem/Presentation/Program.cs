// ════════════════════════════════════════════════════════════════════════════
//  Presentation Layer — Program.cs  (İnteraktif Menü)
//  Akıllı Kampüs Duyuru ve Bildirim Yönetim Sistemi
//  BİL 3204 Yazılım Mimarisi ve Tasarımı — Final Projesi
// ════════════════════════════════════════════════════════════════════════════

using SmartCampusSystem.Application.Services;
using SmartCampusSystem.Domain.Entities;
using SmartCampusSystem.Domain.Factory;
using SmartCampusSystem.Domain.Observer;
using SmartCampusSystem.Infrastructure.Logging;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ── Composition Root ─────────────────────────────────────────────────────────
var publisher = new AnnouncementPublisher();
var notificationService = new NotificationService();
var announcementService = new AnnouncementService(publisher, notificationService);
var logger = AppLogger.Instance;

// ── Ana Döngü ─────────────────────────────────────────────────────────────────
bool running = true;
while (running)
{
    PrintMenu();
    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1": KullaniciEkle(); break;
        case "2": KullanicilariListele(); break;
        case "3": DuyuruYayinla(); break;
        case "4": DuyurulariGoster(); break;
        case "5": AbonelikIptal(); break;
        case "6": LoglariGoster(); break;
        case "0":
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n  Sistemden çıkılıyor... Hoşça kalın!");
            Console.ResetColor();
            running = false;
            break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n  ✗ Geçersiz seçim. Lütfen tekrar deneyin.");
            Console.ResetColor();
            break;
    }
}

// ════════════════════════════════════════════════════════════════════════════
//  MENÜ İŞLEVLERİ
// ════════════════════════════════════════════════════════════════════════════

void KullaniciEkle()
{
    PrintHeader("YENİ KULLANICI EKLE");

    Console.Write("  Ad Soyad           : ");
    var name = Console.ReadLine()?.Trim() ?? "İsimsiz";

    Console.Write("  E-posta            : ");
    var email = Console.ReadLine()?.Trim() ?? "yok@kampus.edu.tr";

    Console.Write("  Telefon            : ");
    var phone = Console.ReadLine()?.Trim() ?? "0500-000-0000";

    Console.WriteLine("\n  Kullanıcı tipi:");
    Console.WriteLine("    1. Öğrenci");
    Console.WriteLine("    2. Öğretmen");
    Console.Write("  Seçiminiz          : ");
    var typeChoice = Console.ReadLine()?.Trim();

    Console.WriteLine("\n  Bildirim kanalı:");
    Console.WriteLine("    1. E-posta (Email)");
    Console.WriteLine("    2. SMS");
    Console.WriteLine("    3. Push Bildirimi");
    Console.Write("  Seçiminiz          : ");
    var channelChoice = Console.ReadLine()?.Trim();

    string channel = channelChoice switch
    {
        "1" => "Email",
        "2" => "SMS",
        "3" => "Push",
        _ => "Email"
    };

    var id = "U" + DateTime.Now.Ticks.ToString()[^4..];

    if (typeChoice == "2")
    {
        Console.Write("  Unvan (Prof. Dr. vb): ");
        var title = Console.ReadLine()?.Trim() ?? "Dr.";
        Console.Write("  Fakülte            : ");
        var faculty = Console.ReadLine()?.Trim() ?? "Mühendislik";

        var teacher = new Teacher(id, name, email, phone, title, faculty, channel);
        announcementService.RegisterUser(teacher);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  ✔ Öğretim üyesi [{title} {name}] sisteme eklendi. Kanal: {channel}");
    }
    else
    {
        Console.Write("  Öğrenci No         : ");
        var number = Console.ReadLine()?.Trim() ?? "2024" + id;
        Console.Write("  Bölüm              : ");
        var dept = Console.ReadLine()?.Trim() ?? "Mühendislik";

        var student = new Student(id, name, email, phone, number, dept, channel);
        announcementService.RegisterUser(student);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  ✔ Öğrenci [{name}] sisteme eklendi. Kanal: {channel}");
    }

    Console.ResetColor();
    Bekle();
}

void KullanicilariListele()
{
    PrintHeader("KAYITLI KULLANICILAR");

    var subscribers = publisher.GetSubscribers();
    if (subscribers.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  Henüz kayıtlı kullanıcı yok.");
        Console.ResetColor();
    }
    else
    {
        foreach (var u in subscribers)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  • {u.Name,-25} Kanal: {u.NotificationChannel,-8} ID: {u.UserId}");
        }
        Console.ResetColor();
        Console.WriteLine($"\n  Toplam: {subscribers.Count} kullanıcı");
    }
    Bekle();
}

void DuyuruYayinla()
{
    PrintHeader("YENİ DUYURU YAYINLA");

    if (publisher.SubscriberCount == 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✗ Önce kullanıcı eklemelisiniz (Menü: 1).");
        Console.ResetColor();
        Bekle();
        return;
    }

    Console.WriteLine("  Duyuru tipi seçin:");
    Console.WriteLine("    1. Sınav Duyurusu");
    Console.WriteLine("    2. Etkinlik Duyurusu");
    Console.WriteLine("    3. Yemek Menüsü");
    Console.WriteLine("    4. Kütüphane Duyurusu");
    Console.Write("  Seçiminiz          : ");
    var typeStr = Console.ReadLine()?.Trim();

    AnnouncementType type = typeStr switch
    {
        "1" => AnnouncementType.Exam,
        "2" => AnnouncementType.Event,
        "3" => AnnouncementType.FoodMenu,
        "4" => AnnouncementType.Library,
        _ => AnnouncementType.Exam
    };

    Console.Write("  Başlık             : ");
    var title = Console.ReadLine()?.Trim() ?? "Duyuru";

    Console.Write("  İçerik             : ");
    var content = Console.ReadLine()?.Trim() ?? "İçerik girilmedi.";

    Console.Write("  Yayınlayan         : ");
    var publishedBy = Console.ReadLine()?.Trim() ?? "Yönetim";

    var parameters = new AnnouncementParameters
    {
        Title = title,
        Content = content,
        PublishedBy = publishedBy
    };

    // Tipe özgü ek bilgiler
    parameters = type switch
    {
        AnnouncementType.Exam => ToplaExamBilgileri(parameters),
        AnnouncementType.Event => ToplaEventBilgileri(parameters),
        AnnouncementType.FoodMenu => ToplaMenuBilgileri(parameters),
        AnnouncementType.Library => ToplaKutuphane(parameters),
        _ => parameters
    };

    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"\n  ── Duyuru yayınlanıyor ──");
    Console.ResetColor();

    var ann = announcementService.CreateAndPublish(type, parameters);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  ✔ Duyuru yayınlandı: {ann.GetSummary()}");
    Console.ResetColor();
    Bekle();
}

void DuyurulariGoster()
{
    PrintHeader("YAYINLANAN DUYURULAR");

    var history = announcementService.GetHistory();
    if (history.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  Henüz yayınlanmış duyuru yok.");
        Console.ResetColor();
    }
    else
    {
        for (int i = 0; i < history.Count; i++)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  [{i + 1}] {history[i].GetSummary()}");
            Console.ResetColor();
        }
        Console.WriteLine($"\n  Toplam: {history.Count} duyuru");
    }
    Bekle();
}

void AbonelikIptal()
{
    PrintHeader("ABONELİKTEN ÇIK");

    var subscribers = publisher.GetSubscribers();
    if (subscribers.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("  Kayıtlı kullanıcı yok.");
        Console.ResetColor();
        Bekle();
        return;
    }

    for (int i = 0; i < subscribers.Count; i++)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  {i + 1}. {subscribers[i].Name} ({subscribers[i].NotificationChannel})");
        Console.ResetColor();
    }

    Console.Write("\n  Çıkarılacak kullanıcı numarası: ");
    if (int.TryParse(Console.ReadLine()?.Trim(), out int idx) && idx >= 1 && idx <= subscribers.Count)
    {
        var user = subscribers[idx - 1];
        announcementService.UnregisterUser(user);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  ✔ {user.Name} abonelikten çıkarıldı. Kalan: {publisher.SubscriberCount}");
        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ✗ Geçersiz seçim.");
        Console.ResetColor();
    }
    Bekle();
}

void LoglariGoster()
{
    logger.PrintAllLogs();
    Bekle();
}

// ════════════════════════════════════════════════════════════════════════════
//  YARDIMCI: Duyuruya Özgü Ek Bilgi Toplama
// ════════════════════════════════════════════════════════════════════════════

AnnouncementParameters ToplaExamBilgileri(AnnouncementParameters p)
{
    Console.Write("  Ders adı           : ");
    var course = Console.ReadLine()?.Trim() ?? "Belirtilmemiş";
    Console.Write("  Sınav tarihi (gg.aa.yyyy): ");
    var dateStr = Console.ReadLine()?.Trim();
    Console.Write("  Mekan              : ");
    var loc = Console.ReadLine()?.Trim() ?? "Ana Bina";

    DateTime.TryParse(dateStr, out DateTime examDate);
    return new AnnouncementParameters
    {
        Title = p.Title,
        Content = p.Content,
        PublishedBy = p.PublishedBy,
        CourseName = course,
        ExamDate = examDate == default ? DateTime.Now.AddDays(7) : examDate,
        Location = loc
    };
}

AnnouncementParameters ToplaEventBilgileri(AnnouncementParameters p)
{
    Console.Write("  Organizatör        : ");
    var org = Console.ReadLine()?.Trim() ?? "Öğrenci Topluluğu";
    Console.Write("  Mekan              : ");
    var venue = Console.ReadLine()?.Trim() ?? "Kampüs Amfisi";
    Console.Write("  Etkinlik tarihi (gg.aa.yyyy): ");
    var dateStr = Console.ReadLine()?.Trim();

    DateTime.TryParse(dateStr, out DateTime eventDate);
    return new AnnouncementParameters
    {
        Title = p.Title,
        Content = p.Content,
        PublishedBy = p.PublishedBy,
        Organizer = org,
        Venue = venue,
        EventDate = eventDate == default ? DateTime.Now.AddDays(3) : eventDate
    };
}

AnnouncementParameters ToplaMenuBilgileri(AnnouncementParameters p)
{
    Console.Write("  Menü tarihi (gg.aa.yyyy): ");
    var date = Console.ReadLine()?.Trim() ?? DateTime.Today.ToString("dd.MM.yyyy");
    Console.Write("  Yemekler (virgülle ayır): ");
    var items = Console.ReadLine()?.Split(',')
                    .Select(x => x.Trim()).ToList()
               ?? new List<string> { "Bilgi yok" };

    return new AnnouncementParameters
    {
        Title = p.Title,
        Content = p.Content,
        PublishedBy = p.PublishedBy,
        MenuDate = date,
        MenuItems = items
    };
}

AnnouncementParameters ToplaKutuphane(AnnouncementParameters p)
{
    Console.Write("  Kütüphane adı      : ");
    var lib = Console.ReadLine()?.Trim() ?? "Merkez Kütüphanesi";
    Console.Write("  Kategori           : ");
    var cat = Console.ReadLine()?.Trim() ?? "Genel";

    return new AnnouncementParameters
    {
        Title = p.Title,
        Content = p.Content,
        PublishedBy = p.PublishedBy,
        LibraryName = lib,
        LibraryCategory = cat
    };
}

// ════════════════════════════════════════════════════════════════════════════
//  GÖRSEL YARDIMCILAR
// ════════════════════════════════════════════════════════════════════════════

static void PrintMenu()
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("\n╔══════════════════════════════════════════════╗");
    Console.WriteLine("║      AKILLI KAMPÜS DUYURU SİSTEMİ           ║");
    Console.WriteLine("║      BİL 3204 — Yazılım Mimarisi            ║");
    Console.WriteLine("╠══════════════════════════════════════════════╣");
    Console.WriteLine("║  1. Kullanıcı Ekle                           ║");
    Console.WriteLine("║  2. Kullanıcıları Listele                    ║");
    Console.WriteLine("║  3. Duyuru Yayınla                           ║");
    Console.WriteLine("║  4. Tüm Duyuruları Göster                   ║");
    Console.WriteLine("║  5. Abonelikten Çıkar                        ║");
    Console.WriteLine("║  6. Log Kayıtlarını Göster (Singleton)       ║");
    Console.WriteLine("║  0. Çıkış                                    ║");
    Console.WriteLine("╚══════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.Write("  Seçiminiz: ");
}

static void PrintHeader(string title)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"\n  ── {title} ──");
    Console.ResetColor();
}

static void Bekle()
{
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write("\n  Devam etmek için Enter'a basın...");
    Console.ResetColor();
    Console.ReadLine();
}