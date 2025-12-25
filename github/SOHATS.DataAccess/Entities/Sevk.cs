namespace SOHATS.DataAccess.Entities
{
    public class Sevk
    {
        public int SevkID { get; set; }
        public string DosyaNo { get; set; } = string.Empty;
        public DateTime SevkTarihi { get; set; }
        public int PoliklinikID { get; set; }
        public string? PoliklinikAdi { get; set; }
        public TimeSpan? Saat { get; set; }
        public int SiraNo { get; set; }
        public bool TaburcuDurumu { get; set; }
        public TimeSpan? TaburcuSaati { get; set; }
        public string? Aciklama { get; set; }
        public DateTime? OlusturmaTarihi { get; set; }
    }
}
