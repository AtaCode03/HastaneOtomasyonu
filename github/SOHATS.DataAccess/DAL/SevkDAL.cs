using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class SevkDAL
    {
        public int SiraNoOlustur(string dosyaNo, DateTime sevkTarihi, int poliklinikID)
        {
            string query = @"
                SELECT ISNULL(MAX(SiraNo), 0) + 1
                FROM Sevkler
                WHERE SevkTarihi = @SevkTarihi AND PoliklinikID = @PoliklinikID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkTarihi", sevkTarihi.Date),
                new SqlParameter("@PoliklinikID", poliklinikID)
            };

            object result = DatabaseConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public int SevkEkle(Sevk sevk)
        {
            string query = @"
                INSERT INTO Sevkler (DosyaNo, SevkTarihi, PoliklinikID, Saat, SiraNo, Aciklama)
                VALUES (@DosyaNo, @SevkTarihi, @PoliklinikID, @Saat, @SiraNo, @Aciklama);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DosyaNo", sevk.DosyaNo),
                new SqlParameter("@SevkTarihi", sevk.SevkTarihi.Date),
                new SqlParameter("@PoliklinikID", sevk.PoliklinikID),
                new SqlParameter("@Saat", (object?)sevk.Saat ?? DBNull.Value),
                new SqlParameter("@SiraNo", sevk.SiraNo),
                new SqlParameter("@Aciklama", (object?)sevk.Aciklama ?? DBNull.Value)
            };

            object result = DatabaseConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result);
        }

        public bool SevkTaburcuEt(int sevkID, TimeSpan taburcuSaati)
        {
            string query = @"
                UPDATE Sevkler
                SET TaburcuDurumu = 1, TaburcuSaati = @TaburcuSaati
                WHERE SevkID = @SevkID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkID", sevkID),
                new SqlParameter("@TaburcuSaati", taburcuSaati)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public DataTable SevkRaporuGetir(DateTime baslangicTarihi, DateTime bitisTarihi, int taburcuFiltresi)
        {

            string whereClause = "WHERE s.SevkTarihi BETWEEN @BaslangicTarihi AND @BitisTarihi";
            
            if (taburcuFiltresi == 1)
                whereClause += " AND s.TaburcuDurumu = 1";
            else if (taburcuFiltresi == 2)
                whereClause += " AND s.TaburcuDurumu = 0";

            string query = $@"
                SELECT s.SevkID, h.DosyaNo, h.Ad, h.Soyad, s.SevkTarihi, 
                       p.PoliklinikAdi, s.SiraNo, s.Saat, s.TaburcuDurumu, s.TaburcuSaati
                FROM Sevkler s
                INNER JOIN Hastalar h ON s.DosyaNo = h.DosyaNo
                INNER JOIN Poliklinikler p ON s.PoliklinikID = p.PoliklinikID
                {whereClause}
                ORDER BY s.SevkTarihi DESC, s.SiraNo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@BaslangicTarihi", baslangicTarihi.Date),
                new SqlParameter("@BitisTarihi", bitisTarihi.Date.AddDays(1).AddSeconds(-1))
            };

            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public Sevk? SevkGetir(int sevkID)
        {
            string query = @"
                SELECT s.SevkID, s.DosyaNo, s.SevkTarihi, s.PoliklinikID, p.PoliklinikAdi,
                       s.Saat, s.SiraNo, s.TaburcuDurumu, s.TaburcuSaati, s.Aciklama, s.OlusturmaTarihi
                FROM Sevkler s
                INNER JOIN Poliklinikler p ON s.PoliklinikID = p.PoliklinikID
                WHERE s.SevkID = @SevkID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SevkID", sevkID)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Sevk
                {
                    SevkID = Convert.ToInt32(row["SevkID"]),
                    DosyaNo = row["DosyaNo"].ToString() ?? string.Empty,
                    SevkTarihi = Convert.ToDateTime(row["SevkTarihi"]),
                    PoliklinikID = Convert.ToInt32(row["PoliklinikID"]),
                    PoliklinikAdi = row["PoliklinikAdi"].ToString(),
                    Saat = row["Saat"] != DBNull.Value ? ((TimeSpan)row["Saat"]) : null,
                    SiraNo = Convert.ToInt32(row["SiraNo"]),
                    TaburcuDurumu = Convert.ToBoolean(row["TaburcuDurumu"]),
                    TaburcuSaati = row["TaburcuSaati"] != DBNull.Value ? ((TimeSpan)row["TaburcuSaati"]) : null,
                    Aciklama = row["Aciklama"] != DBNull.Value ? row["Aciklama"].ToString() : null,
                    OlusturmaTarihi = row["OlusturmaTarihi"] != DBNull.Value ? Convert.ToDateTime(row["OlusturmaTarihi"]) : null
                };
            }

            return null;
        }
    }
}
