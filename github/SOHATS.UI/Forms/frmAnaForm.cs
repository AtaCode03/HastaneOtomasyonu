using System;
using System.Windows.Forms;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmAnaForm : Form
    {
        private Kullanici _girisYapanKullanici;

        public frmAnaForm(Kullanici kullanici)
        {
            InitializeComponent();
            _girisYapanKullanici = kullanici;
            YetkiKontrol();
        }

        private void YetkiKontrol()
        {

            if (_girisYapanKullanici.Yetki != "Admin")
            {
                menuReferanslar.Visible = false;
            }
        }

        private void menuPoliklinikTanitma_Click(object sender, EventArgs e)
        {
            frmPoliklinikTanitma frm = new frmPoliklinikTanitma();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuKullaniciTanitma_Click(object sender, EventArgs e)
        {
            frmKullaniciTanitma frm = new frmKullaniciTanitma();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuDoktorTanitma_Click(object sender, EventArgs e)
        {
            frmDoktorTanitma frm = new frmDoktorTanitma();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuHastaKabul_Click(object sender, EventArgs e)
        {
            frmHastaIslemleri frm = new frmHastaIslemleri();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuRaporlar_Click(object sender, EventArgs e)
        {
            frmRaporlar frm = new frmRaporlar();
            frm.MdiParent = this;
            frm.Show();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmAnaForm_Load(object sender, EventArgs e)
        {
            lblKullaniciBilgisi.Text = $"Kullanıcı: {_girisYapanKullanici.Ad} {_girisYapanKullanici.Soyad} ({_girisYapanKullanici.Yetki})";
        }
    }
}
