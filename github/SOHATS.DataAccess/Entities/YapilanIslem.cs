namespace SOHATS.DataAccess.Entities
{
    public class YapilanIslem
    {
        public int YapilanIslemID { get; set; }
        public int SevkID { get; set; }
        public int IslemID { get; set; }
        public string? IslemAdi { get; set; }
        public string? DoktorKodu { get; set; }
        public int Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamTutar { get; set; }
        public string? Aciklama { get; set; }
    }
}
