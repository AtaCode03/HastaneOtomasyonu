using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class IslemBLL
    {
        private readonly IslemDAL _islemDAL;

        public IslemBLL()
        {
            _islemDAL = new IslemDAL();
        }

        public System.Data.DataTable AktifIslemleriGetir()
        {
            return _islemDAL.AktifIslemleriGetir();
        }

        public System.Data.DataTable TumIslemleriGetir()
        {
            return _islemDAL.TumIslemleriGetir();
        }

        public Islem? IslemGetir(int islemID)
        {
            return _islemDAL.IslemGetir(islemID);
        }

        public bool IslemEkle(Islem islem)
        {
            if (string.IsNullOrWhiteSpace(islem.IslemAdi))
            {
                throw new Exception("İşlem adı boş olamaz!");
            }

            if (islem.BirimFiyat < 0)
            {
                throw new Exception("Birim fiyat negatif olamaz!");
            }

            return _islemDAL.IslemEkle(islem);
        }

        public bool IslemGuncelle(Islem islem)
        {
            if (islem.IslemID <= 0)
            {
                throw new Exception("Geçersiz işlem ID!");
            }

            return _islemDAL.IslemGuncelle(islem);
        }

        public bool IslemSil(int islemID)
        {
            if (islemID <= 0)
            {
                throw new Exception("Geçersiz işlem ID!");
            }

            return _islemDAL.IslemSil(islemID);
        }
    }
}
