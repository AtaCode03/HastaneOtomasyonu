using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class DoktorDAL
    {
        public DataTable TumDoktorlariGetir()
        {
            string query = @"
                SELECT d.DoktorID, d.DoktorKodu, d.Ad, d.Soyad, d.PoliklinikID, 
                       p.PoliklinikAdi, d.Aktif
                FROM Doktorlar d
                INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
                ORDER BY d.Ad, d.Soyad";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public DataTable PoliklinigeGoreDoktorlariGetir(int poliklinikID)
        {
            string query = @"
                SELECT d.DoktorID, d.DoktorKodu, d.Ad, d.Soyad, d.PoliklinikID, 
                       p.PoliklinikAdi, d.Aktif
                FROM Doktorlar d
                INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
                WHERE d.PoliklinikID = @PoliklinikID AND d.Aktif = 1
                ORDER BY d.Ad, d.Soyad";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PoliklinikID", poliklinikID)
            };

            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public Doktor? DoktorGetir(int doktorID)
        {
            string query = @"
                SELECT d.DoktorID, d.DoktorKodu, d.Ad, d.Soyad, d.PoliklinikID, 
                       p.PoliklinikAdi, d.Aktif
                FROM Doktorlar d
                INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
                WHERE d.DoktorID = @DoktorID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoktorID", doktorID)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Doktor
                {
                    DoktorID = Convert.ToInt32(row["DoktorID"]),
                    DoktorKodu = row["DoktorKodu"].ToString() ?? string.Empty,
                    Ad = row["Ad"].ToString() ?? string.Empty,
                    Soyad = row["Soyad"].ToString() ?? string.Empty,
                    PoliklinikID = Convert.ToInt32(row["PoliklinikID"]),
                    PoliklinikAdi = row["PoliklinikAdi"].ToString(),
                    Aktif = Convert.ToBoolean(row["Aktif"])
                };
            }

            return null;
        }

        public Doktor? DoktorGetirKodIle(string doktorKodu)
        {
            string query = @"
                SELECT d.DoktorID, d.DoktorKodu, d.Ad, d.Soyad, d.PoliklinikID, 
                       p.PoliklinikAdi, d.Aktif
                FROM Doktorlar d
                INNER JOIN Poliklinikler p ON d.PoliklinikID = p.PoliklinikID
                WHERE d.DoktorKodu = @DoktorKodu";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoktorKodu", doktorKodu)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Doktor
                {
                    DoktorID = Convert.ToInt32(row["DoktorID"]),
                    DoktorKodu = row["DoktorKodu"].ToString() ?? string.Empty,
                    Ad = row["Ad"].ToString() ?? string.Empty,
                    Soyad = row["Soyad"].ToString() ?? string.Empty,
                    PoliklinikID = Convert.ToInt32(row["PoliklinikID"]),
                    PoliklinikAdi = row["PoliklinikAdi"].ToString(),
                    Aktif = Convert.ToBoolean(row["Aktif"])
                };
            }

            return null;
        }

        public bool DoktorEkle(Doktor doktor)
        {
            string query = @"
                INSERT INTO Doktorlar (DoktorKodu, Ad, Soyad, PoliklinikID)
                VALUES (@DoktorKodu, @Ad, @Soyad, @PoliklinikID)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoktorKodu", doktor.DoktorKodu),
                new SqlParameter("@Ad", doktor.Ad),
                new SqlParameter("@Soyad", doktor.Soyad),
                new SqlParameter("@PoliklinikID", doktor.PoliklinikID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool DoktorGuncelle(Doktor doktor)
        {
            string query = @"
                UPDATE Doktorlar
                SET DoktorKodu = @DoktorKodu, Ad = @Ad, Soyad = @Soyad, 
                    PoliklinikID = @PoliklinikID, Aktif = @Aktif
                WHERE DoktorID = @DoktorID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoktorID", doktor.DoktorID),
                new SqlParameter("@DoktorKodu", doktor.DoktorKodu),
                new SqlParameter("@Ad", doktor.Ad),
                new SqlParameter("@Soyad", doktor.Soyad),
                new SqlParameter("@PoliklinikID", doktor.PoliklinikID),
                new SqlParameter("@Aktif", doktor.Aktif)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool DoktorSil(int doktorID)
        {
            string query = "DELETE FROM Doktorlar WHERE DoktorID = @DoktorID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DoktorID", doktorID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
