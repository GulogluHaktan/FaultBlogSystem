# FaultBlogSystem

ASP.NET Core MVC ile geliştirilmiş, blog paylaşımı ve araç arıza takibini tek uygulamada birleştiren monolith web uygulaması.

## Özellikler

- Cookie Authentication ve `PasswordHasher<User>` ile güvenli hesap yönetimi
- `User`, `Moderator`, `Admin` rolleriyle erişim kontrolü
- Anonim blog okuma; giriş yapan kullanıcılar için blog paylaşımı ve yorumlar
- Kullanıcıya ait arıza takibi; Moderator/Admin için kapatma ve bildirim gönderimi
- Admin kullanıcı yönetimi, rol değiştirme ve veri koruyan hesap pasifleştirme
- SQLite + EF Core migration yapısı ve araç parçası autocomplete/chip alanı
- Gri/beyaz Bootstrap tabanlı responsive arayüz, harici CSS ve JavaScript

## Gereksinimler

- .NET 10 SDK
- ASP.NET Core Runtime 10

Yerel ortamınızda EF Core komut satırı aracı proje tool manifest'i üzerinden yüklenir.

## Kurulum ve Çalıştırma

```bash
dotnet restore
dotnet tool restore
dotnet ef database update
dotnet run
```

Uygulama `appsettings.json` içinde tanımlı aşağıdaki SQLite bağlantısını kullanır:

```json
"DefaultConnection": "Data Source=faultblog.db"
```

## Development Örnek Kullanıcıları

Uygulama yalnız `Development` ortamında ilk başlangıçta örnek hesapları idempotent biçimde oluşturur. Parolalar veritabanında hashlenmiş olarak tutulur.

| Rol | E-posta | Parola |
| --- | --- | --- |
| Admin | `admin@test.com` | `Admin123!` |
| Moderator | `moderator@test.com` | `Moderator123!` |
| User | `user@test.com` | `User123!` |

Production ortamında varsayılan kullanıcı seed edilmez; veritabanı şeması yayınlama sırasında EF migration ile uygulanmalıdır.

## Yapı

- `Data/`: EF Core `ApplicationDbContext` ve migration dosyaları
- `Models/`, `Enums/`, `ViewModels/`: domain ve form modelleri
- `Services/`: kimlik doğrulama, blog, arıza, bildirim ve yönetim iş kuralları
- `Controllers/`, `Views/`: MVC HTTP ve ekran katmanı
- `wwwroot/css`, `wwwroot/js`: tema ve autocomplete/chip davranışı

Tüm veri değiştiren MVC formları anti-forgery korumalıdır. Kullanıcı arıza erişimi servis katmanında sahiplik filtresiyle sınırlandırılır; admin hesabının yanlışlıkla son yönetici erişimini kaldırmasına izin verilmez.
