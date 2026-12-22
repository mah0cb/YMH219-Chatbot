using System.Text.Json.Serialization;

namespace Chatbot.Core.Models;

/// <summary>Bir sohbetin tüm durumu: geçmiş, sistem talimatı ve seçili model.</summary>
public class SohbetOturumu
{
    public const string VarsayilanTalimat =
        "Nesne Tabanlı Programlama dersi asistanısın. Türkçe cevap verirsin. " +
        "Cevapların kısa ve düz metin olsun, Markdown işaretleri kullanma.";

    public string Model { get; set; } = "";

    public string SistemTalimati { get; set; } = VarsayilanTalimat;

    /// <summary>Kullanıcı ve bot mesajları, eskiden yeniye.</summary>
    [JsonRequired]
    public List<Mesaj> Mesajlar { get; init; } = [];

    /// <summary>Modele gönderilecek liste: önce sistem talimatı, sonra tüm geçmiş. Bağlamı bu sağlar.</summary>
    public List<Mesaj> ModeleGidecekMesajlar()
    {
        List<Mesaj> liste = [];
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            liste.Add(new Mesaj(Rol.System, SistemTalimati, DateTime.Now));
        liste.AddRange(Mesajlar);
        return liste;
    }
}
