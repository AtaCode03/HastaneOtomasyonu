using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmHastaKayit : Form
    {
        private HastaBLL _hastaBLL;
        private Hasta? _hasta;
        private bool _yeniKayit;

        public frmHastaKayit(string? dosyaNo = null)
        {
            InitializeComponent();
            _hastaBLL = new HastaBLL();

            if (!string.IsNullOrWhiteSpace(dosyaNo))
            {
                _hasta = _hastaBLL.HastaGetirDosyaNoIle(dosyaNo);
                _yeniKayit = _hasta == null;
            }
            else
            {
                _yeniKayit = true;
            }

            FormYukle();
        }

        private void FormYukle()
        {
            if (_hasta != null)
            {
                txtDosyaNo.Text = _hasta.DosyaNo;
                txtDosyaNo.ReadOnly = true;
                txtAd.Text = _hasta.Ad;
                txtSoyad.Text = _hasta.Soyad;
                txtTC.Text = _hasta.TC ?? string.Empty;
                txtDogumYeri.Text = _hasta.DogumYeri ?? string.Empty;
                dtpDogumTarihi.Value = _hasta.DogumTarihi ?? DateTime.Now;
                txtMedeniHal.Text = _hasta.MedeniHal ?? string.Empty;
                txtAdres.Text = _hasta.Adres ?? string.Empty;
                txtTelefon.Text = _hasta.Telefon ?? string.Empty;
                txtEposta.Text = _hasta.Eposta ?? string.Empty;
                this.Text = "Hasta Bilgileri Düzenle";
            }
            else
            {
                this.Text = "Yeni Hasta Kaydı";
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GecerlilikKontrolu())
                {
                    return;
                }

                if (_yeniKayit)
                {
                    if (string.IsNullOrWhiteSpace(txtDosyaNo.Text))
                    {
                        MessageBox.Show("Dosya No boş olamaz!", "Uyarı", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var mevcutHasta = _hastaBLL.HastaGetirDosyaNoIle(txtDosyaNo.Text);
                    if (mevcutHasta != null)
                    {
                        MessageBox.Show("Bu dosya numarası zaten kullanılıyor!", "Uyarı", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _hasta = new Hasta();
                }

                if (_hasta == null) return;

                _hasta.DosyaNo = txtDosyaNo.Text.Trim();
                _hasta.Ad = txtAd.Text.Trim();
                _hasta.Soyad = txtSoyad.Text.Trim();
                _hasta.TC = string.IsNullOrWhiteSpace(txtTC.Text) ? null : txtTC.Text.Trim();
                _hasta.DogumYeri = string.IsNullOrWhiteSpace(txtDogumYeri.Text) ? null : txtDogumYeri.Text.Trim();
                _hasta.DogumTarihi = dtpDogumTarihi.Value.Date;
                _hasta.MedeniHal = string.IsNullOrWhiteSpace(txtMedeniHal.Text) ? null : txtMedeniHal.Text.Trim();
                _hasta.Adres = string.IsNullOrWhiteSpace(txtAdres.Text) ? null : txtAdres.Text.Trim();
                _hasta.Telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? null : txtTelefon.Text.Trim();
                _hasta.Eposta = string.IsNullOrWhiteSpace(txtEposta.Text) ? null : txtEposta.Text.Trim();

                bool sonuc;
                if (_yeniKayit)
                {
                    sonuc = _hastaBLL.HastaEkle(_hasta);
                }
                else
                {
                    sonuc = _hastaBLL.HastaGuncelle(_hasta);
                }

                if (sonuc)
                {
                    MessageBox.Show("Hasta bilgileri başarıyla kaydedildi!", "Başarılı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool GecerlilikKontrolu()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad alanı zorunludur!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alanı zorunludur!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoyad.Focus();
                return false;
            }

            return true;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
