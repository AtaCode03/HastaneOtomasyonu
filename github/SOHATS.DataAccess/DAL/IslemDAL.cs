using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class IslemDAL
    {
        public DataTable AktifIslemleriGetir()
        {
            string query = @"
                SELECT IslemID, IslemAdi, BirimFiyat, Aciklama
                FROM Islemler
                WHERE Aktif = 1
                ORDER BY IslemAdi";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public DataTable TumIslemleriGetir()
        {
            string query = @"
                SELECT IslemID, IslemAdi, BirimFiyat, Aktif, Aciklama
                FROM Islemler
                ORDER BY IslemAdi";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public Islem? IslemGetir(int islemID)
        {
            string query = @"
                SELECT IslemID, IslemAdi, BirimFiyat, Aktif, Aciklama
                FROM Islemler
                WHERE IslemID = @IslemID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IslemID", islemID)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Islem
                {
                    IslemID = Convert.ToInt32(row["IslemID"]),
                    IslemAdi = row["IslemAdi"].ToString() ?? string.Empty,
                    BirimFiyat = Convert.ToDecimal(row["BirimFiyat"]),
                    Aktif = Convert.ToBoolean(row["Aktif"]),
                    Aciklama = row["Aciklama"] != DBNull.Value ? row["Aciklama"].ToString() : null
                };
            }

            return null;
        }

        public bool IslemEkle(Islem islem)
        {
            string query = @"
                INSERT INTO Islemler (IslemAdi, BirimFiyat, Aciklama)
                VALUES (@IslemAdi, @BirimFiyat, @Aciklama)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IslemAdi", islem.IslemAdi),
                new SqlParameter("@BirimFiyat", islem.BirimFiyat),
                new SqlParameter("@Aciklama", (object?)islem.Aciklama ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool IslemGuncelle(Islem islem)
        {
            string query = @"
                UPDATE Islemler
                SET IslemAdi = @IslemAdi, BirimFiyat = @BirimFiyat, 
                    Aktif = @Aktif, Aciklama = @Aciklama
                WHERE IslemID = @IslemID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IslemID", islem.IslemID),
                new SqlParameter("@IslemAdi", islem.IslemAdi),
                new SqlParameter("@BirimFiyat", islem.BirimFiyat),
                new SqlParameter("@Aktif", islem.Aktif),
                new SqlParameter("@Aciklama", (object?)islem.Aciklama ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool IslemSil(int islemID)
        {
            string query = "DELETE FROM Islemler WHERE IslemID = @IslemID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IslemID", islemID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
