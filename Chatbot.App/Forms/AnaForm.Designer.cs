namespace Chatbot.App.Forms;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tlpUst = new TableLayoutPanel();
        lblSunucu = new Label();
        txtSunucu = new TextBox();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnModelleriYenile = new Button();
        lblTalimat = new Label();
        txtTalimat = new TextBox();
        rtbSohbet = new RichTextBox();
        tlpAlt = new TableLayoutPanel();
        lblHata = new Label();
        lblYaziyor = new Label();
        txtMesaj = new TextBox();
        flpGonder = new FlowLayoutPanel();
        btnGonder = new Button();
        btnDurdur = new Button();
        flpIslemler = new FlowLayoutPanel();
        btnTemizle = new Button();
        btnKaydet = new Button();
        btnYukle = new Button();
        dlgKaydet = new SaveFileDialog();
        dlgYukle = new OpenFileDialog();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        tlpUst.SuspendLayout();
        tlpAlt.SuspendLayout();
        flpGonder.SuspendLayout();
        flpIslemler.SuspendLayout();
        stsDurum.SuspendLayout();
        SuspendLayout();
        // 
        // tlpUst
        // 
        tlpUst.AutoSize = true;
        tlpUst.ColumnCount = 5;
        tlpUst.ColumnStyles.Add(new ColumnStyle());
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.ColumnStyles.Add(new ColumnStyle());
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.ColumnStyles.Add(new ColumnStyle());
        tlpUst.Controls.Add(lblSunucu, 0, 0);
        tlpUst.Controls.Add(txtSunucu, 1, 0);
        tlpUst.Controls.Add(lblModel, 2, 0);
        tlpUst.Controls.Add(cmbModel, 3, 0);
        tlpUst.Controls.Add(btnModelleriYenile, 4, 0);
        tlpUst.Controls.Add(lblTalimat, 0, 1);
        tlpUst.Controls.Add(txtTalimat, 1, 1);
        tlpUst.Dock = DockStyle.Top;
        tlpUst.Name = "tlpUst";
        tlpUst.Padding = new Padding(6);
        tlpUst.RowCount = 2;
        tlpUst.RowStyles.Add(new RowStyle());
        tlpUst.RowStyles.Add(new RowStyle());
        tlpUst.SetColumnSpan(txtTalimat, 4);
        tlpUst.TabIndex = 2;
        // 
        // lblSunucu
        // 
        lblSunucu.Anchor = AnchorStyles.Left;
        lblSunucu.AutoSize = true;
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Text = "Sunucu adresi:";
        // 
        // txtSunucu
        // 
        txtSunucu.AccessibleName = "Sunucu adresi";
        txtSunucu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSunucu.Name = "txtSunucu";
        txtSunucu.TabIndex = 0;
        // 
        // lblModel
        // 
        lblModel.Anchor = AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";
        // 
        // cmbModel
        // 
        cmbModel.AccessibleName = "Model";
        cmbModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Name = "cmbModel";
        cmbModel.TabIndex = 1;
        // 
        // btnModelleriYenile
        // 
        btnModelleriYenile.Name = "btnModelleriYenile";
        btnModelleriYenile.Size = new Size(100, 30);
        btnModelleriYenile.TabIndex = 2;
        btnModelleriYenile.Text = "Yenile";
        btnModelleriYenile.UseVisualStyleBackColor = true;
        btnModelleriYenile.Click += btnModelleriYenile_Click;
        // 
        // lblTalimat
        // 
        lblTalimat.Anchor = AnchorStyles.Left;
        lblTalimat.AutoSize = true;
        lblTalimat.Name = "lblTalimat";
        lblTalimat.Text = "Sistem talimatı:";
        // 
        // txtTalimat
        // 
        txtTalimat.AccessibleName = "Sistem talimatı";
        txtTalimat.Dock = DockStyle.Fill;
        txtTalimat.Multiline = true;
        txtTalimat.Name = "txtTalimat";
        txtTalimat.ScrollBars = ScrollBars.Vertical;
        txtTalimat.Size = new Size(700, 46);
        txtTalimat.TabIndex = 3;
        // 
        // rtbSohbet
        // 
        rtbSohbet.AccessibleName = "Sohbet";
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.HideSelection = false;
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;
        rtbSohbet.TabIndex = 1;
        rtbSohbet.Text = "";
        // 
        // tlpAlt
        // 
        tlpAlt.AutoSize = true;
        tlpAlt.ColumnCount = 2;
        tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAlt.ColumnStyles.Add(new ColumnStyle());
        tlpAlt.Controls.Add(lblHata, 0, 0);
        tlpAlt.Controls.Add(lblYaziyor, 0, 1);
        tlpAlt.Controls.Add(txtMesaj, 0, 2);
        tlpAlt.Controls.Add(flpGonder, 1, 2);
        tlpAlt.Controls.Add(flpIslemler, 0, 3);
        tlpAlt.SetColumnSpan(lblHata, 2);
        tlpAlt.Dock = DockStyle.Bottom;
        tlpAlt.Name = "tlpAlt";
        tlpAlt.Padding = new Padding(6);
        tlpAlt.RowCount = 4;
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.TabIndex = 0;
        // 
        // lblHata
        // 
        lblHata.AutoSize = true;
        lblHata.Dock = DockStyle.Fill;
        lblHata.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHata.ForeColor = Color.FromArgb(185, 28, 28);
        lblHata.Margin = new Padding(3);
        lblHata.Name = "lblHata";
        lblHata.Visible = false;
        // 
        // lblYaziyor
        // 
        lblYaziyor.AutoSize = true;
        lblYaziyor.ForeColor = Color.DimGray;
        lblYaziyor.Margin = new Padding(3);
        lblYaziyor.Name = "lblYaziyor";
        // 
        // txtMesaj
        // 
        txtMesaj.AccessibleName = "Mesaj";
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın (Enter: gönder, Shift+Enter: yeni satır)";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.Size = new Size(700, 64);
        txtMesaj.TabIndex = 0;
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        // 
        // flpGonder
        // 
        flpGonder.AutoSize = true;
        flpGonder.Controls.Add(btnGonder);
        flpGonder.Controls.Add(btnDurdur);
        flpGonder.FlowDirection = FlowDirection.TopDown;
        flpGonder.Margin = new Padding(0);
        flpGonder.Name = "flpGonder";
        flpGonder.TabIndex = 1;
        // 
        // btnGonder
        // 
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(100, 30);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
        // 
        // btnDurdur
        // 
        btnDurdur.Enabled = false;
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(100, 30);
        btnDurdur.TabIndex = 2;
        btnDurdur.Text = "Durdur";
        btnDurdur.UseVisualStyleBackColor = true;
        btnDurdur.Click += btnDurdur_Click;
        // 
        // flpIslemler
        // 
        flpIslemler.AutoSize = true;
        flpIslemler.Controls.Add(btnTemizle);
        flpIslemler.Controls.Add(btnKaydet);
        flpIslemler.Controls.Add(btnYukle);
        flpIslemler.Margin = new Padding(0);
        flpIslemler.Name = "flpIslemler";
        flpIslemler.TabIndex = 3;
        // 
        // btnTemizle
        // 
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(100, 30);
        btnTemizle.TabIndex = 0;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        // 
        // btnKaydet
        // 
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(100, 30);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet…";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnYukle
        // 
        btnYukle.Name = "btnYukle";
        btnYukle.Size = new Size(100, 30);
        btnYukle.TabIndex = 2;
        btnYukle.Text = "Yükle…";
        btnYukle.UseVisualStyleBackColor = true;
        btnYukle.Click += btnYukle_Click;
        // 
        // dlgKaydet
        // 
        dlgKaydet.DefaultExt = "json";
        dlgKaydet.FileName = "sohbet.json";
        dlgKaydet.Filter = "Sohbet dosyası (*.json)|*.json";
        dlgKaydet.Title = "Sohbeti kaydet";
        // 
        // dlgYukle
        // 
        dlgYukle.Filter = "Sohbet dosyası (*.json)|*.json";
        dlgYukle.Title = "Sohbet yükle";
        // 
        // stsDurum
        // 
        stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum });
        stsDurum.Name = "stsDurum";
        // 
        // lblDurum
        // 
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 700);
        Controls.Add(rtbSohbet);
        Controls.Add(tlpUst);
        Controls.Add(tlpAlt);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(700, 560);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ders Asistanı Sohbet";
        FormClosing += AnaForm_FormClosing;
        Shown += AnaForm_Shown;
        tlpUst.ResumeLayout(false);
        tlpUst.PerformLayout();
        tlpAlt.ResumeLayout(false);
        tlpAlt.PerformLayout();
        flpGonder.ResumeLayout(false);
        flpIslemler.ResumeLayout(false);
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tlpUst;
    private Label lblSunucu;
    private TextBox txtSunucu;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnModelleriYenile;
    private Label lblTalimat;
    private TextBox txtTalimat;
    private RichTextBox rtbSohbet;
    private TableLayoutPanel tlpAlt;
    private Label lblHata;
    private Label lblYaziyor;
    private TextBox txtMesaj;
    private FlowLayoutPanel flpGonder;
    private Button btnGonder;
    private Button btnDurdur;
    private FlowLayoutPanel flpIslemler;
    private Button btnTemizle;
    private Button btnKaydet;
    private Button btnYukle;
    private SaveFileDialog dlgKaydet;
    private OpenFileDialog dlgYukle;
    private StatusStrip stsDurum;
    private ToolStripStatusLabel lblDurum;
}
