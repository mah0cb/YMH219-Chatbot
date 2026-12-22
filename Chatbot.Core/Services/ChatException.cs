namespace Chatbot.Core.Services;

/// <summary>Kullanıcıya olduğu gibi gösterilebilecek Türkçe mesaj taşıyan sohbet hatası.</summary>
public class ChatException(string mesaj, Exception? icHata = null) : Exception(mesaj, icHata);
