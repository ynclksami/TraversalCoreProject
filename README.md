# 🌍 Traversal | Tur ve Rezervasyon Platformu

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0078D4?style=for-the-badge)
![EF Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)
![MediatR](https://img.shields.io/badge/MediatR-CQRS-7B1FA2?style=for-the-badge)

## 📌 Proje Hakkında

Bu projeyi, Murat Yücedağ’ın YouTube kanalında yayımladığı **Traversal Rezervasyon** eğitimindeki örnek uygulamayı adım adım takip ederek geliştirdim.

Traversal, ziyaretçilerin tur rotalarını ve rehberleri inceleyebildiği, üyelerin ise rezervasyon talebi oluşturup taleplerini takip edebildiği bir seyahat uygulamasıdır. Yönetim paneli üzerinden rotalar, rehberler, rezervasyonlar, yorumlar ve duyurular yönetilebilir.

Projede ziyaretçi, üye ve yönetici ekranlarını `ShowCase`, `Member` ve `Admin` alanlarında düzenledim. Tur rotaları için CQRS, rehber işlemleri için MediatR örnekleri uyguladım. Çözümde ayrıca ayrı bir ASP.NET Core Web API projesi bulunur.

## ✨ Proje Özellikleri

| Modül | Açıklama |
| --- | --- |
| 🗺️ Tur Rotaları | Tur seçeneklerinin ve rota detaylarının ziyaretçilere sunulması |
| 🧭 Rehber Yönetimi | Rehber bilgilerinin görüntülenmesi ve yönetim panelinden düzenlenmesi |
| 📅 Rezervasyon | Üyelerin rezervasyon talebi oluşturması ve kayıtların yönetim panelinden takibi |
| 👤 Kullanıcı ve Roller | Üye hesapları, oturum işlemleri ve rol yönetimi |
| 💬 Yorum ve İletişim | Yorumların ve iletişim formundan gelen mesajların yönetimi |
| 📢 Duyuru ve Bülten | Duyuru ve bülten aboneliği modülleri |
| 📊 Raporlama | Excel ve PDF raporları için yönetim ekranları |
| 🔌 API Örnekleri | Otel arama, döviz kuru ve film verileriyle çalışan API tüketim örnekleri |

## 🧱 Proje Yapısı

| Proje | Sorumluluğu |
| --- | --- |
| `TraversalCoreProject` | MVC arayüzü, Admin/Member/ShowCase alanları, ViewComponent’ler ve CQRS örnekleri |
| `TraversalCoreApi` | Ayrı ASP.NET Core Web API uygulaması |
| `BusinessLayer` | İş kuralları ve uygulama servisleri |
| `DataAccessLayer` | Entity Framework Core ile veritabanı erişimi |
| `EntityLayer` | Rota, rehber, rezervasyon ve kullanıcı gibi uygulama varlıkları |
| `DTOLayer` | Katmanlar arasında taşınan veri modelleri |

## 🛠️ Kullanılan Teknolojiler

- **C# ve .NET 8** ile uygulama geliştirme
- **ASP.NET Core MVC, Razor ve MVC Areas** ile ziyaretçi, üye ve yönetim ekranları
- **ASP.NET Core Web API** ile ayrı API projesi
- **Entity Framework Core ve SQL Server** ile veri erişimi
- **ASP.NET Core Identity** ile kullanıcı ve rol yönetimi
- **CQRS ve MediatR** ile komut ve sorgu örnekleri
- **AutoMapper ve FluentValidation** ile model eşleştirme ve veri doğrulama
- **ClosedXML, EPPlus ve iTextSharp** ile Excel ve PDF işlemleri
- **MailKit ve Serilog** ile e-posta ve günlükleme işlemleri

## 🚀 Yerelde Çalıştırma

1. Repoyu klonlayın.

   ```bash
   git clone https://github.com/ynclksami/TraversalCoreProject.git
   ```

2. `TraversalCoreProject.sln` dosyasını Visual Studio’da açın. .NET 8 SDK’nın kurulu olduğundan emin olun ve NuGet paketlerini geri yükleyin.
3. SQL Server bağlantısını yerel ortamınıza göre düzenleyin ve uygulamanın veritabanı şemasını hazırlayın.
4. `TraversalCoreProject` projesini başlangıç projesi olarak seçip çalıştırın.
5. Yerel API’ye bağlı ekranları kullanırken `TraversalCoreApi` projesini de başlatın. Dış API ve e-posta örnekleri için ilgili servis ayarlarını kendi ortamınızda yapılandırın.
