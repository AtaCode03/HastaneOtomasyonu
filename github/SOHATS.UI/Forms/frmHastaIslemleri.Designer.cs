namespace SOHATS.UI.Forms
{
    partial class frmHastaIslemleri
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox gbHastaBilgileri;
        private System.Windows.Forms.Label lblDosyaNo;
        private System.Windows.Forms.TextBox txtDosyaNo;
        private System.Windows.Forms.Button btnBul;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.Label lblDogumYeri;
        private System.Windows.Forms.TextBox txtDogumYeri;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label lblMedeniHal;
        private System.Windows.Forms.TextBox txtMedeniHal;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnHastaBilgileri;
        private System.Windows.Forms.GroupBox gbSevkBilgileri;
        private System.Windows.Forms.Label lblPoliklinik;
        private System.Windows.Forms.ComboBox cmbPoliklinik;
        private System.Windows.Forms.Label lblSevkTarihi;
        private System.Windows.Forms.DateTimePicker dtpSevkTarihi;
        private System.Windows.Forms.Label lblSiraNo;
        private System.Windows.Forms.TextBox txtSiraNo;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.GroupBox gbIslemler;
        private System.Windows.Forms.Label lblIslem;
        private System.Windows.Forms.ComboBox cmbIslem;
        private System.Windows.Forms.Label lblDoktorKodu;
        private System.Windows.Forms.TextBox txtDoktorKodu;
        private System.Windows.Forms.Label lblMiktar;
        private System.Windows.Forms.NumericUpDown numMiktar;
        private System.Windows.Forms.Button btnIslemEkle;
        private System.Windows.Forms.DataGridView dgvYapilanIslemler;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.TextBox txtToplamTutar;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTaburcu;
        private System.Windows.Forms.Button btnYeni;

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
            this.gbHastaBilgileri = new System.Windows.Forms.GroupBox();
            this.btnHastaBilgileri = new System.Windows.Forms.Button();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtMedeniHal = new System.Windows.Forms.TextBox();
            this.lblMedeniHal = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.txtDogumYeri = new System.Windows.Forms.TextBox();
            this.lblDogumYeri = new System.Windows.Forms.Label();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.lblTC = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.btnBul = new System.Windows.Forms.Button();
            this.txtDosyaNo = new System.Windows.Forms.TextBox();
            this.lblDosyaNo = new System.Windows.Forms.Label();
            this.gbSevkBilgileri = new System.Windows.Forms.GroupBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtSiraNo = new System.Windows.Forms.TextBox();
            this.lblSiraNo = new System.Windows.Forms.Label();
            this.dtpSevkTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblSevkTarihi = new System.Windows.Forms.Label();
            this.cmbPoliklinik = new System.Windows.Forms.ComboBox();
            this.lblPoliklinik = new System.Windows.Forms.Label();
            this.gbIslemler = new System.Windows.Forms.GroupBox();
            this.dgvYapilanIslemler = new System.Windows.Forms.DataGridView();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.btnIslemEkle = new System.Windows.Forms.Button();
            this.numMiktar = new System.Windows.Forms.NumericUpDown();
            this.lblMiktar = new System.Windows.Forms.Label();
            this.txtDoktorKodu = new System.Windows.Forms.TextBox();
            this.lblDoktorKodu = new System.Windows.Forms.Label();
            this.cmbIslem = new System.Windows.Forms.ComboBox();
            this.lblIslem = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTaburcu = new System.Windows.Forms.Button();
            this.btnYeni = new System.Windows.Forms.Button();
            this.gbHastaBilgileri.SuspendLayout();
            this.gbSevkBilgileri.SuspendLayout();
            this.gbIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYapilanIslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMiktar)).BeginInit();
            this.SuspendLayout();

            this.gbHastaBilgileri.Controls.Add(this.btnHastaBilgileri);
            this.gbHastaBilgileri.Controls.Add(this.txtAdres);
            this.gbHastaBilgileri.Controls.Add(this.lblAdres);
            this.gbHastaBilgileri.Controls.Add(this.txtTelefon);
            this.gbHastaBilgileri.Controls.Add(this.lblTelefon);
            this.gbHastaBilgileri.Controls.Add(this.txtMedeniHal);
            this.gbHastaBilgileri.Controls.Add(this.lblMedeniHal);
            this.gbHastaBilgileri.Controls.Add(this.dtpDogumTarihi);
            this.gbHastaBilgileri.Controls.Add(this.lblDogumTarihi);
            this.gbHastaBilgileri.Controls.Add(this.txtDogumYeri);
            this.gbHastaBilgileri.Controls.Add(this.lblDogumYeri);
            this.gbHastaBilgileri.Controls.Add(this.txtTC);
            this.gbHastaBilgileri.Controls.Add(this.lblTC);
            this.gbHastaBilgileri.Controls.Add(this.txtSoyad);
            this.gbHastaBilgileri.Controls.Add(this.lblSoyad);
            this.gbHastaBilgileri.Controls.Add(this.txtAd);
            this.gbHastaBilgileri.Controls.Add(this.lblAd);
            this.gbHastaBilgileri.Controls.Add(this.btnBul);
            this.gbHastaBilgileri.Controls.Add(this.txtDosyaNo);
            this.gbHastaBilgileri.Controls.Add(this.lblDosyaNo);
            this.gbHastaBilgileri.Location = new System.Drawing.Point(12, 12);
            this.gbHastaBilgileri.Name = "gbHastaBilgileri";
            this.gbHastaBilgileri.Size = new System.Drawing.Size(600, 280);
            this.gbHastaBilgileri.TabIndex = 0;
            this.gbHastaBilgileri.TabStop = false;
            this.gbHastaBilgileri.Text = "Hasta Bilgileri";

            this.btnHastaBilgileri.Location = new System.Drawing.Point(490, 25);
            this.btnHastaBilgileri.Name = "btnHastaBilgileri";
            this.btnHastaBilgileri.Size = new System.Drawing.Size(100, 25);
            this.btnHastaBilgileri.TabIndex = 20;
            this.btnHastaBilgileri.Text = "Hasta Bilgileri";
            this.btnHastaBilgileri.UseVisualStyleBackColor = true;
            this.btnHastaBilgileri.Click += new System.EventHandler(this.btnHastaBilgileri_Click);

            this.txtAdres.Location = new System.Drawing.Point(100, 200);
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.ReadOnly = true;
            this.txtAdres.Size = new System.Drawing.Size(300, 60);
            this.txtAdres.TabIndex = 19;

            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(20, 203);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(40, 15);
            this.lblAdres.TabIndex = 18;
            this.lblAdres.Text = "Adres:";

            this.txtTelefon.Location = new System.Drawing.Point(100, 170);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.ReadOnly = true;
            this.txtTelefon.Size = new System.Drawing.Size(150, 23);
            this.txtTelefon.TabIndex = 17;

            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(20, 173);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(48, 15);
            this.lblTelefon.TabIndex = 16;
            this.lblTelefon.Text = "Telefon:";

            this.txtMedeniHal.Location = new System.Drawing.Point(100, 140);
            this.txtMedeniHal.Name = "txtMedeniHal";
            this.txtMedeniHal.ReadOnly = true;
            this.txtMedeniHal.Size = new System.Drawing.Size(150, 23);
            this.txtMedeniHal.TabIndex = 15;

            this.lblMedeniHal.AutoSize = true;
            this.lblMedeniHal.Location = new System.Drawing.Point(20, 143);
            this.lblMedeniHal.Name = "lblMedeniHal";
            this.lblMedeniHal.Size = new System.Drawing.Size(71, 15);
            this.lblMedeniHal.TabIndex = 14;
            this.lblMedeniHal.Text = "Medeni Hal:";

            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(380, 110);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(150, 23);
            this.dtpDogumTarihi.TabIndex = 13;

            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Location = new System.Drawing.Point(300, 113);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(80, 15);
            this.lblDogumTarihi.TabIndex = 12;
            this.lblDogumTarihi.Text = "Doğum Tarihi:";

            this.txtDogumYeri.Location = new System.Drawing.Point(100, 110);
            this.txtDogumYeri.Name = "txtDogumYeri";
            this.txtDogumYeri.ReadOnly = true;
            this.txtDogumYeri.Size = new System.Drawing.Size(150, 23);
            this.txtDogumYeri.TabIndex = 11;

            this.lblDogumYeri.AutoSize = true;
            this.lblDogumYeri.Location = new System.Drawing.Point(20, 113);
            this.lblDogumYeri.Name = "lblDogumYeri";
            this.lblDogumYeri.Size = new System.Drawing.Size(70, 15);
            this.lblDogumYeri.TabIndex = 10;
            this.lblDogumYeri.Text = "Doğum Yeri:";

            this.txtTC.Location = new System.Drawing.Point(100, 80);
            this.txtTC.Name = "txtTC";
            this.txtTC.ReadOnly = true;
            this.txtTC.Size = new System.Drawing.Size(150, 23);
            this.txtTC.TabIndex = 9;

            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(20, 83);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(26, 15);
            this.lblTC.TabIndex = 8;
            this.lblTC.Text = "TC:";

            this.txtSoyad.Location = new System.Drawing.Point(380, 50);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.ReadOnly = true;
            this.txtSoyad.Size = new System.Drawing.Size(150, 23);
            this.txtSoyad.TabIndex = 7;

            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(300, 53);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(42, 15);
            this.lblSoyad.TabIndex = 6;
            this.lblSoyad.Text = "Soyad:";

            this.txtAd.Location = new System.Drawing.Point(100, 50);
            this.txtAd.Name = "txtAd";
            this.txtAd.ReadOnly = true;
            this.txtAd.Size = new System.Drawing.Size(150, 23);
            this.txtAd.TabIndex = 5;

            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 53);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(25, 15);
            this.lblAd.TabIndex = 4;
            this.lblAd.Text = "Ad:";

            this.btnBul.Location = new System.Drawing.Point(380, 25);
            this.btnBul.Name = "btnBul";
            this.btnBul.Size = new System.Drawing.Size(100, 25);
            this.btnBul.TabIndex = 3;
            this.btnBul.Text = "Bul";
            this.btnBul.UseVisualStyleBackColor = true;
            this.btnBul.Click += new System.EventHandler(this.btnBul_Click);

            this.txtDosyaNo.Location = new System.Drawing.Point(100, 25);
            this.txtDosyaNo.Name = "txtDosyaNo";
            this.txtDosyaNo.Size = new System.Drawing.Size(270, 23);
            this.txtDosyaNo.TabIndex = 2;
            this.txtDosyaNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDosyaNo_KeyPress);

            this.lblDosyaNo.AutoSize = true;
            this.lblDosyaNo.Location = new System.Drawing.Point(20, 28);
            this.lblDosyaNo.Name = "lblDosyaNo";
            this.lblDosyaNo.Size = new System.Drawing.Size(62, 15);
            this.lblDosyaNo.TabIndex = 1;
            this.lblDosyaNo.Text = "Dosya No:";

            this.gbSevkBilgileri.Controls.Add(this.txtAciklama);
            this.gbSevkBilgileri.Controls.Add(this.lblAciklama);
            this.gbSevkBilgileri.Controls.Add(this.txtSiraNo);
            this.gbSevkBilgileri.Controls.Add(this.lblSiraNo);
            this.gbSevkBilgileri.Controls.Add(this.dtpSevkTarihi);
            this.gbSevkBilgileri.Controls.Add(this.lblSevkTarihi);
            this.gbSevkBilgileri.Controls.Add(this.cmbPoliklinik);
            this.gbSevkBilgileri.Controls.Add(this.lblPoliklinik);
            this.gbSevkBilgileri.Location = new System.Drawing.Point(630, 12);
            this.gbSevkBilgileri.Name = "gbSevkBilgileri";
            this.gbSevkBilgileri.Size = new System.Drawing.Size(350, 200);
            this.gbSevkBilgileri.TabIndex = 1;
            this.gbSevkBilgileri.TabStop = false;
            this.gbSevkBilgileri.Text = "Sevk Bilgileri";

            this.txtAciklama.Location = new System.Drawing.Point(100, 110);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(230, 70);
            this.txtAciklama.TabIndex = 7;

            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(20, 113);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(59, 15);
            this.lblAciklama.TabIndex = 6;
            this.lblAciklama.Text = "Açıklama:";

            this.txtSiraNo.Location = new System.Drawing.Point(100, 80);
            this.txtSiraNo.Name = "txtSiraNo";
            this.txtSiraNo.ReadOnly = true;
            this.txtSiraNo.Size = new System.Drawing.Size(150, 23);
            this.txtSiraNo.TabIndex = 5;

            this.lblSiraNo.AutoSize = true;
            this.lblSiraNo.Location = new System.Drawing.Point(20, 83);
            this.lblSiraNo.Name = "lblSiraNo";
            this.lblSiraNo.Size = new System.Drawing.Size(50, 15);
            this.lblSiraNo.TabIndex = 4;
            this.lblSiraNo.Text = "Sıra No:";

            this.dtpSevkTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSevkTarihi.Location = new System.Drawing.Point(100, 50);
            this.dtpSevkTarihi.Name = "dtpSevkTarihi";
            this.dtpSevkTarihi.Size = new System.Drawing.Size(150, 23);
            this.dtpSevkTarihi.TabIndex = 3;

            this.lblSevkTarihi.AutoSize = true;
            this.lblSevkTarihi.Location = new System.Drawing.Point(20, 53);
            this.lblSevkTarihi.Name = "lblSevkTarihi";
            this.lblSevkTarihi.Size = new System.Drawing.Size(69, 15);
            this.lblSevkTarihi.TabIndex = 2;
            this.lblSevkTarihi.Text = "Sevk Tarihi:";

            this.cmbPoliklinik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPoliklinik.FormattingEnabled = true;
            this.cmbPoliklinik.Location = new System.Drawing.Point(100, 20);
            this.cmbPoliklinik.Name = "cmbPoliklinik";
            this.cmbPoliklinik.Size = new System.Drawing.Size(230, 23);
            this.cmbPoliklinik.TabIndex = 1;
            this.cmbPoliklinik.SelectedIndexChanged += new System.EventHandler(this.cmbPoliklinik_SelectedIndexChanged);

            this.lblPoliklinik.AutoSize = true;
            this.lblPoliklinik.Location = new System.Drawing.Point(20, 23);
            this.lblPoliklinik.Name = "lblPoliklinik";
            this.lblPoliklinik.Size = new System.Drawing.Size(58, 15);
            this.lblPoliklinik.TabIndex = 0;
            this.lblPoliklinik.Text = "Poliklinik:";

            this.gbIslemler.Controls.Add(this.dgvYapilanIslemler);
            this.gbIslemler.Controls.Add(this.txtToplamTutar);
            this.gbIslemler.Controls.Add(this.lblToplamTutar);
            this.gbIslemler.Controls.Add(this.btnIslemEkle);
            this.gbIslemler.Controls.Add(this.numMiktar);
            this.gbIslemler.Controls.Add(this.lblMiktar);
            this.gbIslemler.Controls.Add(this.txtDoktorKodu);
            this.gbIslemler.Controls.Add(this.lblDoktorKodu);
            this.gbIslemler.Controls.Add(this.cmbIslem);
            this.gbIslemler.Controls.Add(this.lblIslem);
            this.gbIslemler.Location = new System.Drawing.Point(12, 310);
            this.gbIslemler.Name = "gbIslemler";
            this.gbIslemler.Size = new System.Drawing.Size(970, 350);
            this.gbIslemler.TabIndex = 2;
            this.gbIslemler.TabStop = false;
            this.gbIslemler.Text = "Yapılan Tahlil ve İşlemler";

            this.dgvYapilanIslemler.AllowUserToAddRows = false;
            this.dgvYapilanIslemler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYapilanIslemler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYapilanIslemler.Location = new System.Drawing.Point(20, 100);
            this.dgvYapilanIslemler.Name = "dgvYapilanIslemler";
            this.dgvYapilanIslemler.ReadOnly = true;
            this.dgvYapilanIslemler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYapilanIslemler.Size = new System.Drawing.Size(930, 200);
            this.dgvYapilanIslemler.TabIndex = 9;
            this.dgvYapilanIslemler.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvYapilanIslemler_UserDeletingRow);
            this.dgvYapilanIslemler.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvYapilanIslemler_RowsRemoved);

            this.txtToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.txtToplamTutar.Location = new System.Drawing.Point(120, 310);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.ReadOnly = true;
            this.txtToplamTutar.Size = new System.Drawing.Size(150, 23);
            this.txtToplamTutar.TabIndex = 8;
            this.txtToplamTutar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.lblToplamTutar.AutoSize = true;
            this.lblToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblToplamTutar.Location = new System.Drawing.Point(20, 313);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(99, 17);
            this.lblToplamTutar.TabIndex = 7;
            this.lblToplamTutar.Text = "Toplam Tutar:";

            this.btnIslemEkle.Location = new System.Drawing.Point(800, 55);
            this.btnIslemEkle.Name = "btnIslemEkle";
            this.btnIslemEkle.Size = new System.Drawing.Size(100, 30);
            this.btnIslemEkle.TabIndex = 6;
            this.btnIslemEkle.Text = "İşlem Ekle";
            this.btnIslemEkle.UseVisualStyleBackColor = true;
            this.btnIslemEkle.Click += new System.EventHandler(this.btnIslemEkle_Click);

            this.numMiktar.Location = new System.Drawing.Point(680, 60);
            this.numMiktar.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMiktar.Name = "numMiktar";
            this.numMiktar.Size = new System.Drawing.Size(100, 23);
            this.numMiktar.TabIndex = 5;
            this.numMiktar.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});

            this.lblMiktar.AutoSize = true;
            this.lblMiktar.Location = new System.Drawing.Point(620, 63);
            this.lblMiktar.Name = "lblMiktar";
            this.lblMiktar.Size = new System.Drawing.Size(46, 15);
            this.lblMiktar.TabIndex = 4;
            this.lblMiktar.Text = "Miktar:";

            this.txtDoktorKodu.Location = new System.Drawing.Point(440, 60);
            this.txtDoktorKodu.Name = "txtDoktorKodu";
            this.txtDoktorKodu.Size = new System.Drawing.Size(150, 23);
            this.txtDoktorKodu.TabIndex = 3;

            this.lblDoktorKodu.AutoSize = true;
            this.lblDoktorKodu.Location = new System.Drawing.Point(340, 63);
            this.lblDoktorKodu.Name = "lblDoktorKodu";
            this.lblDoktorKodu.Size = new System.Drawing.Size(76, 15);
            this.lblDoktorKodu.TabIndex = 2;
            this.lblDoktorKodu.Text = "Doktor Kodu:";

            this.cmbIslem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslem.FormattingEnabled = true;
            this.cmbIslem.Location = new System.Drawing.Point(100, 60);
            this.cmbIslem.Name = "cmbIslem";
            this.cmbIslem.Size = new System.Drawing.Size(220, 23);
            this.cmbIslem.TabIndex = 1;

            this.lblIslem.AutoSize = true;
            this.lblIslem.Location = new System.Drawing.Point(20, 63);
            this.lblIslem.Name = "lblIslem";
            this.lblIslem.Size = new System.Drawing.Size(38, 15);
            this.lblIslem.TabIndex = 0;
            this.lblIslem.Text = "İşlem:";

            this.btnKaydet.Location = new System.Drawing.Point(630, 680);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(100, 35);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.btnTaburcu.Location = new System.Drawing.Point(750, 680);
            this.btnTaburcu.Name = "btnTaburcu";
            this.btnTaburcu.Size = new System.Drawing.Size(100, 35);
            this.btnTaburcu.TabIndex = 4;
            this.btnTaburcu.Text = "Taburcu";
            this.btnTaburcu.UseVisualStyleBackColor = true;
            this.btnTaburcu.Click += new System.EventHandler(this.btnTaburcu_Click);

            this.btnYeni.Location = new System.Drawing.Point(870, 680);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(100, 35);
            this.btnYeni.TabIndex = 5;
            this.btnYeni.Text = "Yeni";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 730);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.btnTaburcu);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.gbIslemler);
            this.Controls.Add(this.gbSevkBilgileri);
            this.Controls.Add(this.gbHastaBilgileri);
            this.Name = "frmHastaIslemleri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta İşlemleri";
            this.gbHastaBilgileri.ResumeLayout(false);
            this.gbHastaBilgileri.PerformLayout();
            this.gbSevkBilgileri.ResumeLayout(false);
            this.gbSevkBilgileri.PerformLayout();
            this.gbIslemler.ResumeLayout(false);
            this.gbIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYapilanIslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMiktar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
