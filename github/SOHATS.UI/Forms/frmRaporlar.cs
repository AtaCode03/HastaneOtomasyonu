using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;

namespace SOHATS.UI.Forms
{
    public partial class frmRaporlar : Form
    {
        private SevkBLL _sevkBLL;

        public frmRaporlar()
        {
            InitializeComponent();
            _sevkBLL = new SevkBLL();

            dtpBaslangicTarihi.Value = DateTime.Now.AddDays(-30);
            dtpBitisTarihi.Value = DateTime.Now;
            cmbTaburcuFiltresi.SelectedIndex = 0;
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime baslangic = dtpBaslangicTarihi.Value.Date;
                DateTime bitis = dtpBitisTarihi.Value.Date;

                if (baslangic > bitis)
                {
                    MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int taburcuFiltresi = cmbTaburcuFiltresi.SelectedIndex;
                var dataTable = _sevkBLL.SevkRaporuGetir(baslangic, bitis, taburcuFiltresi);
                dgvRapor.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sorgulama sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRapor.Rows.Count == 0)
                {
                    MessageBox.Show("Yazdırılacak veri bulunamadı!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Yazdırma özelliği henüz implement edilmedi. " +
                    "PrintDocument kullanarak yazdırma işlemi eklenebilir.", "Bilgi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yazdırma sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmRaporlar_Load(object sender, EventArgs e)
        {

            btnSorgula_Click(sender, e);
        }
    }
}
