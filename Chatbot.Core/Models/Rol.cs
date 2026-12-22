namespace Chatbot.Core.Models;

/// <summary>Mesajı kimin yazdığı. JSON'da Ollama'nın beklediği system/user/assistant olarak yazılır.</summary>
public enum Rol
{
    System,
    User,
    Assistant
}
