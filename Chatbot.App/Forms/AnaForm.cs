using Chatbot.Core.Models;
using Chatbot.Core.Services;

namespace Chatbot.App.Forms;

/// <summary>Sohbet arayüzü. Sohbet mantığı ChatServisi'ndedir, form yalnızca gösterir ve olayları bağlar.</summary>
public partial class AnaForm : Form
{
    private static readonly Color KullaniciRengi = Color.FromArgb(0, 84, 166);
    private static readonly Color BotRengi = Color.FromArgb(22, 101, 52);

    private const string TemizleKomutu = "/temizle";

    private readonly ChatServisi _servis = new();
    private CancellationTokenSource? _iptal;

    public AnaForm()
    {
        InitializeComponent();
        txtSunucu.Text = _servis.SunucuAdresi;
        txtTalimat.Text = _servis.Oturum.SistemTalimati;
    }

    private async void AnaForm_Shown(object sender, EventArgs e) => await ModelleriListeleAsync();

    private async void btnModelleriYenile_Click(object sender, EventArgs e) => await ModelleriListeleAsync();

    /// <summary>Sunucudaki yüklü modelleri listeye doldurur, mümkünse önceki seçimi korur.</summary>
    private async Task ModelleriListeleAsync()
    {
        HataTemizle();
        btnModelleriYenile.Enabled = false;
        lblDurum.Text = "Modeller alınıyor…";
        try
        {
            _servis.SunucuAdresi = txtSunucu.Text;
            var modeller = await _servis.ModelleriGetirAsync();
            var onceki = cmbModel.SelectedIndex >= 0 ? cmbModel.Text : ChatServisi.OnerilenModel;
            cmbModel.Items.Clear();
            cmbModel.Items.AddRange([.. modeller]);
            if (modeller.Count == 0)
                throw new ChatException($"Ollama'da yüklü model yok. İndirmek için: ollama pull {ChatServisi.OnerilenModel}");
            cmbModel.SelectedIndex = Math.Max(0, modeller.IndexOf(onceki));
            lblDurum.Text = $"Hazır, {modeller.Count} model bulundu";
        }
        catch (ChatException hata)
        {
            HataGoster(hata.Message);
        }
        finally
        {
            btnModelleriYenile.Enabled = true;
        }
    }

    /// <summary>Formdaki ayarları servise aktarır.</summary>
    private void AyarlariUygula()
    {
        _servis.SunucuAdresi = txtSunucu.Text;
        _servis.Oturum.Model = cmbModel.Text;
        _servis.Oturum.SistemTalimati = txtTalimat.Text.Trim();
    }

    private async void btnGonder_Click(object sender, EventArgs e) => await MesajGonderAsync();

