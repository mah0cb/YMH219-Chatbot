using System.Text.Json;
using Chatbot.Core.Models;

namespace Chatbot.Core.Services;

/// <summary>Sohbet oturumunu JSON dosyasına kaydeder ve geri yükler.</summary>
public static class GecmisDeposu
{
    private static readonly JsonSerializerOptions _ayarlar = new(JsonAyarlari.Varsayilan) { WriteIndented = true };

    public static async Task KaydetAsync(SohbetOturumu oturum, string yol)
    {
        try
        {
            await File.WriteAllTextAsync(yol, JsonSerializer.Serialize(oturum, _ayarlar));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatException("Sohbet kaydedilemedi. Klasöre yazma izninizi ve boş disk alanını kontrol edin.", ex);
        }
    }

    public static async Task<SohbetOturumu> YukleAsync(string yol)
    {
        try
        {
            var oturum = JsonSerializer.Deserialize<SohbetOturumu>(await File.ReadAllTextAsync(yol), _ayarlar);
            if (oturum is null || oturum.Mesajlar.Any(m => m is null))
                throw new JsonException("Dosyada geçerli bir oturum yok.");
            return oturum;
        }
        catch (JsonException ex)
        {
            throw new ChatException(
                $"'{Path.GetFileName(yol)}' bozuk veya bir sohbet dosyası değil. Mevcut sohbet değiştirilmedi.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatException("Sohbet dosyası okunamadı. Dosyanın var olduğunu ve erişim izninizi kontrol edin.", ex);
        }
    }
}
