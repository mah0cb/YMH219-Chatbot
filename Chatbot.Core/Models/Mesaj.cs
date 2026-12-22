namespace Chatbot.Core.Models;

/// <summary>Sohbetteki tek bir mesaj. Oluşturulduktan sonra değişmez.</summary>
public record Mesaj(Rol Rol, string Icerik, DateTime Zaman);
