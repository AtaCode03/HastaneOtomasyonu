using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;

namespace SOHATS.UI.Forms
{
    public partial class frmDosyaAramaYardim : Form
    {
        private HastaBLL _hastaBLL;
        public string SecilenDosyaNo { get; private set; } = string.Empty;

        public frmDosyaAramaYardim()
        {
            InitializeComponent();
            _hastaBLL = new HastaBLL();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text.Trim();
                string soyad = txtSoyad.Text.Trim();

                if (string.IsNullOrWhiteSpace(ad) && string.IsNullOrWhiteSpace(soyad))
                {
                    MessageBox.Show("En az ad veya soyad bilgisi giriniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dataTable = _hastaBLL.HastaAra(ad, soyad);
                dgvHastalar.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Arama sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSec_Click(object sender, EventArgs e)
        {
            if (dgvHastalar.SelectedRows.Count > 0)
            {
                SecilenDosyaNo = dgvHastalar.SelectedRows[0].Cells["DosyaNo"].Value?.ToString() ?? string.Empty;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lütfen bir hasta seçiniz!", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvHastalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenDosyaNo = dgvHastalar.Rows[e.RowIndex].Cells["DosyaNo"].Value?.ToString() ?? string.Empty;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void txtAd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnAra_Click(sender, e);
            }
        }

        private void txtSoyad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnAra_Click(sender, e);
            }
        }
    }
}
