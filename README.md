# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen bu Windows Forms uygulaması, kullanıcının seçtiği kaynak ve hedef diller arasında metin çevirisi yapar. Çeviri istekleri arayüzü dondurmadan `HttpClient` ve `async/await` ile gönderilir, dönen JSON yanıtı `System.Text.Json` ile ayrıştırılır ve ağ/girdi hataları kullanıcıya anlaşılır mesajlarla bildirilir. Servis olarak ücretsiz ve API anahtarı gerektirmeyen **MyMemory Translation API** tercih edilmiştir.

## Kullanılan Teknolojiler ve NuGet Paketleri
- **Dil ve Çatı:** C#, .NET (Windows Forms)
- **Geliştirme Ortamı:** Visual Studio
- **Ağ ve JSON:** `System.Net.Http.HttpClient`, `System.Text.Json`
- **Harici NuGet Paketi:** Yok (standart .NET kütüphaneleri kullanılmıştır)

## Kurulum ve Çalıştırma Adımları
Depoyu bilgisayarına klonla veya ZIP olarak indir:
   ```bash
   git clone [https://github.com/](https://github.com/)<kullanici-adi>/YMH219-Translator.git
   ```

1. Çözüm (.sln) veya proje (.csproj) dosyasını Visual Studio ile aç.

2. Gerekirse hedef .NET sürümünü kontrol edip Build > Build Solution (Ctrl + Shift + B) ile projeyi derle.

3. F5 (veya Start Without Debugging) tuşuna basarak uygulamayı çalıştır; kaynak dili, hedef dili ve çevrilecek metni girip Çevir butonuna tıkla.

## Uygulamanın Temel Özellikleri
- Kaynak ve hedef dil seçimi (tr, en, de, fr, es, it, ja) ve çok satırlı metin girişi/çıkışı

- CeviriServisi sınıfı üzerinden paylaşılan HttpClient ile asenkron (async/await) API çağrısı ve CancellationToken desteği

- İstek sürerken butonu pasifleştirme ve durum etiketiyle (lblDurum) kullanıcıya geri bildirim verme

- Boş metin, aynı dil seçimi, zaman aşımı (TimeoutException), ağ kesintisi (HttpRequestException) ve hatalı JSON/servis yanıtlarında uygulama kapanmadan uyarı/hata mesajı gösterme

## Ekran Görüntüleri

### Başarılı Çeviri
![Başarılı Çeviri Ekran Görüntüsü](screenshots/01-baglantili-ceviri.png)

### Çevrimdışı / Hata Durumu
![Çevrimdışı Hata Ekran Görüntüsü](screenshots/02-cevrimdisi-hata.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
- Uygulama çeviri işlemi için aktif internet bağlantısına ihtiyaç duyar.

- Ücretsiz MyMemory API uç noktasında günlük/anlık istek veya karakter limitleri bulunabilir; yoğun kullanımda servis yanıtı gecikebilir veya kota uyarısı dönebilir.

- İsteğe bağlı olarak çeviri geçmişini listeleme, dosyaya kaydetme veya çevrilen metni sesli okutma özellikleri ileride eklenebilir.

## Öğrenci Bilgileri
- Ad Soyad: Yiğit Alper Ayhan

- Öğrenci Numarası: 250542014