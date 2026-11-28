namespace KeyEventLogger
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new FlowLayoutPanel();
            lblGosterge = new Label();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            chkKeyUp = new CheckBox();
            tlpAna = new TableLayoutPanel();
            pnlDeneme = new Panel();
            txtDeneme = new TextBox();
            lblDeneme = new Label();
            pnlKayitlar = new Panel();
            lstKayitlar = new ListBox();
            lblKayitlar = new Label();
            pnlSag = new Panel();
            grpIstatistik = new GroupBox();
            grpFiltre = new GroupBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            btnFiltrele = new Button();
            btnFiltreKaldir = new Button();
            lstEnSik = new ListBox();
            lblEnSik = new Label();
            lblToplam = new Label();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pnlUst.SuspendLayout();
            tlpAna.SuspendLayout();
            pnlDeneme.SuspendLayout();
            pnlKayitlar.SuspendLayout();
            pnlSag.SuspendLayout();
            grpIstatistik.SuspendLayout();
            grpFiltre.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblGosterge);
            pnlUst.Controls.Add(btnBaslat);
            pnlUst.Controls.Add(btnDurdur);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(btnKaydet);
            pnlUst.Controls.Add(chkKeyUp);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Padding = new Padding(8, 8, 8, 4);
            pnlUst.Size = new Size(1100, 56);
            pnlUst.TabIndex = 0;
            //
            // lblGosterge
            //
            lblGosterge.BackColor = Color.DimGray;
            lblGosterge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGosterge.ForeColor = Color.White;
            lblGosterge.Location = new Point(11, 8);
            lblGosterge.Margin = new Padding(3, 0, 12, 0);
            lblGosterge.Name = "lblGosterge";
            lblGosterge.Size = new Size(330, 38);
            lblGosterge.TabIndex = 0;
            lblGosterge.Text = "■  KAYIT KAPALI";
            lblGosterge.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnBaslat
            //
            btnBaslat.Location = new Point(356, 11);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(110, 34);
            btnBaslat.TabIndex = 1;
            btnBaslat.TabStop = false;
            btnBaslat.Text = "▶ Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;
            //
            // btnDurdur
            //
            btnDurdur.Location = new Point(472, 11);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(110, 34);
            btnDurdur.TabIndex = 2;
            btnDurdur.TabStop = false;
            btnDurdur.Text = "■ Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(588, 11);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(110, 34);
            btnTemizle.TabIndex = 3;
            btnTemizle.TabStop = false;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(704, 11);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(130, 34);
            btnKaydet.TabIndex = 5;
            btnKaydet.TabStop = false;
            btnKaydet.Text = ".txt Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // chkKeyUp
            //
            chkKeyUp.AutoSize = true;
            chkKeyUp.Location = new Point(716, 16);
            chkKeyUp.Margin = new Padding(15, 8, 3, 3);
            chkKeyUp.Name = "chkKeyUp";
            chkKeyUp.Size = new Size(205, 24);
            chkKeyUp.TabIndex = 4;
            chkKeyUp.TabStop = false;
            chkKeyUp.Text = "KeyUp olaylarını da kaydet";
            chkKeyUp.UseVisualStyleBackColor = true;
            chkKeyUp.CheckedChanged += chkKeyUp_CheckedChanged;
            //
            // tlpAna
            //
            tlpAna.ColumnCount = 3;
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpAna.Controls.Add(pnlDeneme, 0, 0);
            tlpAna.Controls.Add(pnlKayitlar, 1, 0);
            tlpAna.Controls.Add(pnlSag, 2, 0);
            tlpAna.Dock = DockStyle.Fill;
            tlpAna.Location = new Point(0, 56);
            tlpAna.Name = "tlpAna";
            tlpAna.Padding = new Padding(4);
            tlpAna.RowCount = 1;
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAna.Size = new Size(1100, 518);
            tlpAna.TabIndex = 1;
            //
            // pnlDeneme
            //
            pnlDeneme.Controls.Add(txtDeneme);
            pnlDeneme.Controls.Add(lblDeneme);
            pnlDeneme.Dock = DockStyle.Fill;
            pnlDeneme.Name = "pnlDeneme";
            pnlDeneme.Padding = new Padding(4);
            pnlDeneme.TabIndex = 0;
            //
            // txtDeneme
            //
            txtDeneme.AcceptsReturn = true;
            txtDeneme.AcceptsTab = true;
            txtDeneme.Dock = DockStyle.Fill;
            txtDeneme.Font = new Font("Segoe UI", 11F);
            txtDeneme.Multiline = true;
            txtDeneme.Name = "txtDeneme";
            txtDeneme.ScrollBars = ScrollBars.Vertical;
            txtDeneme.ShortcutsEnabled = false;
            txtDeneme.TabIndex = 0;
            //
            // lblDeneme
            //
            lblDeneme.Dock = DockStyle.Top;
            lblDeneme.Name = "lblDeneme";
            lblDeneme.Size = new Size(296, 66);
            lblDeneme.TabIndex = 1;
            lblDeneme.Text = "Deneme alanı — buraya yazın.\r\nTuşlar yalnızca bu pencere aktifken yakalanır.";
            //
            // pnlKayitlar
            //
            pnlKayitlar.Controls.Add(lstKayitlar);
            pnlKayitlar.Controls.Add(lblKayitlar);
            pnlKayitlar.Dock = DockStyle.Fill;
            pnlKayitlar.Name = "pnlKayitlar";
            pnlKayitlar.Padding = new Padding(4);
            pnlKayitlar.TabIndex = 1;
            //
            // lstKayitlar
            //
            lstKayitlar.Dock = DockStyle.Fill;
            lstKayitlar.Font = new Font("Consolas", 10F);
            lstKayitlar.HorizontalScrollbar = true;
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.TabIndex = 0;
            lstKayitlar.TabStop = false;
            //
            // lblKayitlar
            //
            lblKayitlar.Dock = DockStyle.Top;
            lblKayitlar.Name = "lblKayitlar";
            lblKayitlar.Size = new Size(500, 66);
            lblKayitlar.TabIndex = 1;
            lblKayitlar.Text = "Kayıtlar (0)\r\nSaat            Olay     Tuş          Karakter  Değiştirici";
            //
            // pnlSag
            //
            pnlSag.Controls.Add(grpFiltre);
            pnlSag.Controls.Add(grpIstatistik);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(4);
            pnlSag.TabIndex = 2;
            //
            // grpIstatistik
            //
            grpIstatistik.Controls.Add(lstEnSik);
            grpIstatistik.Controls.Add(lblEnSik);
            grpIstatistik.Controls.Add(lblToplam);
            grpIstatistik.Dock = DockStyle.Top;
            grpIstatistik.Name = "grpIstatistik";
            grpIstatistik.Padding = new Padding(8);
            grpIstatistik.Size = new Size(260, 250);
            grpIstatistik.TabIndex = 0;
            grpIstatistik.TabStop = false;
            grpIstatistik.Text = "İstatistik";
            //
            //
            // grpFiltre
            //
            grpFiltre.Controls.Add(btnFiltreKaldir);
            grpFiltre.Controls.Add(btnFiltrele);
            grpFiltre.Controls.Add(dtpBitis);
            grpFiltre.Controls.Add(lblBitis);
            grpFiltre.Controls.Add(dtpBaslangic);
            grpFiltre.Controls.Add(lblBaslangic);
            grpFiltre.Dock = DockStyle.Top;
            grpFiltre.Name = "grpFiltre";
            grpFiltre.Size = new Size(260, 160);
            grpFiltre.TabIndex = 1;
            grpFiltre.TabStop = false;
            grpFiltre.Text = "Saat aralığına göre filtrele";
            //
            // lblBaslangic
            //
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(10, 30);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.TabIndex = 0;
            lblBaslangic.Text = "Başlangıç:";
            //
            // dtpBaslangic
            //
            dtpBaslangic.CustomFormat = "HH:mm:ss";
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(95, 26);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.ShowUpDown = true;
            dtpBaslangic.Size = new Size(120, 27);
            dtpBaslangic.TabIndex = 1;
            dtpBaslangic.TabStop = false;
            //
            // lblBitis
            //
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(10, 68);
            lblBitis.Name = "lblBitis";
            lblBitis.TabIndex = 2;
            lblBitis.Text = "Bitiş:";
            //
            // dtpBitis
            //
            dtpBitis.CustomFormat = "HH:mm:ss";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(95, 64);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowUpDown = true;
            dtpBitis.Size = new Size(120, 27);
            dtpBitis.TabIndex = 3;
            dtpBitis.TabStop = false;
            //
            // btnFiltrele
            //
            btnFiltrele.Location = new Point(10, 108);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(100, 32);
            btnFiltrele.TabIndex = 4;
            btnFiltrele.TabStop = false;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            //
            // btnFiltreKaldir
            //
            btnFiltreKaldir.Enabled = false;
            btnFiltreKaldir.Location = new Point(116, 108);
            btnFiltreKaldir.Name = "btnFiltreKaldir";
            btnFiltreKaldir.Size = new Size(120, 32);
            btnFiltreKaldir.TabIndex = 5;
            btnFiltreKaldir.TabStop = false;
            btnFiltreKaldir.Text = "Filtreyi kaldır";
            btnFiltreKaldir.UseVisualStyleBackColor = true;
            btnFiltreKaldir.Click += btnFiltreKaldir_Click;
            // 
            // lstEnSik
            //
            lstEnSik.Dock = DockStyle.Fill;
            lstEnSik.Font = new Font("Consolas", 10F);
            lstEnSik.IntegralHeight = false;
            lstEnSik.Name = "lstEnSik";
            lstEnSik.TabIndex = 2;
            lstEnSik.TabStop = false;
            //
            // lblEnSik
            //
            lblEnSik.Dock = DockStyle.Top;
            lblEnSik.Name = "lblEnSik";
            lblEnSik.Size = new Size(244, 24);
            lblEnSik.TabIndex = 1;
            lblEnSik.Text = "En sık kullanılan 5 tuş:";
            //
            // lblToplam
            //
            lblToplam.Dock = DockStyle.Top;
            lblToplam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(244, 30);
            lblToplam.TabIndex = 0;
            lblToplam.Text = "Toplam tuş basışı: 0";
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1100, 26);
            statusStrip.TabIndex = 2;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.Text = "Hazır.";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(tlpAna);
            Controls.Add(statusStrip);
            Controls.Add(pnlUst);
            KeyPreview = true;
            MinimumSize = new Size(900, 480);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger — YMH219 (eğitsel)";
            Activated += AnaForm_Activated;
            Deactivate += AnaForm_Deactivate;
            Load += AnaForm_Load;
            KeyDown += AnaForm_KeyDown;
            KeyPress += AnaForm_KeyPress;
            KeyUp += AnaForm_KeyUp;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            tlpAna.ResumeLayout(false);
            pnlDeneme.ResumeLayout(false);
            pnlDeneme.PerformLayout();
            pnlKayitlar.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            grpIstatistik.ResumeLayout(false);
            grpFiltre.ResumeLayout(false);
            grpFiltre.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlUst;
        private Label lblGosterge;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private CheckBox chkKeyUp;
        private TableLayoutPanel tlpAna;
        private Panel pnlDeneme;
        private TextBox txtDeneme;
        private Label lblDeneme;
        private Panel pnlKayitlar;
        private ListBox lstKayitlar;
        private Label lblKayitlar;
        private Panel pnlSag;
        private GroupBox grpIstatistik;
        private GroupBox grpFiltre;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnFiltrele;
        private Button btnFiltreKaldir;
        private ListBox lstEnSik;
        private Label lblEnSik;
        private Label lblToplam;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
    }
}
