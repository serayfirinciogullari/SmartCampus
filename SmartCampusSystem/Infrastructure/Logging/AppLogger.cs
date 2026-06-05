namespace SmartCampusSystem.Infrastructure.Logging;

/// <summary>
/// Singleton Pattern: Uygulama genelinde tek bir Logger örneği kullanılır.
///
/// WHY SINGLETON PATTERN:
///   1. Log kaynağına (konsol, dosya) aynı anda birden fazla logger nesnesi yazarsa
///      çıktıda tutarsızlık ve çakışma oluşur.
///   2. Tüm katmanların (Domain, Application, Infrastructure) ortak bir loglama
///      mekanizmasına ihtiyacı vardır; merkezi erişim bu ihtiyacı karşılar.
///   3. Logger'ın yaşam döngüsü uygulamanın yaşam döngüsüyle örtüşmelidir; birden
///      fazla örnekleme bu garantiyi kırar.
///
/// Thread-Safety:
///   Lazy<T>(isThreadSafe: true) kullanılmıştır. Bu yaklaşım:
///     - Double-checked locking boilerplate'ini ortadan kaldırır.
///     - CLR garantisiyle yalnızca bir örnek oluşturulmasını sağlar.
///     - lock maliyeti olmadan thread-safe erişim sunar.
///
/// sealed: Alt sınıf türetilerek Singleton kırılması önlenir.
/// </summary>
public sealed class AppLogger
{
    // Lazy<T> ile thread-safe, lazy-initialized Singleton implementasyonu.
    // İlk erişime kadar nesne oluşturulmaz; çok iş parçacıklı ortamda güvenlidir.
    private static readonly Lazy<AppLogger> _instance =
        new(() => new AppLogger(), isThreadSafe: true);

    private readonly List<LogEntry> _logs = new();

    // Thread-safe yazma için kilit nesnesi.
    private readonly object _syncLock = new();

    /// <summary>
    /// Singleton erişim noktası.
    /// Uygulama genelinde yalnızca bu property üzerinden AppLogger elde edilir.
    /// </summary>
    public static AppLogger Instance => _instance.Value;

    /// <summary>
    /// Private constructor: new AppLogger() yazılmasını derleme zamanında engeller.
    /// Singleton garantisinin temeli budur.
    /// </summary>
    private AppLogger()
    {
        // İlk log kaydı; nesnenin bir kez oluşturulduğunu kanıtlar.
        var entry = new LogEntry(DateTime.Now, "[LOGGER] AppLogger Singleton örneği oluşturuldu.");
        _logs.Add(entry);
        WriteToConsole(entry);
    }

    /// <summary>
    /// Thread-safe log kaydı oluşturur.
    /// lock(_syncLock) ile aynı anda yalnızca bir thread yazabilir.
    /// </summary>
    public void Log(string message)
    {
        lock (_syncLock)
        {
            var entry = new LogEntry(DateTime.Now, message);
            _logs.Add(entry);
            WriteToConsole(entry);
        }
    }

    /// <summary>
    /// Oturum boyunca biriken tüm log kayıtlarını formatlı şekilde yazdırır.
    /// </summary>
    public void PrintAllLogs()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         UYGULAMA LOG KAYITLARI  —  SINGLETON LOGGER             ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");

        IReadOnlyList<LogEntry> snapshot;
        lock (_syncLock) { snapshot = _logs.AsReadOnly(); }

        foreach (var log in snapshot)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  [{log.Timestamp:dd.MM.yyyy HH:mm:ss.fff}] {log.Message}");
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  ── Toplam {snapshot.Count} log kaydı. ──");
        Console.ResetColor();
    }

    /// <summary>Tüm log kayıtlarının salt-okunur listesini döndürür.</summary>
    public IReadOnlyList<LogEntry> GetLogs()
    {
        lock (_syncLock) { return _logs.AsReadOnly(); }
    }

    // ── Özel Yardımcılar ──────────────────────────────────────────────────────

    private static void WriteToConsole(LogEntry entry)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  [LOG {entry.Timestamp:HH:mm:ss.fff}] {entry.Message}");
        Console.ResetColor();
    }
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Tek bir log kaydını temsil eden değişmez (immutable) değer nesnesi.
/// record ile eşitlik ve ToString() otomatik sağlanır.
/// </summary>
public record LogEntry(DateTime Timestamp, string Message);
