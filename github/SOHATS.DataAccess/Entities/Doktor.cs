namespace SOHATS.DataAccess.Entities
{
    public class Doktor
    {
        public int DoktorID { get; set; }
        public string DoktorKodu { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public int PoliklinikID { get; set; }
        public string? PoliklinikAdi { get; set; }
        public bool Aktif { get; set; }
    }
}
