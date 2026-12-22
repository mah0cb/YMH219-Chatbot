using Chatbot.App.Forms;

namespace Chatbot.App;

static class Program
{
    /// <summary>Sohbet uygulamasının giriş noktası.</summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm());
    }
}
