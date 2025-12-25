namespace SOHATS.DataAccess.Entities
{
    public class Poliklinik
    {
        public int PoliklinikID { get; set; }
        public string PoliklinikAdi { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public DateTime? OlusturmaTarihi { get; set; }
    }
}
