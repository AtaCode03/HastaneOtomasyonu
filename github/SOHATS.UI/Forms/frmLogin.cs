using System;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmLogin : Form
    {
        private KullaniciBLL _kullaniciBLL;

        public frmLogin()
        {
            InitializeComponent();
            _kullaniciBLL = new KullaniciBLL();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                string kullaniciKodu = txtKullaniciAdi.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (string.IsNullOrWhiteSpace(kullaniciKodu) || string.IsNullOrWhiteSpace(sifre))
                {
                    MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Kullanici? kullanici = _kullaniciBLL.KullaniciGiris(kullaniciKodu, sifre);

                if (kullanici != null)
                {

                    frmAnaForm anaForm = new frmAnaForm(kullanici);
                    this.Hide();
                    anaForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Yanlış kullanıcı adı ve/veya şifre!", "Hata", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtKullaniciAdi.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtSifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnGiris_Click(sender, e);
            }
        }

        private void txtKullaniciAdi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtSifre.Focus();
            }
        }
    }
}
