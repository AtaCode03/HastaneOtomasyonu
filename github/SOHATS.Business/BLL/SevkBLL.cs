using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class SevkBLL
    {
        private readonly SevkDAL _sevkDAL;

        public SevkBLL()
        {
            _sevkDAL = new SevkDAL();
        }

        public int SiraNoOlustur(string dosyaNo, DateTime sevkTarihi, int poliklinikID)
        {
            return _sevkDAL.SiraNoOlustur(dosyaNo, sevkTarihi, poliklinikID);
        }

        public int SevkEkle(Sevk sevk)
        {
            if (string.IsNullOrWhiteSpace(sevk.DosyaNo))
            {
                throw new Exception("Dosya No boş olamaz!");
            }

            if (sevk.PoliklinikID <= 0)
            {
                throw new Exception("Geçersiz poliklinik ID!");
            }

            return _sevkDAL.SevkEkle(sevk);
        }

        public bool SevkTaburcuEt(int sevkID, TimeSpan taburcuSaati)
        {
            if (sevkID <= 0)
            {
                throw new Exception("Geçersiz sevk ID!");
            }

            return _sevkDAL.SevkTaburcuEt(sevkID, taburcuSaati);
        }

        public System.Data.DataTable SevkRaporuGetir(DateTime baslangicTarihi, DateTime bitisTarihi, int taburcuFiltresi)
        {
            return _sevkDAL.SevkRaporuGetir(baslangicTarihi, bitisTarihi, taburcuFiltresi);
        }

        public Sevk? SevkGetir(int sevkID)
        {
            return _sevkDAL.SevkGetir(sevkID);
        }
    }
}
