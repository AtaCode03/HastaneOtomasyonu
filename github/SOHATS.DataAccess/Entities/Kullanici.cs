namespace SOHATS.DataAccess.Entities
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string KullaniciKodu { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string Yetki { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public DateTime? OlusturmaTarihi { get; set; }
        public bool Aktif { get; set; }
    }
}
