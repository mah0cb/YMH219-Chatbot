using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chatbot.Core.Services;

/// <summary>Ollama istekleri ve geçmiş dosyası için ortak JSON ayarları.</summary>
internal static class JsonAyarlari
{
    public static readonly JsonSerializerOptions Varsayilan = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        // Türkçe karakterler \u0131 gibi değil, okunur yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };
}
