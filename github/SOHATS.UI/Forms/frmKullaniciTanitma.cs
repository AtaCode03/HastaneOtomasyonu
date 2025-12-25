using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmKullaniciTanitma : Form
    {
        private KullaniciBLL _kullaniciBLL;

        public frmKullaniciTanitma()
        {
            InitializeComponent();
            _kullaniciBLL = new KullaniciBLL();
            FormYukle();
        }

        private void FormYukle()
        {
            ListeYukle();
            cmbYetki.SelectedIndex = 1; // Varsayılan olarak Personel seçili
        }

        private void ListeYukle()
        {
            try
            {
                var dataTable = _kullaniciBLL.TumKullanicilariGetir();
                dgvKullanicilar.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Liste yüklenirken hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!GecerlilikKontrolu())
                {
                    return;
                }

                Kullanici kullanici = new Kullanici
                {
                    KullaniciKodu = txtKullaniciKodu.Text.Trim(),
                    Sifre = txtSifre.Text.Trim(),
                    Yetki = cmbYetki.SelectedItem?.ToString() ?? "Personel",
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Aktif = true
                };

                if (_kullaniciBLL.KullaniciEkle(kullanici))
                {
                    MessageBox.Show("Kullanıcı başarıyla eklendi!", "Başarılı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormTemizle();
                    ListeYukle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ekleme sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKullanicilar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int kullaniciID = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["KullaniciID"].Value);
                
                Kullanici kullanici = new Kullanici
                {
                    KullaniciID = kullaniciID,
                    KullaniciKodu = txtKullaniciKodu.Text.Trim(),
                    Sifre = string.IsNullOrWhiteSpace(txtSifre.Text) ? 
                        dgvKullanicilar.SelectedRows[0].Cells["Sifre"]?.Value?.ToString() ?? "" : 
                        txtSifre.Text.Trim(),
                    Yetki = cmbYetki.SelectedItem?.ToString() ?? "Personel",
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Aktif = chkAktif.Checked
                };

                if (_kullaniciBLL.KullaniciGuncelle(kullanici))
                {
                    MessageBox.Show("Kullanıcı başarıyla güncellendi!", "Başarılı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormTemizle();
                    ListeYukle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKullanicilar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Onay", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int kullaniciID = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["KullaniciID"].Value);
                    
                    if (_kullaniciBLL.KullaniciSil(kullaniciID))
                    {
                        MessageBox.Show("Kullanıcı başarıyla silindi!", "Başarılı", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormTemizle();
                        ListeYukle();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvKullanicilar.SelectedRows[0];
                txtKullaniciKodu.Text = row.Cells["KullaniciKodu"].Value?.ToString() ?? string.Empty;
                txtSifre.Clear(); // Güvenlik için şifre gösterilmez
                cmbYetki.Text = row.Cells["Yetki"].Value?.ToString() ?? "Personel";
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? string.Empty;
                txtSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? string.Empty;
                chkAktif.Checked = Convert.ToBoolean(row.Cells["Aktif"]?.Value ?? true);
            }
        }

        private bool GecerlilikKontrolu()
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciKodu.Text))
            {
                MessageBox.Show("Kullanıcı kodu boş olamaz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre boş olamaz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad boş olamaz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void FormTemizle()
        {
            txtKullaniciKodu.Clear();
            txtSifre.Clear();
            cmbYetki.SelectedIndex = 1;
            txtAd.Clear();
            txtSoyad.Clear();
            chkAktif.Checked = true;
            dgvKullanicilar.ClearSelection();
        }
    }
}
