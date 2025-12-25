namespace SOHATS.UI.Forms
{
    partial class frmAnaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuReferanslar;
        private System.Windows.Forms.ToolStripMenuItem menuPoliklinikTanitma;
        private System.Windows.Forms.ToolStripMenuItem menuKullaniciTanitma;
        private System.Windows.Forms.ToolStripMenuItem menuDoktorTanitma;
        private System.Windows.Forms.ToolStripMenuItem menuHastaKabul;
        private System.Windows.Forms.ToolStripMenuItem menuRaporlar;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblKullaniciBilgisi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuReferanslar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPoliklinikTanitma = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKullaniciTanitma = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDoktorTanitma = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHastaKabul = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRaporlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblKullaniciBilgisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuReferanslar,
            this.menuHastaKabul,
            this.menuRaporlar,
            this.menuCikis});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            this.menuReferanslar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPoliklinikTanitma,
            this.menuKullaniciTanitma,
            this.menuDoktorTanitma});
            this.menuReferanslar.Name = "menuReferanslar";
            this.menuReferanslar.Size = new System.Drawing.Size(74, 20);
            this.menuReferanslar.Text = "Referanslar";

            this.menuPoliklinikTanitma.Name = "menuPoliklinikTanitma";
            this.menuPoliklinikTanitma.Size = new System.Drawing.Size(176, 22);
            this.menuPoliklinikTanitma.Text = "Poliklinik Tanıtma";
            this.menuPoliklinikTanitma.Click += new System.EventHandler(this.menuPoliklinikTanitma_Click);

            this.menuKullaniciTanitma.Name = "menuKullaniciTanitma";
            this.menuKullaniciTanitma.Size = new System.Drawing.Size(176, 22);
            this.menuKullaniciTanitma.Text = "Kullanıcı Tanıtma";
            this.menuKullaniciTanitma.Click += new System.EventHandler(this.menuKullaniciTanitma_Click);

            this.menuDoktorTanitma.Name = "menuDoktorTanitma";
            this.menuDoktorTanitma.Size = new System.Drawing.Size(176, 22);
            this.menuDoktorTanitma.Text = "Doktor Tanıtma";
            this.menuDoktorTanitma.Click += new System.EventHandler(this.menuDoktorTanitma_Click);

            this.menuHastaKabul.Name = "menuHastaKabul";
            this.menuHastaKabul.Size = new System.Drawing.Size(81, 20);
            this.menuHastaKabul.Text = "Hasta Kabul";
            this.menuHastaKabul.Click += new System.EventHandler(this.menuHastaKabul_Click);

            this.menuRaporlar.Name = "menuRaporlar";
            this.menuRaporlar.Size = new System.Drawing.Size(63, 20);
            this.menuRaporlar.Text = "Raporlar";
            this.menuRaporlar.Click += new System.EventHandler(this.menuRaporlar_Click);

            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new System.Drawing.Size(44, 20);
            this.menuCikis.Text = "Çıkış";
            this.menuCikis.Click += new System.EventHandler(this.menuCikis_Click);

            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblKullaniciBilgisi});
            this.statusStrip1.Location = new System.Drawing.Point(0, 728);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";

            this.lblKullaniciBilgisi.Name = "lblKullaniciBilgisi";
            this.lblKullaniciBilgisi.Size = new System.Drawing.Size(118, 17);
            this.lblKullaniciBilgisi.Text = "Kullanıcı: [Kullanıcı Adı]";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmAnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SOHATS - Sağlık Ocağı Hasta Takip Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmAnaForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
