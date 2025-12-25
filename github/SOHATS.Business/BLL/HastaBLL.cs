using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class HastaBLL
    {
        private readonly HastaDAL _hastaDAL;

        public HastaBLL()
        {
            _hastaDAL = new HastaDAL();
        }

        public Hasta? HastaGetirDosyaNoIle(string dosyaNo)
        {
            if (string.IsNullOrWhiteSpace(dosyaNo))
            {
                return null;
            }

            return _hastaDAL.HastaGetirDosyaNoIle(dosyaNo);
        }

        public System.Data.DataTable HastaAra(string ad, string soyad)
        {
            return _hastaDAL.HastaAra(ad, soyad);
        }

        public bool HastaEkle(Hasta hasta)
        {
            if (string.IsNullOrWhiteSpace(hasta.DosyaNo) ||
                string.IsNullOrWhiteSpace(hasta.Ad) ||
                string.IsNullOrWhiteSpace(hasta.Soyad))
            {
                throw new Exception("Hasta bilgileri eksik! (Dosya No, Ad ve Soyad zorunludur)");
            }

            return _hastaDAL.HastaEkle(hasta);
        }

        public bool HastaGuncelle(Hasta hasta)
        {
            if (string.IsNullOrWhiteSpace(hasta.DosyaNo))
            {
                throw new Exception("Dosya No boş olamaz!");
            }

            return _hastaDAL.HastaGuncelle(hasta);
        }
    }
}
