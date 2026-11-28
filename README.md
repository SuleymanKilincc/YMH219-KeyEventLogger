# YMH219 – Key Event Logger (Eğitsel)

Klavye olaylarının (KeyDown, KeyPress, KeyUp) Windows Forms'ta nasıl yakalandığını ve
işlendiğini gösteren eğitsel bir uygulama. Uygulama **yalnızca kendi penceresi aktifken**
basılan tuşları, zaman bilgisiyle birlikte listeler. İsteğe bağlı olarak kayıtlar yerel bir
`.txt` dosyasına kaydedilebilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

> **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**.
> Global keyboard hook kullanmaz, arka planda veya gizli çalışmaz, başlangıçta otomatik açılmaz,
> başka uygulamalardan veri toplamaz ve hiçbir veriyi ağ üzerinden göndermez. Windows klavye
> olaylarını yalnızca o an aktif olan pencereye ilettiği için, pencere arka plandayken hiçbir
> tuş yakalanmaz; bu durum göstergede turuncu renkle belirtilir.

## Ekran görüntüleri

| Kayıt açık | İstatistik ve filtre |
|---|---|
| ![Kayıt](docs/screenshots/01-kayit.png) | ![İstatistik](docs/screenshots/02-istatistik-filtre.png) |

## Kullanılan teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms: `KeyDown` / `KeyPress` / `KeyUp` olayları, `KeyPreview`, `ListBox`, `DateTimePicker`, `SaveFileDialog`
- `System.IO`: `StreamWriter` ile `.txt` dosyasına yazma
- LINQ: istatistik (`GroupBy`) ve saat aralığı filtresi (`Where`)
- Harici NuGet paketi **yok**

## Kurulum ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir).

**Visual Studio ile:** `KeyEventLogger.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırından:**

```powershell
git clone https://github.com/SuleymanKilincc/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

## Kullanım

1. **▶ Başlat** ile kaydı açın. Gösterge kırmızı olur: *KAYIT AÇIK — tuşlar yakalanıyor*.
2. Soldaki deneme alanına yazın. Her tuş, saat (milisaniyeye kadar), olay türü, tuş adı,
   üretilen karakter ve Ctrl/Shift/Alt bilgisiyle listeye eklenir.
3. **■ Durdur** ile kaydı kapatın; bu sırada basılan tuşlar kaydedilmez.
4. **Temizle** listeyi ve deneme alanını boşaltır.
5. **.txt Kaydet** kayıtları seçtiğiniz bir metin dosyasına yazar.

## Özellikler

- Uygulama aktifken basılan tuşların adı ve zamanı `ListBox` üzerinde gösterilir
- Başlat / Durdur ile kayıt kontrolü, Temizle ile listeyi silme
- Kayıtları `.txt` dosyasına kaydetme (dosya yazılamazsa hata mesajı, uygulama kapanmaz)
- Renkli kayıt göstergesi: **gri** = kapalı, **kırmızı** = açık, **turuncu** = açık ama pencere arka planda
- `KeyPress` ile üretilen karakter (Türkçe `ş`, `ğ` dahil) ilgili `KeyDown` satırına eklenir
- İsteğe bağlı olarak `KeyUp` olaylarını da kaydetme
- **İstatistik:** toplam tuş basışı ve en sık kullanılan 5 tuş
- **Filtre:** kayıtları saat aralığına göre süzme

## Proje yapısı ve sınıf tasarımı

```
KeyEventLogger/
├── Models/TusKaydi.cs          # tek olay: Zaman, Olay (enum), Tus, Ctrl/Shift/Alt, Karakter
├── Services/TusKaydedici.cs    # kayıt açık/kapalı durumu, List<TusKaydi>, istatistik, filtre, olaylar
├── Services/KayitDosyasi.cs    # kayıtları .txt'ye yazar (StreamWriter)
├── AnaForm.cs                  # klavye olayları → kaydedici; kaydedici olayları → ekran
├── AnaForm.Designer.cs         # form tasarımı (Visual Studio Designer)
└── Program.cs
```

- **`TusKaydi`**: değiştirilemeyen (yalnızca `get`) özellikler; okunur tuş adı (`TusAdi`) ve
  tek satırlık gösterim (`ToString()` override) sınıfın kendisinde.
- **`TusKaydedici`**: listeyi kapsüller (dışarıya `IReadOnlyList`), kayıt kapalıyken gelen olayları
  yok sayar. `DurumDegisti`, `KayitEklendi`, `Temizlendi` olaylarıyla formu bilgilendirir.
- **`AnaForm`**: `KeyPreview = true` sayesinde, odak hangi kontrolde olursa olsun tuş olayları
  önce formun `KeyDown` / `KeyPress` / `KeyUp` metotlarına gelir.

## Bilinen sınırlamalar / geliştirme notları

- `Ctrl+A` gibi bazı kısayolları metin kutusu kendisi işlediği için bu tuş kombinasyonunun
  harf kısmı listeye düşmeyebilir (yalnızca `Ctrl` görünür).
- Deneme alanında kopyala/yapıştır kısayolları kapalıdır; yapıştırılan metin tuş olayı üretmez.
- `Tab` tuşu deneme alanı odaktayken yakalanır; diğer kontroller odaktaysa Windows onu
  odak değiştirmek için kullanır.
- Kayıtlar yalnızca bellekte tutulur; uygulama kapanınca silinir (isterseniz önce `.txt` olarak kaydedin).
- Filtre saatleri bugünün tarihiyle değerlendirilir (gece yarısını aşan oturumlar için uygun değildir).

## Öğrenci

- **Ad Soyad:** Süleyman Kılınç
- **Öğrenci No:** 250541031
