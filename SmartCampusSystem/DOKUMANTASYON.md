# Akıllı Kampüs Duyuru ve Bildirim Yönetim Sistemi
## BİL 3204 — Yazılım Mimarisi ve Tasarımı Final Projesi

---

## 1. Proje Mimarisi

Proje, **Katmanlı Mimari (Layered Architecture)** ile yapılandırılmıştır. Her katmanın tek bir sorumluluğu vardır ve bağımlılıklar yalnızca yukarıdan aşağıya akar (üst katman alt katmanı çağırır, tersine asla).

```
SmartCampusSystem/
│
├── Presentation/           ← Sunum Katmanı
│   └── Program.cs              Composition Root, senaryo koşturma
│
├── Application/            ← Uygulama Katmanı
│   └── Services/
│       ├── AnnouncementService.cs   İş akışı orkestrasyonu
│       └── NotificationService.cs   Bildirim gönderim yönetimi
│
├── Domain/                 ← Alan (İş Mantığı) Katmanı
│   ├── Interfaces/
│   │   ├── IAnnouncement.cs
│   │   ├── IUserObserver.cs
│   │   ├── INotification.cs
│   │   └── IAnnouncementPublisher.cs
│   ├── Entities/
│   │   ├── User.cs (abstract)
│   │   ├── Student.cs
│   │   └── Teacher.cs
│   ├── Models/
│   │   ├── BaseAnnouncement.cs (abstract)
│   │   ├── ExamAnnouncement.cs
│   │   ├── EventAnnouncement.cs
│   │   ├── FoodMenuAnnouncement.cs
│   │   └── LibraryAnnouncement.cs
│   ├── Observer/
│   │   └── AnnouncementPublisher.cs
│   └── Factory/
│       ├── AnnouncementFactory.cs
│       └── NotificationFactory.cs
│
├── Infrastructure/         ← Altyapı Katmanı
│   ├── Logging/
│   │   └── AppLogger.cs         (Singleton)
│   └── Notifications/
│       ├── EmailNotification.cs
│       ├── SMSNotification.cs
│       └── PushNotification.cs
│
└── UML/
    ├── ClassDiagram.puml
    ├── ObserverPattern.puml
    ├── FactoryPattern.puml
    └── SingletonPattern.puml
```

---

## 2. Kullanılan Tasarım Desenleri

### 2.1 Observer Pattern

**Katılımcı Sınıflar:**

| Rol | Sınıf |
|-----|-------|
| Subject Interface | `IAnnouncementPublisher` |
| ConcreteSubject | `AnnouncementPublisher` |
| Observer Interface | `IUserObserver` |
| ConcreteObserver | `Student`, `Teacher` |

**Neden Observer Pattern Kullanıldı?**

Duyuru yayınlama sürecinde, yayıncının (Publisher) kaç kullanıcının sisteme kayıtlı olduğunu ya da kim olduklarını önceden bilmesi mimari açıdan yanlış olurdu. Bu bağımlılık yüksek coupling'e yol açar: yeni kullanıcı tipi eklendiğinde Publisher kodunun değişmesi gerekir.

Observer Pattern bu sorunu şu şekilde çözer:

- `AnnouncementPublisher` yalnızca `IUserObserver` listesi tutar; somut tipleri (Student, Teacher) tanımaz.
- Duyuru yayınlandığında `Notify()` metoduyla her `IUserObserver.Update()` çağrılır. Polimorfik dispatch devreye girer.
- Yeni bir `AdminObserver` eklenmek istendiğinde yalnızca `IUserObserver` implement edilmesi yeterlidir; `AnnouncementPublisher` değişmez (**Open/Closed Principle**).
- `Subscribe()` / `Unsubscribe()` ile abonelikler çalışma zamanında dinamik olarak yönetilir.

**Sağlanan Özellikler:**
- Loose coupling (Publisher ↔ Observer arası)
- Dinamik abonelik yönetimi
- Polimorfik bilgilendirme (her Observer tipi kendi davranışını uygular)

---

### 2.2 Factory Pattern

**Katılımcı Sınıflar:**

**AnnouncementFactory:**

