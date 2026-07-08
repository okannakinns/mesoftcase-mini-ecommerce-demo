# MesoftCase Mini E-Ticaret Demo 🛒

MesoftCase, konfigüre edilebilir dizüstü bilgisayar ürünleri üzerinden çalışan, **ASP.NET Core MVC** ile geliştirilmiş mini bir e-ticaret case projesidir. Projenin amacı gerçek ödeme veya üyelik sistemi kurmak değil; ürün listeleme, varyant seçimi, güvenli sepet yönetimi, lokalizasyon, responsive arayüz ve temiz katmanlı mimariyi anlaşılır bir örnek üzerinde göstermektir.

Bu proje özellikle şu fikre dayanır: **ticari kararların doğruluk kaynağı her zaman server tarafıdır**. İstemciden gelen fiyat, stok, ürün adı veya toplam tutar gibi verilere güvenilmez.

## İçindekiler 📚

- [Case Özeti](#case-özeti-)
- [Öne Çıkan Özellikler](#öne-çıkan-özellikler-)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler-)
- [Mimari Yapı](#mimari-yapı-)
- [Sepet Güvenliği](#sepet-güvenliği-)
- [Lokalizasyon](#lokalizasyon-)
- [Katalog ve Arama Deneyimi](#katalog-ve-arama-deneyimi-)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma-)
- [Testler](#testler-)
- [Proje Yapısı](#proje-yapısı-)
- [Kapsam Dışı Bırakılanlar](#kapsam-dışı-bırakılanlar-)
- [Tasarım Yaklaşımı](#tasarım-yaklaşımı-)
- [Geliştirme Notları](#geliştirme-notları-)

## Case Özeti 🎯

Bu case, küçük ama gerçekçi bir mini e-ticaret senaryosunu ele alır:

- Kullanıcı ürünleri listeler.
- Arama ve filtreleme yapar.
- Ürün detayında renk, bellek ve depolama varyantlarını seçer.
- Seçilen varyanta göre fiyat, görsel, stok ve konfigürasyon bilgileri güncellenir.
- Ürünü sepete ekler.
- Sepette adet günceller, ürün kaldırır veya sepeti temizler.
- Ödeme entegrasyonu olmadan **satın al** butonuna basarak simüle edilmiş başarılı satın alma akışını tamamlar.
- Satın alma sonrası stok, uygulama çalıştığı süreç içinde düşürülür.

Bu yüzden proje, ödeme altyapısı yerine **ürün-varyant-sepet güvenliği** ve **kullanıcı deneyimi** üzerine odaklanır.

## Öne Çıkan Özellikler ✨

- 🛍️ Ürün listeleme ve ürün detay sayfası
- 🔎 Arama, kategori, renk, bellek, depolama ve stok filtreleri
- ♾️ Scroll ile tetiklenen lazy loading / infinite scroll
- 📦 Ürünlerin 6'şar 6'şar yüklenmesi
- 🧩 Renk ve donanım varyant seçimi
- 💰 Seçili varyanta göre server kaynaklı fiyat gösterimi
- 🖼️ Varyanta göre ürün görseli güncelleme
- 🛒 Session tabanlı güvenli sepet
- 🔐 Anti-forgery korumalı POST işlemleri
- ✅ Result / Error modeli ile okunabilir iş sonucu yönetimi
- 🌍 Türkçe ve İngilizce lokalizasyon
- 🧭 SEO dostu slug URL yapısı
- 🎉 Sepete ekleme sonrası aynı sayfada kalıp animasyonlu geri bildirim
- 🧾 Simüle satın alma başarı ekranı
- 📉 Satın alma sonrası stoktan düşme
- 📱 Mobil, tablet ve desktop uyumlu responsive tasarım
- 🧪 Application katmanında iş kurallarını test eden xUnit testleri

## Kullanılan Teknolojiler 🧰

| Teknoloji | Kullanım Amacı |
| --- | --- |
| .NET 10 | Uygulama runtime ve proje hedef framework'ü |
| ASP.NET Core MVC | Controller, Razor View ve server-side rendering |
| Razor Views | Ürün, sepet, layout ve partial view ekranları |
| ViewComponent | Header, footer, script ve sepet badge parçaları |
| Bootstrap 5 | Responsive temel grid ve yardımcı stiller |
| Vanilla JavaScript | Ürün varyant seçimi, sepet etkileşimleri ve lazy loading |
| JSON Data Source | Veritabanı kurmadan demo ürün kataloğu |
| ASP.NET Core Session | Anonim kullanıcı sepeti |
| IStringLocalizer / RESX | UI metinlerinin tr-TR ve en-US karşılıkları |
| DictionaryAppLocalizer | MessageType tabanlı operasyon mesajları |
| xUnit | Application katmanı unit testleri |

## Mimari Yapı 🏗️

Proje, **Clean Architecture Lite + Feature-Based MVC** yaklaşımıyla tasarlanmıştır.

Buradaki "Lite" ifadesi bilinçli bir tercihtir: Case küçük olduğu için tam kapsamlı enterprise Clean Architecture şablonları, gereksiz abstraction katmanları veya over-engineering eklenmemiştir. Bunun yerine bağımlılık yönü temiz tutulmuş, iş kuralları Application katmanında toplanmış ve Web tarafı feature bazlı organize edilmiştir.

Kısaca:

- **Clean Architecture Lite**: Domain ve Application merkezde kalır; Infrastructure ve Web dış katmanlardır.
- **Feature-Based MVC**: Web projesinde Products, Cart, Common ve Layout gibi feature klasörleri altında controller, request ve view model'ler birlikte gruplanır.
- **Tek uygulama / monolith deployment**: Proje microservice değildir; tek ASP.NET Core MVC uygulaması olarak çalışır.

```text
Domain  <-  Application  <-  Infrastructure  <-  Web
```

### Katmanlar

| Katman | Sorumluluk |
| --- | --- |
| `MesoftCase.Domain` | Product, ProductVariant ve CartItem gibi saf domain modelleri |
| `MesoftCase.Application` | Use case servisleri, DTO'lar, iş kuralları, Result/Error modeli |
| `MesoftCase.Infrastructure` | JSON ürün repository'si ve SessionCartStore implementasyonu |
| `MesoftCase.Web` | Feature-based MVC controller'lar, request/view model'ler, Razor view'lar, ViewComponent'ler ve static asset'ler |
| `MesoftCase.Application.Tests` | Sepet ve ürün iş kurallarını test eden unit testler |

### Feature-Based Web Organizasyonu 🧩

Web katmanında teknik türlere göre devasa klasörler yerine, ilgili parçalar feature altında gruplanır:

```text
src/MesoftCase.Web/
  Features/
    Products/
      ProductsController.cs
      Requests/
      ViewModels/
    Cart/
      CartController.cs
      Requests/
      ViewModels/
    Common/
    Layout/
```

Bu sayede ürün, sepet, ortak hata/kültür yönetimi ve layout parçaları kendi bağlamlarında daha okunabilir durur.

### Neden Bu Mimari? 🤔

- Controller'lar ince kalır.
- Fiyat, stok, varyant sahipliği ve sepet birleştirme kuralları Application katmanında yönetilir.
- Session erişimi controller içine yayılmaz.
- UI, iş kuralı detaylarını bilmeden servis sonuçlarını kullanır.
- Web katmanında dosyalar feature bazlı gruplandığı için bakım kolaylaşır.
- Test edilebilirlik artar.
- Case kapsamı büyümeden temiz bir yapı korunur.

## Sepet Güvenliği 🔐

Bu projedeki en kritik alan sepet güvenliğidir.

İstemciden sadece şu bilgiler kabul edilir:

```text
ProductId
VariantId
Quantity
```

İstemciden gelen şu verilere güvenilmez:

- Ürün adı
- Fiyat
- Stok
- Toplam tutar
- Varyant açıklaması
- Sepet satırı toplamı

Her sepet işleminde server tarafında şu kontroller yapılır:

- Ürün gerçekten var mı?
- Varyant gerçekten var mı?
- Varyant ilgili ürüne mi ait?
- Miktar minimum ve maksimum sınırlar içinde mi?
- Stok yeterli mi?
- Aynı varyant sepette varsa toplam miktar stok üstüne çıkıyor mu?
- Manipüle edilmiş ProductId / VariantId gönderilmiş mi?

Sepet state'i sadece `ICartStore` ve `SessionCartStore` üzerinden yönetilir. Controller içinde doğrudan `Session` erişimi veya fiyat hesaplama yapılmaz.

Session cookie ayarları:

- `HttpOnly`
- `SameSite=Lax`
- `IsEssential=true`
- `IdleTimeout=30 dakika`

POST işlemleri anti-forgery token ile korunur.

## Lokalizasyon 🌍

Uygulama iki dili destekler:

- `tr-TR`
- `en-US`

Lokalizasyon iki ayrı ihtiyaç için ayrılmıştır:

### UI Metinleri

Sayfa başlıkları, butonlar, filtre etiketleri, kategori adları ve açıklayıcı ekran metinleri `.resx` dosyalarından gelir.

```text
src/MesoftCase.Web/Resources/SharedResource.tr-TR.resx
src/MesoftCase.Web/Resources/SharedResource.en-US.resx
```

Razor tarafında kullanım örneği:

```cshtml
@Localizer["CatalogSearchButton"]
```

### Operasyon Mesajları

Sepete ekleme, stok hatası, satın alma başarısı veya validasyon hataları gibi mesajlar `MessageType` enum'u üzerinden yönetilir.

```csharp
MessageType.CartInsufficientStock
MessageType.CartAdded
MessageType.PurchaseSucceeded
```

Bu yaklaşım sayesinde UI metinleri şişkin bir enum'a taşınmaz; sadece error/success gibi operasyonel mesajlar `MessageType` ile yönetilir.

## Katalog ve Arama Deneyimi 🔎

Katalog ekranı kullanıcıya sade ve hızlı bir arama deneyimi sunar.

Filtrelenebilir alanlar:

- Arama metni
- Kategori
- Renk
- Bellek
- Depolama
- Stokta olanlar
- Sıralama

Filtre uygulandıktan sonra aktif filtreler chip olarak gösterilir. Kullanıcı her chip üzerindeki çarpı ile ilgili filtreyi tek tek kaldırabilir.

Sayfalama klasik `1, 2, 3` butonlarıyla yapılmaz. Bunun yerine:

- İlk yüklemede 6 ürün gelir.
- Kullanıcı aşağı indikçe lazy loading tetiklenir.
- Yeni ürünler yüklenirken animasyon gösterilir.
- Her istek yine 6 ürün döndürür.
- `pageSize` query parametresi manipüle edilse bile katalog 6'lı yükleme davranışını korur.

## Kurulum ve Çalıştırma 🚀

### Gereksinimler

- .NET 10 SDK
- Modern bir tarayıcı

### 1. Bağımlılıkları Yükle

```bash
dotnet restore
```

### 2. Build Al

```bash
dotnet build MesoftCase.sln
```

### 3. Testleri Çalıştır

```bash
dotnet test MesoftCase.sln
```

### 4. Uygulamayı Başlat

```bash
dotnet run --project src/MesoftCase.Web
```

Alternatif olarak belirli bir URL ile çalıştırmak için:

```bash
dotnet run --project src/MesoftCase.Web --urls http://127.0.0.1:5000
```

Tarayıcıdan aç:

```text
http://127.0.0.1:5000/products?culture=tr-TR
```

İngilizce görünüm için:

```text
http://127.0.0.1:5000/products?culture=en-US
```

## Testler 🧪

Test projesi:

```text
tests/MesoftCase.Application.Tests
```

Testlerde özellikle Application katmanındaki iş kuralları hedeflenir:

- Geçersiz ürün
- Geçersiz varyant
- Varyant-ürün uyuşmazlığı
- Sıfır veya negatif adet
- Stok üstü adet
- Aynı varyant eklendiğinde satır birleştirme
- Sepet güncelleme kuralları
- Ürün arama ve sayfalama davranışları

Çalıştırma:

```bash
dotnet test MesoftCase.sln
```

## Proje Yapısı 🗂️

```text
MesoftCase.sln
src/
  MesoftCase.Domain/
    Products/
    Cart/
  MesoftCase.Application/
    Products/
    Cart/
    Common/
      Results/
      Messages/
      Pagination/
  MesoftCase.Infrastructure/
    Products/
    Cart/
    Serialization/
  MesoftCase.Web/
    Features/
      Products/
      Cart/
      Common/
      Layout/
    Views/
    Resources/
    Data/
      products.json
    wwwroot/
      css/
      js/
      images/
tests/
  MesoftCase.Application.Tests/
```

## Kapsam Dışı Bırakılanlar 🚫

Bu case bilinçli olarak küçük tutulmuştur. Aşağıdaki teknolojiler veya özellikler eklenmemiştir:

- Authentication / üyelik
- JWT
- Gerçek ödeme entegrasyonu
- EF Core
- Veritabanı
- Redis
- RabbitMQ
- Docker
- Admin paneli
- Microservice mimarisi
- CQRS
- Gerçek stok concurrency yönetimi

Bu kararların nedeni case'in odağını dağıtmamaktır. Proje; güvenli sepet, ürün-varyant doğrulaması, temiz mimari ve kaliteli kullanıcı deneyimini göstermeye odaklanır.

## Tasarım Yaklaşımı 🎨

Arayüzde amaç premium, sade ve güven veren bir mini e-ticaret hissi oluşturmaktır.

Tasarım prensipleri:

- Nötr renk paleti
- Temiz kart yapıları
- Büyük ve anlaşılır ürün görselleri
- Net seçili durumlar
- Görünür focus state'leri
- Responsive grid
- Mobilde taşmayan form ve sepet satırları
- Abartılı neon, yoğun glow veya oyun arayüzü hissinden kaçınma

Erişilebilirlik için:

- Semantic HTML kullanılır.
- Form kontrollerinde label ve validation alanları bulunur.
- Geri bildirimler `aria-live` alanlarıyla desteklenir.
- Klavye ile seçim yapılabilir.
- Renk kontrastı korunur.

## Satın Alma Akışı 🧾

Projede gerçek ödeme yoktur. Ancak kullanıcı deneyimini tamamlamak için sepette **Satın Al** butonu bulunur.

Bu butona basıldığında:

- Sepet server tarafında tekrar doğrulanır.
- Stok değişmişse kullanıcı uyarılır.
- Her şey uygunsa satın alma başarılı kabul edilir.
- Sepet temizlenir.
- Satın alınan adetler uygulama süreci içinde stoktan düşer.
- Kullanıcı başarı ekranı görür.

Bu davranış demo amaçlıdır; uygulama yeniden başlatıldığında JSON katalog başlangıç durumundan okunur.

## Geliştirme Notları 📝

- Ürün verisi `src/MesoftCase.Web/Data/products.json` içindedir.
- Katalogda 12 ürün ve 28 varyant bulunur.
- Ürün URL'leri slug tabanlıdır.
- GUID ile gelen eski ürün linkleri slug URL'ye yönlendirilebilir.
- Layout; header, footer ve scripts ViewComponent'lerine bölünmüştür.
- Client JavaScript sadece progressive enhancement için kullanılır.
- İş kuralları Application katmanında kalır.

## Kısa Değerlendirme ✅

MesoftCase, küçük bir e-ticaret uygulamasında en çok hata yapılabilecek alanlara odaklanır:

- Sepet güvenliği
- Server-side doğrulama
- Varyant-fiyat-stok bütünlüğü
- Sade ama okunabilir mimari
- Lokalizasyon
- Responsive ve erişilebilir UI
- Test edilebilir iş kuralları

Bu nedenle proje, sadece çalışan bir demo değil; aynı zamanda case gereksinimlerini teknik olarak savunulabilir bir yapıyla karşılayan kompakt bir örnektir.
