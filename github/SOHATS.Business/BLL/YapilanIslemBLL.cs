using SOHATS.DataAccess.DAL;
using SOHATS.DataAccess.Entities;

namespace SOHATS.Business.BLL
{
    public class YapilanIslemBLL
    {
        private readonly YapilanIslemDAL _yapilanIslemDAL;

        public YapilanIslemBLL()
        {
            _yapilanIslemDAL = new YapilanIslemDAL();
        }

        public bool YapilanIslemEkle(YapilanIslem yapilanIslem)
        {
            if (yapilanIslem.SevkID <= 0)
            {
                throw new Exception("Geçersiz sevk ID!");
            }

            if (yapilanIslem.IslemID <= 0)
            {
                throw new Exception("Geçersiz işlem ID!");
            }

            if (yapilanIslem.Miktar <= 0)
            {
                throw new Exception("Miktar sıfırdan büyük olmalıdır!");
            }

            yapilanIslem.ToplamTutar = yapilanIslem.Miktar * yapilanIslem.BirimFiyat;

            return _yapilanIslemDAL.YapilanIslemEkle(yapilanIslem);
        }

        public bool YapilanIslemleriSil(int sevkID)
        {
            if (sevkID <= 0)
            {
                throw new Exception("Geçersiz sevk ID!");
            }

            return _yapilanIslemDAL.YapilanIslemleriSil(sevkID);
        }

        public System.Data.DataTable YapilanIslemleriGetir(int sevkID)
        {
            return _yapilanIslemDAL.YapilanIslemleriGetir(sevkID);
        }

        public List<YapilanIslem> YapilanIslemListesiGetir(int sevkID)
        {
            return _yapilanIslemDAL.YapilanIslemListesiGetir(sevkID);
        }
    }
}