    /// <summary>Enter gönderir, Shift+Enter yeni satır ekler.</summary>
    private async void txtMesaj_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift)
            return;
        e.SuppressKeyPress = true;
        if (btnGonder.Enabled)
            await MesajGonderAsync();
    }

    private async Task MesajGonderAsync()
    {
        HataTemizle();
        var metin = txtMesaj.Text.Trim();
        if (metin.Equals(TemizleKomutu, StringComparison.OrdinalIgnoreCase))
        {
            txtMesaj.Clear();
            SohbetiTemizle();
            return;
        }

        AyarlariUygula();
        MesgulAyarla(true);
        _iptal = new CancellationTokenSource();
        var ilkParca = true;
        try
        {
            if (metin.Length > 0)
            {
                MesajYaz(new Mesaj(Rol.User, metin, DateTime.Now));
                txtMesaj.Clear();
            }

            await foreach (var parca in _servis.GonderAsync(metin, _iptal.Token))
            {
                if (IsDisposed)
                    return;
                if (ilkParca)
                    BaslikYaz(Rol.Assistant, DateTime.Now);
                ilkParca = false;
                MetinEkle(parca, Rol.Assistant, Font);
            }
            MetinEkle("\n\n", Rol.Assistant, Font);
            lblDurum.Text = "Hazır";
        }
        catch (OperationCanceledException)
        {
            // Form kapanırken iptal edildiyse kontroller artık yok.
            if (IsDisposed)
                return;
            YarimKalaniGoster(metin, yanitVar: !ilkParca, "durduruldu");
            lblDurum.Text = "Yanıt durduruldu";
        }
        catch (ChatException hata)
        {
            YarimKalaniGoster(metin, yanitVar: !ilkParca, "iletilemedi");
            HataGoster(hata.Message);
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            if (!IsDisposed)
                MesgulAyarla(false);
        }
    }

    /// <summary>Sohbette yarım kalan gönderimi işaretler; hiç yanıt yoksa metni kutuya geri koyar.</summary>
    private void YarimKalaniGoster(string metin, bool yanitVar, string neden)
    {
        if (metin.Length == 0)
            return;
        MetinEkle(yanitVar ? $" [{neden}]\n\n" : $"[{neden}]\n\n", yanitVar ? Rol.Assistant : Rol.User, Font);
        if (!yanitVar)
            txtMesaj.Text = metin;
    }

    private void btnDurdur_Click(object sender, EventArgs e) => _iptal?.Cancel();

    private void AnaForm_FormClosing(object sender, FormClosingEventArgs e) => _iptal?.Cancel();

    /// <summary>Hatayı form içindeki kırmızı etikette ve durum çubuğunda gösterir.</summary>
    private void HataGoster(string mesaj)
    {
        lblHata.Text = "⚠ " + mesaj;
        lblHata.Visible = true;
        rtbSohbet.ScrollToCaret(); // etiket sohbet alanını daraltınca son satır görünür kalsın
        lblDurum.Text = "Hata: " + mesaj;
    }

    private void HataTemizle() => lblHata.Visible = false;

    private void btnTemizle_Click(object sender, EventArgs e) => SohbetiTemizle();

    private void SohbetiTemizle()
    {
        _servis.Oturum.Mesajlar.Clear();
        rtbSohbet.Clear();
        HataTemizle();
        lblDurum.Text = "Sohbet geçmişi temizlendi";
        txtMesaj.Focus();
    }

    private async void btnKaydet_Click(object sender, EventArgs e)
    {
        HataTemizle();
        if (dlgKaydet.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            AyarlariUygula();
            await GecmisDeposu.KaydetAsync(_servis.Oturum, dlgKaydet.FileName);
            lblDurum.Text = $"Kaydedildi: {dlgKaydet.FileName}";
        }
        catch (ChatException hata)
        {
            HataGoster(hata.Message);
        }
    }

    private async void btnYukle_Click(object sender, EventArgs e)
    {
        HataTemizle();
        if (dlgYukle.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            OturumuGoster(await GecmisDeposu.YukleAsync(dlgYukle.FileName));
        }
        catch (ChatException hata)
        {
            HataGoster(hata.Message);
        }
    }

    /// <summary>Yüklenen oturumu etkin yapar; sohbet kaldığı yerden sürer.</summary>
    private void OturumuGoster(SohbetOturumu oturum)
    {
        _servis.Oturum = oturum;
        txtTalimat.Text = oturum.SistemTalimati;
        rtbSohbet.Clear();
        foreach (var mesaj in oturum.Mesajlar)
            MesajYaz(mesaj);

        lblDurum.Text = $"{oturum.Mesajlar.Count} mesaj yüklendi";
        if (cmbModel.Items.Contains(oturum.Model))
            cmbModel.SelectedItem = oturum.Model;
        else
            lblDurum.Text += $"; '{oturum.Model}' modeli yüklü değil, seçili modelle devam edilecek";
    }

    /// <summary>Yanıt beklenirken gönderimi kapatır ve "Yazıyor…" göstergesini açar.</summary>
    private void MesgulAyarla(bool mesgul)
    {
        btnGonder.Enabled = !mesgul;
        btnDurdur.Enabled = mesgul;
        tlpUst.Enabled = !mesgul;
        flpIslemler.Enabled = !mesgul;
        lblYaziyor.Text = mesgul ? "Yazıyor…" : "";
        if (mesgul)
            lblDurum.Text = "Yanıt bekleniyor…";
        else
            txtMesaj.Focus();
    }

    private void MesajYaz(Mesaj mesaj)
    {
        BaslikYaz(mesaj.Rol, mesaj.Zaman);
        MetinEkle(mesaj.Icerik + "\n\n", mesaj.Rol, Font);
    }

    private void BaslikYaz(Rol rol, DateTime zaman)
    {
        using var kalin = new Font(Font, FontStyle.Bold);
        MetinEkle($"{(rol == Rol.User ? "Sen" : "Bot")}  {zaman:HH:mm:ss}\n", rol, kalin);
    }

    /// <summary>Sohbet alanının sonuna metin ekler: kullanıcı sağda mavi, bot solda yeşil.</summary>
    private void MetinEkle(string metin, Rol rol, Font yaziTipi)
    {
        rtbSohbet.Select(rtbSohbet.TextLength, 0);
        rtbSohbet.SelectionAlignment = rol == Rol.User ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        rtbSohbet.SelectionIndent = rtbSohbet.SelectionRightIndent = 8;
        rtbSohbet.SelectionColor = rol == Rol.User ? KullaniciRengi : BotRengi;
        rtbSohbet.SelectionFont = yaziTipi;
        rtbSohbet.SelectedText = metin;
        rtbSohbet.ScrollToCaret();
    }
}
