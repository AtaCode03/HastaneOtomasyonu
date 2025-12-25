namespace SOHATS.DataAccess.Entities
{
    public class Hasta
    {
        public int HastaID { get; set; }
        public string DosyaNo { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? TC { get; set; }
        public string? DogumYeri { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string? MedeniHal { get; set; }
        public string? Adres { get; set; }
        public string? Telefon { get; set; }
        public string? Eposta { get; set; }
        public DateTime? OlusturmaTarihi { get; set; }
        public DateTime? GuncellemeTarihi { get; set; }
    }
}
