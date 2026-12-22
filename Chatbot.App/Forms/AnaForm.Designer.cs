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
        rtbSohbet = new RichTextBox();
        tlpAlt = new TableLayoutPanel();
        lblYaziyor = new Label();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        tlpAlt.SuspendLayout();
        stsDurum.SuspendLayout();
        SuspendLayout();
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
        tlpAlt.Controls.Add(lblYaziyor, 0, 0);
        tlpAlt.Controls.Add(txtMesaj, 0, 1);
        tlpAlt.Controls.Add(btnGonder, 1, 1);
        tlpAlt.Dock = DockStyle.Bottom;
        tlpAlt.Name = "tlpAlt";
        tlpAlt.Padding = new Padding(6);
        tlpAlt.RowCount = 2;
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.RowStyles.Add(new RowStyle());
        tlpAlt.TabIndex = 0;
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
        // btnGonder
        // 
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(100, 30);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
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
        Controls.Add(tlpAlt);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(700, 560);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ders Asistanı Sohbet";
        tlpAlt.ResumeLayout(false);
        tlpAlt.PerformLayout();
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox rtbSohbet;
    private TableLayoutPanel tlpAlt;
    private Label lblYaziyor;
    private TextBox txtMesaj;
    private Button btnGonder;
    private StatusStrip stsDurum;
    private ToolStripStatusLabel lblDurum;
}
