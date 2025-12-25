using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SOHATS.Business.BLL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.UI.Forms
{
    public partial class frmHastaIslemleri : Form
    {
        private HastaBLL _hastaBLL;
        private PoliklinikBLL _poliklinikBLL;
        private DoktorBLL _doktorBLL;
        private SevkBLL _sevkBLL;
        private IslemBLL _islemBLL;
        private YapilanIslemBLL _yapilanIslemBLL;

        private Hasta? _seciliHasta;
        private int _mevcutSevkID = 0;
        private DataTable _islemlerTablosu;

        public frmHastaIslemleri()
        {
            InitializeComponent();
            _hastaBLL = new HastaBLL();
            _poliklinikBLL = new PoliklinikBLL();
            _doktorBLL = new DoktorBLL();
            _sevkBLL = new SevkBLL();
            _islemBLL = new IslemBLL();
            _yapilanIslemBLL = new YapilanIslemBLL();

            FormYukle();
        }

        private void FormYukle()
        {

            DataTable poliklinikler = _poliklinikBLL.AktifPoliklinikleriGetir();
            cmbPoliklinik.DataSource = poliklinikler;
            cmbPoliklinik.DisplayMember = "PoliklinikAdi";
            cmbPoliklinik.ValueMember = "PoliklinikID";
            cmbPoliklinik.SelectedIndex = -1;

            _islemlerTablosu = _islemBLL.AktifIslemleriGetir();
            cmbIslem.DataSource = _islemlerTablosu;
            cmbIslem.DisplayMember = "IslemAdi";
            cmbIslem.ValueMember = "IslemID";
            cmbIslem.SelectedIndex = -1;

            dtpSevkTarihi.Value = DateTime.Now;

            dgvYapilanIslemler.AutoGenerateColumns = false;
            DataGridViewColumnCollection columns = dgvYapilanIslemler.Columns;
            
            if (columns.Count == 0)
            {
                columns.Add(new DataGridViewTextBoxColumn { Name = "IslemAdi", HeaderText = "İşlem Adı", DataPropertyName = "IslemAdi", Width = 200 });
                columns.Add(new DataGridViewTextBoxColumn { Name = "DoktorKodu", HeaderText = "Doktor Kodu", DataPropertyName = "DoktorKodu", Width = 100 });
                columns.Add(new DataGridViewTextBoxColumn { Name = "Miktar", HeaderText = "Miktar", DataPropertyName = "Miktar", Width = 80 });
                columns.Add(new DataGridViewTextBoxColumn { Name = "BirimFiyat", HeaderText = "Birim Fiyat", DataPropertyName = "BirimFiyat", Width = 100 });
                columns.Add(new DataGridViewTextBoxColumn { Name = "ToplamTutar", HeaderText = "Toplam Tutar", DataPropertyName = "ToplamTutar", Width = 120 });
            }

            ToplamTutariHesapla();
        }

        private void txtDosyaNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                DosyaNoAra(txtDosyaNo.Text.Trim());
            }
        }

        private void DosyaNoAra(string dosyaNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dosyaNo))
                {
                    MessageBox.Show("Lütfen dosya numarası giriniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _seciliHasta = _hastaBLL.HastaGetirDosyaNoIle(dosyaNo);

                if (_seciliHasta != null)
                {
                    txtAd.Text = _seciliHasta.Ad;
                    txtSoyad.Text = _seciliHasta.Soyad;
                    txtTC.Text = _seciliHasta.TC ?? string.Empty;
                    txtDogumYeri.Text = _seciliHasta.DogumYeri ?? string.Empty;
                    dtpDogumTarihi.Value = _seciliHasta.DogumTarihi ?? DateTime.Now;
                    txtMedeniHal.Text = _seciliHasta.MedeniHal ?? string.Empty;
                    txtTelefon.Text = _seciliHasta.Telefon ?? string.Empty;
                    txtAdres.Text = _seciliHasta.Adres ?? string.Empty;

                    if (cmbPoliklinik.SelectedIndex >= 0)
                    {
                        SiraNoGuncelle();
                    }
                }
                else
                {
                    MessageBox.Show("Bu dosya numarasına ait hasta bulunamadı!", "Bilgi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    HastaBilgileriniTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            frmDosyaAramaYardim frm = new frmDosyaAramaYardim();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtDosyaNo.Text = frm.SecilenDosyaNo;
                DosyaNoAra(frm.SecilenDosyaNo);
            }
        }

        private void btnHastaBilgileri_Click(object sender, EventArgs e)
        {
            string dosyaNo = txtDosyaNo.Text.Trim();
            frmHastaKayit frm = new frmHastaKayit(dosyaNo);
            if (frm.ShowDialog() == DialogResult.OK)
            {

                if (!string.IsNullOrWhiteSpace(dosyaNo))
                {
                    DosyaNoAra(dosyaNo);
                }
            }
        }

        private void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPoliklinik.SelectedIndex >= 0 && !string.IsNullOrWhiteSpace(txtDosyaNo.Text))
            {
                SiraNoGuncelle();
            }
        }

        private void SiraNoGuncelle()
        {
            try
            {
                if (cmbPoliklinik.SelectedIndex >= 0 && !string.IsNullOrWhiteSpace(txtDosyaNo.Text))
                {
                    int poliklinikID = Convert.ToInt32(cmbPoliklinik.SelectedValue);
                    DateTime sevkTarihi = dtpSevkTarihi.Value.Date;
                    int siraNo = _sevkBLL.SiraNoOlustur(txtDosyaNo.Text, sevkTarihi, poliklinikID);
                    txtSiraNo.Text = siraNo.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sıra no hesaplanırken hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIslemEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbIslem.SelectedIndex < 0)
                {
                    MessageBox.Show("Lütfen bir işlem seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int islemID = Convert.ToInt32(cmbIslem.SelectedValue);
                DataRow islemRow = _islemlerTablosu.Rows.Cast<DataRow>()
                    .FirstOrDefault(r => Convert.ToInt32(r["IslemID"]) == islemID);

                if (islemRow == null) return;

                string islemAdi = islemRow["IslemAdi"].ToString() ?? string.Empty;
                decimal birimFiyat = Convert.ToDecimal(islemRow["BirimFiyat"]);
                string doktorKodu = txtDoktorKodu.Text.Trim();
                int miktar = (int)numMiktar.Value;

                if (miktar <= 0)
                {
                    MessageBox.Show("Miktar sıfırdan büyük olmalıdır!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal toplamTutar = miktar * birimFiyat;

                DataGridViewRow yeniSatir = new DataGridViewRow();
                yeniSatir.CreateCells(dgvYapilanIslemler);
                yeniSatir.Cells[0].Value = islemAdi;
                yeniSatir.Cells[1].Value = doktorKodu;
                yeniSatir.Cells[2].Value = miktar;
                yeniSatir.Cells[3].Value = birimFiyat;
                yeniSatir.Cells[4].Value = toplamTutar;
                yeniSatir.Tag = islemID; // IslemID'yi sakla

                dgvYapilanIslemler.Rows.Add(yeniSatir);

                ToplamTutariHesapla();

                cmbIslem.SelectedIndex = -1;
                txtDoktorKodu.Clear();
                numMiktar.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem eklenirken hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToplamTutariHesapla()
        {
            decimal toplam = 0;
            foreach (DataGridViewRow row in dgvYapilanIslemler.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    toplam += Convert.ToDecimal(row.Cells[4].Value);
                }
            }
            txtToplamTutar.Text = toplam.ToString("N2");
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDosyaNo.Text))
                {
                    MessageBox.Show("Lütfen dosya numarası giriniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPoliklinik.SelectedIndex < 0)
                {
                    MessageBox.Show("Lütfen bir poliklinik seçiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvYapilanIslemler.Rows.Count == 0)
                {
                    MessageBox.Show("En az bir işlem eklemelisiniz!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_seciliHasta == null)
                {
                    _seciliHasta = _hastaBLL.HastaGetirDosyaNoIle(txtDosyaNo.Text);
                    if (_seciliHasta == null)
                    {
                        MessageBox.Show("Hasta kaydı bulunamadı! Lütfen önce hasta bilgilerini kaydedin.", 
                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Sevk sevk = new Sevk
                {
                    DosyaNo = txtDosyaNo.Text,
                    SevkTarihi = dtpSevkTarihi.Value.Date,
                    PoliklinikID = Convert.ToInt32(cmbPoliklinik.SelectedValue),
                    Saat = DateTime.Now.TimeOfDay,
                    SiraNo = string.IsNullOrWhiteSpace(txtSiraNo.Text) ? 
                        1 : Convert.ToInt32(txtSiraNo.Text),
                    Aciklama = txtAciklama.Text.Trim()
                };

                int sevkID = _sevkBLL.SevkEkle(sevk);
                _mevcutSevkID = sevkID;

                foreach (DataGridViewRow row in dgvYapilanIslemler.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        YapilanIslem yapilanIslem = new YapilanIslem
                        {
                            SevkID = sevkID,
                            IslemID = Convert.ToInt32(row.Tag),
                            DoktorKodu = row.Cells[1].Value?.ToString(),
                            Miktar = Convert.ToInt32(row.Cells[2].Value),
                            BirimFiyat = Convert.ToDecimal(row.Cells[3].Value),
                            ToplamTutar = Convert.ToDecimal(row.Cells[4].Value)
                        };

                        _yapilanIslemBLL.YapilanIslemEkle(yapilanIslem);
                    }
                }

                MessageBox.Show("Kayıt başarıyla yapıldı!", "Başarılı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaburcu_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mevcutSevkID == 0)
                {
                    MessageBox.Show("Önce kayıt yapmalısınız!", "Uyarı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TimeSpan taburcuSaati = DateTime.Now.TimeOfDay;
                if (_sevkBLL.SevkTaburcuEt(_mevcutSevkID, taburcuSaati))
                {
                    MessageBox.Show("Hasta taburcu edildi!", "Başarılı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Taburcu işlemi sırasında hata: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormTemizle();
        }

        private void FormTemizle()
        {
            txtDosyaNo.Clear();
            HastaBilgileriniTemizle();
            cmbPoliklinik.SelectedIndex = -1;
            dtpSevkTarihi.Value = DateTime.Now;
            txtSiraNo.Clear();
            dgvYapilanIslemler.Rows.Clear();
            txtToplamTutar.Clear();
            txtAciklama.Clear();
            txtDoktorKodu.Clear();
            cmbIslem.SelectedIndex = -1;
            numMiktar.Value = 1;
            _seciliHasta = null;
            _mevcutSevkID = 0;
        }

        private void HastaBilgileriniTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTC.Clear();
            txtDogumYeri.Clear();
            dtpDogumTarihi.Value = DateTime.Now;
            txtMedeniHal.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
        }

        private void dgvYapilanIslemler_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (MessageBox.Show("Bu satırı silmek istediğinize emin misiniz?", "Onay", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void dgvYapilanIslemler_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            ToplamTutariHesapla();
        }
    }
}