| Rol | Sınıf |
|-----|-------|
| Factory | `AnnouncementFactory` (static) |
| Product Interface | `IAnnouncement` |
| Abstract Product | `BaseAnnouncement` |
| ConcreteProduct | `ExamAnnouncement`, `EventAnnouncement`, `FoodMenuAnnouncement`, `LibraryAnnouncement` |

**NotificationFactory:**

| Rol | Sınıf |
|-----|-------|
| Factory | `NotificationFactory` (static) |
| Product Interface | `INotification` |
| ConcreteProduct | `EmailNotification`, `SMSNotification`, `PushNotification` |

**Neden Factory Pattern Kullanıldı?**

Nesne oluşturma kararları çalışma zamanında belirlenir:
- Hangi duyuru tipinin üretileceğine `AnnouncementType` enum değeri karar verir.
- Hangi bildirim kanalının kullanılacağına kullanıcının `NotificationChannel` tercihi karar verir.

Factory Pattern olmasaydı bu kararlar her kullanım noktasına yayılırdı (`new ExamAnnouncement(...)` gibi), bu da şu sorunlara yol açardı:
- Yeni tip eklendiğinde tüm switch/if blokları güncellenirdi.
- Somut sınıf adları üst katmanlara sızardı (**Dependency Inversion** ihlali).
- Nesne oluşturma sırasında yapılması gereken loglama/doğrulama mantığı dağılırdı.

Factory sayesinde:
- Yeni `ScholarshipAnnouncement` eklemek için yalnızca fabrikaya bir `case` eklenir.
- `AnnouncementService` ve `NotificationService` somut sınıfları hiç bilmez, yalnızca `IAnnouncement` ve `INotification` interface'leriyle çalışır.

**`AnnouncementParameters` — Parameter Object:**
Factory metodu imzasını genişletmeden yeni parametreler taşıyabilmek için Parameter Object kalıbı kullanılmıştır. Init-only property'ler sayesinde nesne oluşturulunca değişmez (immutability).

---

### 2.3 Singleton Pattern

**Sınıf:** `AppLogger`

**Neden Singleton Pattern Kullanıldı?**

Logger; tüm katmanların (Domain, Application, Infrastructure, Presentation) eriştiği çapraz-kesim (cross-cutting concern) niteliğinde bir bileşendir. Birden fazla logger örneği olsaydı:
- Farklı log kaynakları birbiriyle çakışırdı (aynı anda konsola yazan iki logger).
- Log listesi birleşik değil dağınık olurdu; tüm kayıtlara toplu erişim imkânsızlaşırdı.
- Her bileşen kendi logger nesnesini taşıyarak gereksiz bellek kullanımına yol açardı.

**Thread-Safety Yaklaşımı:**
```csharp
private static readonly Lazy<AppLogger> _instance =
    new(() => new AppLogger(), isThreadSafe: true);
```
`Lazy<T>` ile CLR garantili tek örnekleme sağlanır; Double-checked locking boilerplate'i gerekmez. `Log()` metodu ise `lock(_syncLock)` ile thread-safe olarak koruma altına alınmıştır.

**Tasarım Kararları:**
- `sealed class`: Alt sınıf türetilerek Singleton kırılmasının önüne geçilir.
- `private constructor`: `new AppLogger()` derleme zamanında hata verir.
- `Instance` property: Tek erişim noktası; tüm katmanlar `AppLogger.Instance.Log(...)` ile kullanır.

---

## 3. Katmanlı Mimari Neden Tercih Edildi?

Katmanlı mimari, sorumlulukları açık sınırlarla ayırır. Bu proje dört katmanla yapılandırılmıştır:

**Domain Katmanı** iş mantığının çekirdeğidir; interface'ler, entity'ler, duyuru modelleri, Observer ve Factory yapıları burada yaşar. Hiçbir altyapı bağımlılığı taşımaz; dolayısıyla test edilmesi en kolay katmandır.

**Application Katmanı** use case akışlarını orkestre eder. `AnnouncementService.CreateAndPublish()` metodu, Factory → Observer → Notification zincirini tek bir işlem olarak birleştirir. Presentation katmanı domain detaylarını bu servis üzerinden tüketir.

