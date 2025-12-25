using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmPoliklinikTanitma : Form
    {
        private PoliklinikBLL _poliklinikBLL;

        public frmPoliklinikTanitma()
        {
            InitializeComponent();
            _poliklinikBLL = new PoliklinikBLL();
            FormYukle();
        }

        private void FormYukle()
        {
            ListeYukle();
        }

        private void ListeYukle()
        {
            try
            {
                var dataTable = _poliklinikBLL.TumPoliklinikleriGetir();
                dgvPoliklinikler.DataSource = dataTable;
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
                if (string.IsNullOrWhiteSpace(txtPoliklinikAdi.Text))
                {
                    MessageBox.Show("Poliklinik adı boş olamaz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Poliklinik poliklinik = new Poliklinik
                {
                    PoliklinikAdi = txtPoliklinikAdi.Text.Trim(),
                    Durum = cmbDurum.SelectedItem?.ToString() ?? "Geçerli",
                    Aciklama = txtAciklama.Text.Trim()
                };

                if (_poliklinikBLL.PoliklinikEkle(poliklinik))
                {
                    MessageBox.Show("Poliklinik başarıyla eklendi!", "Başarılı", 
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
                if (dgvPoliklinikler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellenecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int poliklinikID = Convert.ToInt32(dgvPoliklinikler.SelectedRows[0].Cells["PoliklinikID"].Value);
                
                Poliklinik? poliklinik = _poliklinikBLL.PoliklinikGetir(poliklinikID);
                if (poliklinik == null) return;

                poliklinik.PoliklinikAdi = txtPoliklinikAdi.Text.Trim();
                poliklinik.Durum = cmbDurum.SelectedItem?.ToString() ?? "Geçerli";
                poliklinik.Aciklama = txtAciklama.Text.Trim();

                if (_poliklinikBLL.PoliklinikGuncelle(poliklinik))
                {
                    MessageBox.Show("Poliklinik başarıyla güncellendi!", "Başarılı", 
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
                if (dgvPoliklinikler.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek bir kayıt seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Onay", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int poliklinikID = Convert.ToInt32(dgvPoliklinikler.SelectedRows[0].Cells["PoliklinikID"].Value);
                    
                    if (_poliklinikBLL.PoliklinikSil(poliklinikID))
                    {
                        MessageBox.Show("Poliklinik başarıyla silindi!", "Başarılı", 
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

        private void dgvPoliklinikler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPoliklinikler.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvPoliklinikler.SelectedRows[0];
                txtPoliklinikAdi.Text = row.Cells["PoliklinikAdi"].Value?.ToString() ?? string.Empty;
                cmbDurum.Text = row.Cells["Durum"].Value?.ToString() ?? "Geçerli";
                txtAciklama.Text = row.Cells["Aciklama"]?.Value?.ToString() ?? string.Empty;
            }
        }

        private void FormTemizle()
        {
            txtPoliklinikAdi.Clear();
            cmbDurum.SelectedIndex = 0;
            txtAciklama.Clear();
            dgvPoliklinikler.ClearSelection();
        }
    }
}
