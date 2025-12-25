namespace SOHATS.DataAccess.Entities
{
    public class Islem
    {
        public int IslemID { get; set; }
        public string IslemAdi { get; set; } = string.Empty;
        public decimal BirimFiyat { get; set; }
        public bool Aktif { get; set; }
        public string? Aciklama { get; set; }
    }
}
