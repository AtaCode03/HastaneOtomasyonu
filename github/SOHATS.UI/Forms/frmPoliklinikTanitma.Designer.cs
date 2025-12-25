namespace SOHATS.UI.Forms
{
    partial class frmPoliklinikTanitma
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPoliklinikAdi;
        private System.Windows.Forms.TextBox txtPoliklinikAdi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dgvPoliklinikler;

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
            this.lblPoliklinikAdi = new System.Windows.Forms.Label();
            this.txtPoliklinikAdi = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.dgvPoliklinikler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliklinikler)).BeginInit();
            this.SuspendLayout();

            this.lblPoliklinikAdi.AutoSize = true;
            this.lblPoliklinikAdi.Location = new System.Drawing.Point(20, 25);
            this.lblPoliklinikAdi.Name = "lblPoliklinikAdi";
            this.lblPoliklinikAdi.Size = new System.Drawing.Size(83, 15);
            this.lblPoliklinikAdi.TabIndex = 0;
            this.lblPoliklinikAdi.Text = "Poliklinik Adı:";

            this.txtPoliklinikAdi.Location = new System.Drawing.Point(110, 22);
            this.txtPoliklinikAdi.Name = "txtPoliklinikAdi";
            this.txtPoliklinikAdi.Size = new System.Drawing.Size(300, 23);
            this.txtPoliklinikAdi.TabIndex = 1;

            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(430, 25);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(47, 15);
            this.lblDurum.TabIndex = 2;
            this.lblDurum.Text = "Durum:";

            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] {
            "Geçerli",
            "Geçersiz"});
            this.cmbDurum.Location = new System.Drawing.Point(490, 22);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(150, 23);
            this.cmbDurum.TabIndex = 3;

            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 65);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(59, 15);
            this.lblAciklama.TabIndex = 4;
            this.lblAciklama.Text = "Açıklama:";

            this.txtAciklama.Location = new System.Drawing.Point(110, 62);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(530, 60);
            this.txtAciklama.TabIndex = 5;

            this.btnEkle.Location = new System.Drawing.Point(670, 20);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 30);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(670, 60);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 30);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(670, 100);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 30);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.dgvPoliklinikler.AllowUserToAddRows = false;
            this.dgvPoliklinikler.AllowUserToDeleteRows = false;
            this.dgvPoliklinikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPoliklinikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPoliklinikler.Location = new System.Drawing.Point(20, 140);
            this.dgvPoliklinikler.MultiSelect = false;
            this.dgvPoliklinikler.Name = "dgvPoliklinikler";
            this.dgvPoliklinikler.ReadOnly = true;
            this.dgvPoliklinikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPoliklinikler.Size = new System.Drawing.Size(750, 400);
            this.dgvPoliklinikler.TabIndex = 9;
            this.dgvPoliklinikler.SelectionChanged += new System.EventHandler(this.dgvPoliklinikler_SelectionChanged);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.dgvPoliklinikler);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtPoliklinikAdi);
            this.Controls.Add(this.lblPoliklinikAdi);
            this.Name = "frmPoliklinikTanitma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Poliklinik Tanıtma";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvPoliklinikler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
