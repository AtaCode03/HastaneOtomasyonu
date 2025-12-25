using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class KullaniciBLL
    {
        private readonly KullaniciDAL _kullaniciDAL;

        public KullaniciBLL()
        {
            _kullaniciDAL = new KullaniciDAL();
        }

        public Kullanici? KullaniciGiris(string kullaniciKodu, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciKodu) || string.IsNullOrWhiteSpace(sifre))
            {
                return null;
            }

            return _kullaniciDAL.KullaniciGiris(kullaniciKodu, sifre);
        }

        public System.Data.DataTable TumKullanicilariGetir()
        {
            return _kullaniciDAL.TumKullanicilariGetir();
        }

        public bool KullaniciEkle(Kullanici kullanici)
        {
            if (string.IsNullOrWhiteSpace(kullanici.KullaniciKodu) || 
                string.IsNullOrWhiteSpace(kullanici.Sifre) ||
                string.IsNullOrWhiteSpace(kullanici.Ad) ||
                string.IsNullOrWhiteSpace(kullanici.Soyad))
            {
                throw new Exception("Kullanıcı bilgileri eksik!");
            }

            if (kullanici.Yetki != "Admin" && kullanici.Yetki != "Personel")
            {
                throw new Exception("Yetki bilgisi geçersiz!");
            }

            return _kullaniciDAL.KullaniciEkle(kullanici);
        }

        public bool KullaniciGuncelle(Kullanici kullanici)
        {
            if (kullanici.KullaniciID <= 0)
            {
                throw new Exception("Geçersiz kullanıcı ID!");
            }

            return _kullaniciDAL.KullaniciGuncelle(kullanici);
        }

        public bool KullaniciSil(int kullaniciID)
        {
            if (kullaniciID <= 0)
            {
                throw new Exception("Geçersiz kullanıcı ID!");
            }

            return _kullaniciDAL.KullaniciSil(kullaniciID);
        }
    }
}
