using System;
using System.Data;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmDoktorTanitma : Form
    {
        private DoktorBLL _doktorBLL;
        private PoliklinikBLL _poliklinikBLL;

        public frmDoktorTanitma()
        {
            InitializeComponent();
            _doktorBLL = new DoktorBLL();
            _poliklinikBLL = new PoliklinikBLL();
            FormYukle();
        }

        private void FormYukle()
        {
            PoliklinikleriYukle();
            ListeYukle();
        }

        private void PoliklinikleriYukle()
        {
            try
            {
                var dataTable = _poliklinikBLL.AktifPoliklinikleriGetir();
                cmbPoliklinik.DataSource = dataTable;
                cmbPoliklinik.DisplayMember = "PoliklinikAdi";
                cmbPoliklinik.ValueMember = "PoliklinikID";
                cmbPoliklinik.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Poliklinikler yüklenirken hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeYukle()
        {
            try
            {
                var dataTable = _doktorBLL.TumDoktorlariGetir();
                dgvDoktorlar.DataSource = dataTable;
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

                Doktor doktor = new Doktor
                {
                    DoktorKodu = txtDoktorKodu.Text.Trim(),
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    PoliklinikID = Convert.ToInt32(cmbPoliklinik.SelectedValue),
                    Aktif = true
                };

                if (_doktorBLL.DoktorEkle(doktor))
                {
                    MessageBox.Show("Doktor başarıyla eklendi!", "Başarılı", 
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
                if (dgvDoktorlar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!GecerlilikKontrolu())
                {
                    return;
                }

                int doktorID = Convert.ToInt32(dgvDoktorlar.SelectedRows[0].Cells["DoktorID"].Value);
                
                Doktor doktor = new Doktor
                {
                    DoktorID = doktorID,
                    DoktorKodu = txtDoktorKodu.Text.Trim(),
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    PoliklinikID = Convert.ToInt32(cmbPoliklinik.SelectedValue),
                    Aktif = chkAktif.Checked
                };

                if (_doktorBLL.DoktorGuncelle(doktor))
                {
                    MessageBox.Show("Doktor başarıyla güncellendi!", "Başarılı", 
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
                if (dgvDoktorlar.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Onay", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int doktorID = Convert.ToInt32(dgvDoktorlar.SelectedRows[0].Cells["DoktorID"].Value);
                    
                    if (_doktorBLL.DoktorSil(doktorID))
                    {
                        MessageBox.Show("Doktor başarıyla silindi!", "Başarılı", 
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

        private void dgvDoktorlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDoktorlar.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDoktorlar.SelectedRows[0];
                txtDoktorKodu.Text = row.Cells["DoktorKodu"].Value?.ToString() ?? string.Empty;
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? string.Empty;
                txtSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? string.Empty;
                
                int poliklinikID = Convert.ToInt32(row.Cells["PoliklinikID"].Value);
                cmbPoliklinik.SelectedValue = poliklinikID;
                
                chkAktif.Checked = Convert.ToBoolean(row.Cells["Aktif"]?.Value ?? true);
            }
        }

        private bool GecerlilikKontrolu()
        {
            if (string.IsNullOrWhiteSpace(txtDoktorKodu.Text))
            {
                MessageBox.Show("Doktor kodu boş olamaz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad boş olamaz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbPoliklinik.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir poliklinik seçiniz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void FormTemizle()
        {
            txtDoktorKodu.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            cmbPoliklinik.SelectedIndex = -1;
            chkAktif.Checked = true;
            dgvDoktorlar.ClearSelection();
        }
    }
}
