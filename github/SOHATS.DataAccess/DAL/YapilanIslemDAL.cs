using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;
using System.Collections.Generic;

namespace SOHATS.DataAccess.DAL
{
    public class YapilanIslemDAL
    {
        public bool YapilanIslemEkle(YapilanIslem yapilanIslem)
        {
            string query = @"
                INSERT INTO YapilanIslemler (SevkID, IslemID, DoktorKodu, Miktar, BirimFiyat, ToplamTutar, Aciklama)
                VALUES (@SevkID, @IslemID, @DoktorKodu, @Miktar, @BirimFiyat, @ToplamTutar, @Aciklama)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkID", yapilanIslem.SevkID),
                new SqlParameter("@IslemID", yapilanIslem.IslemID),
                new SqlParameter("@DoktorKodu", (object?)yapilanIslem.DoktorKodu ?? DBNull.Value),
                new SqlParameter("@Miktar", yapilanIslem.Miktar),
                new SqlParameter("@BirimFiyat", yapilanIslem.BirimFiyat),
                new SqlParameter("@ToplamTutar", yapilanIslem.ToplamTutar),
                new SqlParameter("@Aciklama", (object?)yapilanIslem.Aciklama ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool YapilanIslemleriSil(int sevkID)
        {
            string query = "DELETE FROM YapilanIslemler WHERE SevkID = @SevkID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkID", sevkID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public DataTable YapilanIslemleriGetir(int sevkID)
        {
            string query = @"
                SELECT yi.YapilanIslemID, yi.SevkID, yi.IslemID, i.IslemAdi, 
                       yi.DoktorKodu, yi.Miktar, yi.BirimFiyat, yi.ToplamTutar, yi.Aciklama
                FROM YapilanIslemler yi
                INNER JOIN Islemler i ON yi.IslemID = i.IslemID
                WHERE yi.SevkID = @SevkID
                ORDER BY yi.YapilanIslemID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkID", sevkID)
            };

            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public List<YapilanIslem> YapilanIslemListesiGetir(int sevkID)
        {
            List<YapilanIslem> liste = new List<YapilanIslem>();
            DataTable dataTable = YapilanIslemleriGetir(sevkID);

            foreach (DataRow row in dataTable.Rows)
            {
                liste.Add(new YapilanIslem
                {
                    YapilanIslemID = Convert.ToInt32(row["YapilanIslemID"]),
                    SevkID = Convert.ToInt32(row["SevkID"]),
                    IslemID = Convert.ToInt32(row["IslemID"]),
                    IslemAdi = row["IslemAdi"].ToString() ?? string.Empty,
                    DoktorKodu = row["DoktorKodu"] != DBNull.Value ? row["DoktorKodu"].ToString() : null,
                    Miktar = Convert.ToInt32(row["Miktar"]),
                    BirimFiyat = Convert.ToDecimal(row["BirimFiyat"]),
                    ToplamTutar = Convert.ToDecimal(row["ToplamTutar"]),
                    Aciklama = row["Aciklama"] != DBNull.Value ? row["Aciklama"].ToString() : null
                });
            }

            return liste;
        }
    }
}
