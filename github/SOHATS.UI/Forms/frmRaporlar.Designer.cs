namespace SOHATS.UI.Forms
{
    partial class frmRaporlar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslangicTarihi;
        private System.Windows.Forms.DateTimePicker dtpBaslangicTarihi;
        private System.Windows.Forms.Label lblBitisTarihi;
        private System.Windows.Forms.DateTimePicker dtpBitisTarihi;
        private System.Windows.Forms.Label lblTaburcuFiltresi;
        private System.Windows.Forms.ComboBox cmbTaburcuFiltresi;
        private System.Windows.Forms.Button btnSorgula;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Button btnYazdir;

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
            this.lblBaslangicTarihi = new System.Windows.Forms.Label();
            this.dtpBaslangicTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblBitisTarihi = new System.Windows.Forms.Label();
            this.dtpBitisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblTaburcuFiltresi = new System.Windows.Forms.Label();
            this.cmbTaburcuFiltresi = new System.Windows.Forms.ComboBox();
            this.btnSorgula = new System.Windows.Forms.Button();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.btnYazdir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();

            this.lblBaslangicTarihi.AutoSize = true;
            this.lblBaslangicTarihi.Location = new System.Drawing.Point(20, 25);
            this.lblBaslangicTarihi.Name = "lblBaslangicTarihi";
            this.lblBaslangicTarihi.Size = new System.Drawing.Size(94, 15);
            this.lblBaslangicTarihi.TabIndex = 0;
            this.lblBaslangicTarihi.Text = "Başlangıç Tarihi:";

            this.dtpBaslangicTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangicTarihi.Location = new System.Drawing.Point(120, 22);
            this.dtpBaslangicTarihi.Name = "dtpBaslangicTarihi";
            this.dtpBaslangicTarihi.Size = new System.Drawing.Size(150, 23);
            this.dtpBaslangicTarihi.TabIndex = 1;

            this.lblBitisTarihi.AutoSize = true;
            this.lblBitisTarihi.Location = new System.Drawing.Point(290, 25);
            this.lblBitisTarihi.Name = "lblBitisTarihi";
            this.lblBitisTarihi.Size = new System.Drawing.Size(64, 15);
            this.lblBitisTarihi.TabIndex = 2;
            this.lblBitisTarihi.Text = "Bitiş Tarihi:";

            this.dtpBitisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitisTarihi.Location = new System.Drawing.Point(360, 22);
            this.dtpBitisTarihi.Name = "dtpBitisTarihi";
            this.dtpBitisTarihi.Size = new System.Drawing.Size(150, 23);
            this.dtpBitisTarihi.TabIndex = 3;

            this.lblTaburcuFiltresi.AutoSize = true;
            this.lblTaburcuFiltresi.Location = new System.Drawing.Point(530, 25);
            this.lblTaburcuFiltresi.Name = "lblTaburcuFiltresi";
            this.lblTaburcuFiltresi.Size = new System.Drawing.Size(83, 15);
            this.lblTaburcuFiltresi.TabIndex = 4;
            this.lblTaburcuFiltresi.Text = "Taburcu Filtresi:";

            this.cmbTaburcuFiltresi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTaburcuFiltresi.FormattingEnabled = true;
            this.cmbTaburcuFiltresi.Items.AddRange(new object[] {
            "Hepsi",
            "Taburcu Olmuş",
            "Taburcu Olmamış"});
            this.cmbTaburcuFiltresi.Location = new System.Drawing.Point(620, 22);
            this.cmbTaburcuFiltresi.Name = "cmbTaburcuFiltresi";
            this.cmbTaburcuFiltresi.Size = new System.Drawing.Size(150, 23);
            this.cmbTaburcuFiltresi.TabIndex = 5;

            this.btnSorgula.Location = new System.Drawing.Point(790, 20);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(100, 27);
            this.btnSorgula.TabIndex = 6;
            this.btnSorgula.Text = "Sorgula";
            this.btnSorgula.UseVisualStyleBackColor = true;
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);

            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.Location = new System.Drawing.Point(20, 60);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(1100, 500);
            this.dgvRapor.TabIndex = 7;

            this.btnYazdir.Location = new System.Drawing.Point(1020, 580);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(100, 30);
            this.btnYazdir.TabIndex = 8;
            this.btnYazdir.Text = "Yazdır";
            this.btnYazdir.UseVisualStyleBackColor = true;
            this.btnYazdir.Click += new System.EventHandler(this.btnYazdir_Click);

            this.AcceptButton = this.btnSorgula;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 630);
            this.Controls.Add(this.btnYazdir);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.btnSorgula);
            this.Controls.Add(this.cmbTaburcuFiltresi);
            this.Controls.Add(this.lblTaburcuFiltresi);
            this.Controls.Add(this.dtpBitisTarihi);
            this.Controls.Add(this.lblBitisTarihi);
            this.Controls.Add(this.dtpBaslangicTarihi);
            this.Controls.Add(this.lblBaslangicTarihi);
            this.Name = "frmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sevk Raporları";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
