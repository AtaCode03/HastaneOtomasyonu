using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class PoliklinikBLL
    {
        private readonly PoliklinikDAL _poliklinikDAL;

        public PoliklinikBLL()
        {
            _poliklinikDAL = new PoliklinikDAL();
        }

        public System.Data.DataTable AktifPoliklinikleriGetir()
        {
            return _poliklinikDAL.AktifPoliklinikleriGetir();
        }

        public System.Data.DataTable TumPoliklinikleriGetir()
        {
            return _poliklinikDAL.TumPoliklinikleriGetir();
        }

        public Poliklinik? PoliklinikGetir(int poliklinikID)
        {
            return _poliklinikDAL.PoliklinikGetir(poliklinikID);
        }

        public bool PoliklinikEkle(Poliklinik poliklinik)
        {
            if (string.IsNullOrWhiteSpace(poliklinik.PoliklinikAdi))
            {
                throw new Exception("Poliklinik adı boş olamaz!");
            }

            if (poliklinik.Durum != "Geçerli" && poliklinik.Durum != "Geçersiz")
            {
                throw new Exception("Durum bilgisi geçersiz!");
            }

            return _poliklinikDAL.PoliklinikEkle(poliklinik);
        }

        public bool PoliklinikGuncelle(Poliklinik poliklinik)
        {
            if (poliklinik.PoliklinikID <= 0)
            {
                throw new Exception("Geçersiz poliklinik ID!");
            }

            return _poliklinikDAL.PoliklinikGuncelle(poliklinik);
        }

        public bool PoliklinikSil(int poliklinikID)
        {
            if (poliklinikID <= 0)
            {
                throw new Exception("Geçersiz poliklinik ID!");
            }

            return _poliklinikDAL.PoliklinikSil(poliklinikID);
        }
    }
}
