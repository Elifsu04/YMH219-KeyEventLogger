# YMH219-KeyEventLogger

Nesne Tabanlı Programlama (YMH219) dersi için geliştirilmiş **eğitsel** bir klavye olay kaydedici. Klavye olaylarının (KeyDown / KeyUp) nasıl yakalandığını ve olay bilgilerinin uygulama içinde nasıl işlendiğini gösterir.

**Öğrenci:** Elif su KANSU

**Öğrenci No:** 250541004

## Kapsam ve Güvenlik Sınırı

Bu uygulama gerçek bir sistem keyloggerı **değildir**:

- Yalnızca **kendi penceresi aktifken** yapılan tuş girişlerini yakalar (`KeyPreview` + form olayları).
- Global keyboard hook kullanılmaz.
- Gizli / arka plan çalışması ve başlangıçta otomatik çalışma yoktur.
- Parola veya kimlik bilgisi yakalama, başka uygulamalardan veri toplama yoktur.
- Kayıtlar hiçbir zaman ağ üzerinden gönderilmez; yalnızca kullanıcı isterse yerel `.txt` dosyasına yazılır.
- Kayıt durumu arayüzde her zaman açıkça gösterilir (**KAYIT AÇIK / KAYIT KAPALI**).

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- Visual Studio 2026
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/Elifsu04/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.csproj` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın (veya terminalde `dotnet run`).

Gereksinim: Windows ve .NET 10 SDK.

## Kullanım

1. **Başlat**'a basın; üstteki gösterge yeşil **KAYIT AÇIK** olur.
2. Test alanına yazın; her tuş zaman bilgisiyle listede görünür.
3. **Durdur** ile kaydı durdurun (gösterge kırmızı **KAYIT KAPALI** olur).
4. **Temizle** ile ekrandaki kayıtları silin.
5. **Kaydet (.txt)** ile kayıtları bir metin dosyasına yazın.

## Temel Özellikler

- Basılan tuş adı, değiştirici tuşlar (Ctrl/Shift/Alt) ve tarih-saat (milisaniyeli) bilgisi
- Başlat / Durdur / Temizle butonları
- `SaveFileDialog` ve `StreamWriter` ile `.txt` dosyasına kaydetme, hata yönetimi
- Kayıt durumu göstergesi
- İsteğe bağlı: KeyUp kaydı, toplam tuş sayısı ve en sık kullanılan 5 tuşun istatistiği
- Basılı tutulan tuşun otomatik tekrarları tek kayıt olarak sayılır

## Sınıf Yapısı

| Sınıf | Görev |
|---|---|
| `KeyLogEntry` | Tek bir tuş olayı kaydı (zaman, tür, tuş, değiştiriciler) |
| `KeyLogger` | Kayıt durumu, kayıt listesi, istatistik, dosyaya yazma; olaylarla (event) formu bilgilendirir |
| `MainForm` | Arayüz ve klavye olayları (`OnKeyDown`, `OnKeyUp`) |

## Ekran Görüntüleri

![Kayıt kapalı](screenshots/kayit-kapali.png)
![Kayıt açık ve tuş listesi](screenshots/kayit-acik.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Sistem tuşları (ör. Windows tuşu, bazı Alt kombinasyonları) Windows tarafından yakalandığı için kaydedilmeyebilir.
- Tarih/saat aralığına göre filtreleme eklenmemiştir.
