using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class PoliklinikDAL
    {
        public DataTable AktifPoliklinikleriGetir()
        {
            string query = @"
                SELECT PoliklinikID, PoliklinikAdi, Durum, Aciklama
                FROM Poliklinikler
                WHERE Durum = 'Geçerli'
                ORDER BY PoliklinikAdi";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public DataTable TumPoliklinikleriGetir()
        {
            string query = @"
                SELECT PoliklinikID, PoliklinikAdi, Durum, Aciklama
                FROM Poliklinikler
                ORDER BY PoliklinikAdi";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public Poliklinik? PoliklinikGetir(int poliklinikID)
        {
            string query = @"
                SELECT PoliklinikID, PoliklinikAdi, Durum, Aciklama, OlusturmaTarihi
                FROM Poliklinikler
                WHERE PoliklinikID = @PoliklinikID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PoliklinikID", poliklinikID)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Poliklinik
                {
                    PoliklinikID = Convert.ToInt32(row["PoliklinikID"]),
                    PoliklinikAdi = row["PoliklinikAdi"].ToString() ?? string.Empty,
                    Durum = row["Durum"].ToString() ?? string.Empty,
                    Aciklama = row["Aciklama"] != DBNull.Value ? row["Aciklama"].ToString() : null,
                    OlusturmaTarihi = row["OlusturmaTarihi"] != DBNull.Value ? Convert.ToDateTime(row["OlusturmaTarihi"]) : null
                };
            }

            return null;
        }

        public bool PoliklinikEkle(Poliklinik poliklinik)
        {
            string query = @"
                INSERT INTO Poliklinikler (PoliklinikAdi, Durum, Aciklama)
                VALUES (@PoliklinikAdi, @Durum, @Aciklama)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PoliklinikAdi", poliklinik.PoliklinikAdi),
                new SqlParameter("@Durum", poliklinik.Durum),
                new SqlParameter("@Aciklama", (object?)poliklinik.Aciklama ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool PoliklinikGuncelle(Poliklinik poliklinik)
        {
            string query = @"
                UPDATE Poliklinikler
                SET PoliklinikAdi = @PoliklinikAdi, Durum = @Durum, Aciklama = @Aciklama
                WHERE PoliklinikID = @PoliklinikID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PoliklinikID", poliklinik.PoliklinikID),
                new SqlParameter("@PoliklinikAdi", poliklinik.PoliklinikAdi),
                new SqlParameter("@Durum", poliklinik.Durum),
                new SqlParameter("@Aciklama", (object?)poliklinik.Aciklama ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool PoliklinikSil(int poliklinikID)
        {
            string query = "DELETE FROM Poliklinikler WHERE PoliklinikID = @PoliklinikID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PoliklinikID", poliklinikID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
