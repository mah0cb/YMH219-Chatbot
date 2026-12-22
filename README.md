# YMH219-Chatbot (Yerel Modelle Sohbet Botu)

Bilgisayarda çalışan ücretsiz bir yerel dil modeliyle (Ollama) sohbet eden C# Windows Forms uygulaması. Bot önceki mesajları hatırlar, yanıtını yazarken gösterir. YMH 219 Nesne Tabanlı Programlama dersi ek uygulama ödevidir.

> **Eğitsel amaçlıdır.** Yanıtları bir yapay zekâ modeli üretir ve hatalı olabilir; önemli bilgileri ders kaynaklarından doğrulayın.

## Kullanılan teknolojiler

- C# / .NET 10: `Chatbot.Core` (`net10.0` sınıf kütüphanesi), `Chatbot.App` (`net10.0-windows`, Windows Forms)
- `HttpClient`, `System.Text.Json`, `async/await`, `IAsyncEnumerable` (hepsi .NET içinde)
- NuGet paketi: yok
- [Ollama](https://ollama.com) 0.40.25 ve `gemma4:e4b-it-qat` modeli (~6,1 GB)

### Neden yerel model?

Bulut servisi yerine Ollama tercih edildi: ücretsizdir, sohbet bilgisayardan dışarı çıkmaz ve model indikten sonra internet gerekmez.

`gemma4:e4b-it-qat`, 8 GB ekran kartı belleğine sığdığı ve Türkçesi yeterli olduğu için seçildi. Daha küçük `gemma3:4b` de denendi; "Adım ne ve en sevdiğim dil hangisi?" sorusunda kullanıcının adını kendi adıyla karıştırdı (10 denemede 0 doğru). Seçilen model aynı soruyu 5 denemenin 5'inde doğru yanıtladı.

### Güvenlik notu

Model yerelde çalıştığı için **API anahtarı yoktur**; kodda ve repoda gizli bilgi bulunmaz. Kaydedilen sohbet dosyaları şifresizdir.

## Kurulum ve çalıştırma

Gereksinim: .NET 10 SDK; tasarımcı için Visual Studio 2026 veya dotnet run. Model için yaklaşık 7 GB disk alanı; 8 GB bellekli bir ekran kartı önerilir.

### 1. Ollama ve model

```
winget install Ollama.Ollama
ollama pull gemma4:e4b-it-qat
ollama run gemma4:e4b-it-qat "Merhaba, nasılsın?"
```

Kurulumdan sonra `ollama` komutu tanınmazsa yeni bir terminal açın. Ollama arka planda `http://localhost:11434` adresinde çalışır; çalışmıyorsa Başlat menüsünden **Ollama**'yı açın veya `ollama serve` yazın.

### 2. Projeyi indirme

```
git clone https://github.com/mah0cb/YMH219-Chatbot.git
cd YMH219-Chatbot
```

### 3a. dotnet run ile (VS Code)

```
dotnet run --project Chatbot.App/Chatbot.App.csproj
```

### 3b. Visual Studio ile

1. `YMH219-Chatbot.sln` dosyasını açın.
2. `Chatbot.App` projesini başlangıç projesi yapıp F5 ile çalıştırın. Form tasarımcısı için `Chatbot.App/Forms/AnaForm.cs` dosyasına çift tıklayın.

## Temel özellikler

- Mesaj gönderme: **Gönder** veya Enter (Shift+Enter yeni satır)
- Yanıtın akış halinde, yazılırken görünmesi; "Yazıyor…" göstergesi ve **Durdur** ile iptal
- Bağlam: her istekte sistem talimatı ve tüm geçmiş modele gönderilir
- Kullanıcı ve bot mesajları farklı renk ve hizada, zaman damgalı
- Sistem talimatını (botun rolünü) formdan değiştirme
- Ollama'daki yüklü modelleri listeleme (`/api/tags`) ve seçme; sunucu adresini değiştirme
- Sohbeti JSON dosyasına kaydetme, yükleme ve kaldığı yerden sürdürme
- Geçmişi **Temizle** düğmesi veya `/temizle` komutuyla silme

### Hata yönetimi

Hatalar formdaki kırmızı etikette ve durum çubuğunda Türkçe gösterilir, uygulama kapanmaz. İletilemeyen mesaj geçmişten çıkarılır ve yeniden göndermek için kutuya geri konur.

| Durum | Davranış |
|---|---|
| Ollama kapalı / adres yanlış | "Ollama'ya bağlanılamadı" mesajı, denenen adresle birlikte |
| Model yüklü değil | "Model bulunamadı" mesajı ve gereken `ollama pull` komutu |
| Zaman aşımı | 5 dakika boyunca hiç veri gelmezse mesaj gösterilir |
| Yanıt yarıda kesilir / durdurulur | Gelen kısım sohbette ve geçmişte kalır |
| Boş mesaj | Gönderilmez, uyarı gösterilir |
| Sohbet dosyası bozuk | Uyarı gösterilir, mevcut sohbet değişmez |

### Proje yapısı

| Dosya | Görev |
|---|---|
| `Chatbot.Core/Models/Rol.cs` | system / user / assistant |
| `Chatbot.Core/Models/Mesaj.cs` | Rol, içerik ve zaman |
| `Chatbot.Core/Models/SohbetOturumu.cs` | Mesaj listesi, sistem talimatı, model |
| `Chatbot.Core/Services/ChatServisi.cs` | Ollama'ya POST, akışı okuma, geçmişi yönetme, model listesi |
| `Chatbot.Core/Services/ChatException.cs` | Kullanıcıya gösterilecek Türkçe hata |
| `Chatbot.Core/Services/GecmisDeposu.cs` | Oturumu JSON olarak kaydetme ve yükleme |
| `Chatbot.Core/Services/JsonAyarlari.cs` | Ortak JSON ayarları |
| `Chatbot.App/Forms/AnaForm.cs` | Arayüz ve olay bağlama |

## Ekran görüntüleri

**Bağlamı koruyan sohbet: bot, ilk mesajda söylenen adı hatırlıyor**

![Bağlamı koruyan sohbet](docs/screenshots/01.png)

**Sunucuya erişilemediğinde hata gösterimi**

![Bağlantı hatası](docs/screenshots/02.png)

## Bilinen sınırlamalar / geliştirme notları

- Bağlam penceresi 8192 token'dır. Çok uzun sohbetlerde modele sığmayan eski mesajlar dikkate alınmayabilir; sohbeti temizlemek gerekir.
- Model belleğe ilk yüklenirken yanıt gecikir (denemelerde ilk yükleme 100 saniyeye yaklaştı), sonraki yanıtlar hızlıdır.
- Geliştirme sırasında Ollama model yüklerken bir kez HTTP 500 verdi; aynı istek ikinci denemede çalıştı. Uygulama bu durumda yeniden denemeyi önerir.
- Yanıtlar düz metin gösterilir. Model Markdown kullanırsa işaretler olduğu gibi görünür.
- Sohbet kendiliğinden kaydedilmez; **Kaydet** kullanılmadan kapatılırsa geçmiş kaybolur.

## Öğrenci

Mahmut Başcı, 205542016