**Infrastructure Katmanı** gerçek dış dünya bağımlılıklarını (loglama, bildirim kanalları) barındırır. `EmailNotification`, `SMSNotification`, `PushNotification` ve `AppLogger` burada tanımlıdır. Gerçek bir SMTP veya SMS API entegrasyonu bu katmanda yapılır; domain kodu etkilenmez.

**Presentation Katmanı** `Program.cs`'den ibarettir ve Composition Root rolündedir. Tüm bağımlılıklar burada oluşturulur; servisler, publisher ve kullanıcı nesneleri tek noktada kurulur.

---

## 4. SOLID Prensiplerinin Uygulandığı Noktalar

**S — Single Responsibility Principle:**
Her sınıfın tek bir değişme nedeni vardır.
- `AnnouncementPublisher` → Observer listesi yönetimi ve Notify.
- `NotificationService` → Bildirim kanalına gönderim orkestrasyonu.
- `AppLogger` → Log kaydı tutma ve raporlama.
- `ExamAnnouncement` → Yalnızca sınav duyurusu verisi.

**O — Open/Closed Principle:**
- Yeni duyuru tipi eklemek için: `AnnouncementType` enum'a değer eklenir, `AnnouncementFactory`'ye bir `case` yazılır. Var olan kod değişmez.
- Yeni bildirim kanalı eklemek için: `INotification` implement eden yeni sınıf yazılır, `NotificationFactory`'ye case eklenir.
- Yeni kullanıcı tipi eklemek için: `IUserObserver` implement eden yeni sınıf yazılır; `AnnouncementPublisher` değişmez.

**L — Liskov Substitution Principle:**
- `Student` ve `Teacher`, `User` yerinde kullanılabilir; `IUserObserver` gerektiren her yerde `User` alt sınıfları çalışır.
- `EmailNotification`, `SMSNotification`, `PushNotification` birbirinin yerine geçebilir; `INotification.Send()` kontratını eksiksiz uygular.

**I — Interface Segregation Principle:**
Dört ayrı interface, net sorumluluk sınırları çizer:
- `IAnnouncement` → Duyuru veri kontratı.
- `IUserObserver` → Observer kontratı.
- `INotification` → Bildirim gönderim kontratı.
- `IAnnouncementPublisher` → Subject kontratı.

**D — Dependency Inversion Principle:**
- `AnnouncementService` somut sınıflara değil `IUserObserver`, `IAnnouncement` interface'lerine bağımlıdır.
- `NotificationService`, `INotification` ve `IUserObserver` üzerinden çalışır.
- `AnnouncementPublisher`, `IUserObserver` listesi tutar; `Student` veya `Teacher` hiç görmez.
- Tüm bağımlılıklar constructor aracılığıyla dışarıdan enjekte edilir (Constructor Injection).

---

## 5. Çalışma Senaryosu Özeti

| Adım | Eylem | Kullanılan Desen |
|------|-------|-----------------|
| 1 | Kullanıcılar oluşturulur (Student, Teacher) | OOP / Inheritance |
| 2 | Kullanıcılar Publisher'a abone edilir | Observer (Subscribe) |
| 3 | ExamAnnouncement parametreleri hazırlanır | Parameter Object |
| 4 | `AnnouncementFactory.Create()` çağrılır | Factory |
| 5 | `AnnouncementPublisher.Notify()` çağrılır | Observer (Notify) |
| 6 | Her Observer `Update()` metoduyla bilgilendirilir | Observer (polimorfizm) |
| 7 | `NotificationFactory.Create(channel)` çağrılır | Factory |
| 8 | `INotification.Send()` konsola bildirim yazar | Strategy (via Factory) |
| 9 | `AppLogger.Instance.Log()` tüm adımları kayıt altına alır | Singleton |
| + | Buse abonelikten çıkar; sonraki duyurular 4 kişiye gider | Observer (Unsubscribe) |

---

## 6. Derleme ve Çalıştırma

```bash
# .NET 8 SDK gereklidir
cd SmartCampusSystem
dotnet run
```

UML diyagramları `UML/` klasöründeki `.puml` dosyalarından [PlantUML](https://plantuml.com) veya VS Code PlantUML eklentisi ile görüntülenebilir.
