using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Chatbot.Core.Models;

namespace Chatbot.Core.Services;

/// <summary>Sohbeti yürütür: geçmişi tutar, Ollama'ya gönderir, yanıtı parça parça döndürür.</summary>
public class ChatServisi
{
    public const string VarsayilanAdres = "http://localhost:11434";
    public const string OnerilenModel = "gemma4:e4b-it-qat";

    // Soket tüketmemek için uygulama boyunca tek HttpClient. Süre sınırını CalistirAsync uygular.
    private static readonly HttpClient _http = new() { Timeout = Timeout.InfiniteTimeSpan };

    public string SunucuAdresi { get; set; } = VarsayilanAdres;

    /// <summary>Sunucudan hiç veri gelmeden beklenecek en uzun süre (ilk istekte model belleğe yüklenir).</summary>
    public TimeSpan ZamanAsimi { get; set; } = TimeSpan.FromMinutes(5);

    public SohbetOturumu Oturum { get; set; } = new();

    /// <summary>
    /// Mesajı tüm geçmişle birlikte modele gönderir ve yanıtı geldikçe döndürür.
    /// Hiç yanıt alınamazsa mesaj geçmişten çıkarılır; yarıda kesilirse gelen kısım saklanır.
    /// </summary>
    public async IAsyncEnumerable<string> GonderAsync(
        string mesaj, [EnumeratorCancellation] CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(mesaj))
            throw new ChatException("Boş mesaj gönderilemez. Lütfen bir şey yazın.");
        if (string.IsNullOrWhiteSpace(Oturum.Model))
            throw new ChatException("Model seçilmedi. Listeden bir model seçin.");

        var oturum = Oturum;
        var kullaniciMesaji = new Mesaj(Rol.User, mesaj.Trim(), DateTime.Now);
        oturum.Mesajlar.Add(kullaniciMesaji);
        var yanit = new StringBuilder();
        try
        {
            await foreach (var parca in YanitAkisiAsync(oturum, iptal))
            {
                yanit.Append(parca);
                yield return parca;
            }
        }
        finally
        {
            if (yanit.Length > 0)
                oturum.Mesajlar.Add(new Mesaj(Rol.Assistant, yanit.ToString().Trim(), DateTime.Now));
            else
                oturum.Mesajlar.Remove(kullaniciMesaji);
        }

        if (yanit.Length == 0)
            throw new ChatException("Model boş yanıt döndürdü. Mesajı yeniden göndermeyi deneyin.");
    }

    /// <summary>Ollama'da yüklü modellerin adlarını getirir (/api/tags).</summary>
    public Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default) =>
        CalistirAsync(async token =>
        {
            using var yanit = await _http.GetAsync(AdresOlustur("/api/tags"), token);
            yanit.EnsureSuccessStatusCode();
            var liste = await yanit.Content.ReadFromJsonAsync<ModelListesi>(JsonAyarlari.Varsayilan, token);
            return liste!.Models.Select(m => m.Name).Order().ToList();
        }, iptal);

    /// <summary>/api/chat yanıtını satır satır okur; her satır ayrı bir JSON nesnesidir.</summary>
    private async IAsyncEnumerable<string> YanitAkisiAsync(
        SohbetOturumu oturum, [EnumeratorCancellation] CancellationToken iptal)
    {
        using var yanit = await CalistirAsync(token => IstekGonderAsync(oturum, token), iptal);
        using var akis = await CalistirAsync(token => yanit.Content.ReadAsStreamAsync(token), iptal);
        using var okuyucu = new StreamReader(akis);

        while (true)
        {
            var parca = await CalistirAsync(async token =>
            {
                var satir = await okuyucu.ReadLineAsync(token)
                    ?? throw new IOException("Akış tamamlanmadan bitti.");
                return JsonSerializer.Deserialize<YanitParcasi>(satir, JsonAyarlari.Varsayilan)!;
            }, iptal);

            if (parca.Error is not null)
                throw new ChatException($"Ollama hata bildirdi: {parca.Error}");
            if (!string.IsNullOrEmpty(parca.Message?.Content))
                yield return parca.Message.Content;
            if (parca.Done)
                yield break;
        }
    }

    private async Task<HttpResponseMessage> IstekGonderAsync(SohbetOturumu oturum, CancellationToken token)
    {
        var govde = new
        {
            model = oturum.Model,
            messages = oturum.ModeleGidecekMesajlar().Select(m => new { role = m.Rol, content = m.Icerik }),
            stream = true,
            think = false, // düşünebilen modeller yanıta hemen başlasın
            options = new { num_ctx = 8192, temperature = 0.4 }
        };
        using var istek = new HttpRequestMessage(HttpMethod.Post, AdresOlustur("/api/chat"))
        {
            Content = JsonContent.Create(govde, options: JsonAyarlari.Varsayilan)
        };

        // ResponseHeadersRead: yanıtın tamamını beklemeden akışı okumaya başla.
        var yanit = await _http.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, token);
        if (yanit.IsSuccessStatusCode)
            return yanit;

        using (yanit)
        {
            if (yanit.StatusCode == HttpStatusCode.NotFound)
                throw new ChatException(
                    $"'{oturum.Model}' modeli Ollama'da bulunamadı. İndirmek için: ollama pull {oturum.Model}");
            var hata = await yanit.Content.ReadFromJsonAsync<YanitParcasi>(JsonAyarlari.Varsayilan, token);
            throw new ChatException(
                $"Ollama hata döndürdü (HTTP {(int)yanit.StatusCode}), yeniden deneyin. Ayrıntı: {hata?.Error}");
        }
    }

    private Uri AdresOlustur(string yol)
    {
        if (Uri.TryCreate(SunucuAdresi.Trim().TrimEnd('/') + yol, UriKind.Absolute, out var adres)
            && (adres.Scheme == Uri.UriSchemeHttp || adres.Scheme == Uri.UriSchemeHttps))
            return adres;
        throw new ChatException($"Sunucu adresi geçersiz: '{SunucuAdresi}'. Örnek: {VarsayilanAdres}");
    }

    /// <summary>Ağ işlemini süre sınırıyla çalıştırır, teknik hataları Türkçe ChatException'a çevirir.</summary>
    private async Task<T> CalistirAsync<T>(Func<CancellationToken, Task<T>> islem, CancellationToken iptal)
    {
        using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(ZamanAsimi);
        try
        {
            return await islem(sure.Token);
        }
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatException(
                $"Zaman aşımı: sunucu {ZamanAsimi.TotalSeconds:0} saniye içinde yanıt vermedi.", ex);
        }
        catch (HttpRequestException ex) when (ex.StatusCode is not null)
        {
            throw new ChatException($"Sunucu hata döndürdü (HTTP {(int)ex.StatusCode}).", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatException(
                $"Ollama'ya bağlanılamadı ({SunucuAdresi}). Ollama'nın çalıştığını ve adresi kontrol edin.", ex);
        }
        catch (IOException ex)
        {
            throw new ChatException("Yanıt alınırken sunucuyla bağlantı koptu.", ex);
        }
        catch (JsonException ex)
        {
            throw new ChatException("Sunucudan beklenmeyen bir yanıt geldi. Adres bir Ollama sunucusu mu?", ex);
        }
    }

    // Ollama yanıtlarının yalnızca kullanılan alanları.
    private record ModelListesi(List<ModelBilgisi> Models);
    private record ModelBilgisi(string Name);
    private record YanitParcasi(YanitMesaji? Message = null, bool Done = false, string? Error = null);
    private record YanitMesaji(string? Content = null);
}
