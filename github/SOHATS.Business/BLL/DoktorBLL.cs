using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class DoktorBLL
    {
        private readonly DoktorDAL _doktorDAL;

        public DoktorBLL()
        {
            _doktorDAL = new DoktorDAL();
        }

        public System.Data.DataTable TumDoktorlariGetir()
        {
            return _doktorDAL.TumDoktorlariGetir();
        }

        public System.Data.DataTable PoliklinigeGoreDoktorlariGetir(int poliklinikID)
        {
            return _doktorDAL.PoliklinigeGoreDoktorlariGetir(poliklinikID);
        }

        public Doktor? DoktorGetir(int doktorID)
        {
            return _doktorDAL.DoktorGetir(doktorID);
        }

        public Doktor? DoktorGetirKodIle(string doktorKodu)
        {
            return _doktorDAL.DoktorGetirKodIle(doktorKodu);
        }

        public bool DoktorEkle(Doktor doktor)
        {
            if (string.IsNullOrWhiteSpace(doktor.DoktorKodu) ||
                string.IsNullOrWhiteSpace(doktor.Ad) ||
                string.IsNullOrWhiteSpace(doktor.Soyad))
            {
                throw new Exception("Doktor bilgileri eksik!");
            }

            if (doktor.PoliklinikID <= 0)
            {
                throw new Exception("Geçersiz poliklinik ID!");
            }

            return _doktorDAL.DoktorEkle(doktor);
        }

        public bool DoktorGuncelle(Doktor doktor)
        {
            if (doktor.DoktorID <= 0)
            {
                throw new Exception("Geçersiz doktor ID!");
            }

            return _doktorDAL.DoktorGuncelle(doktor);
        }

        public bool DoktorSil(int doktorID)
        {
            if (doktorID <= 0)
            {
                throw new Exception("Geçersiz doktor ID!");
            }

            return _doktorDAL.DoktorSil(doktorID);
        }
    }
}
