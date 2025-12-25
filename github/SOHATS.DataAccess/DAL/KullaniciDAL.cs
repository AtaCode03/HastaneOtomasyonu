using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class KullaniciDAL
    {
        public Kullanici? KullaniciGiris(string kullaniciKodu, string sifre)
        {
            string query = @"
                SELECT KullaniciID, KullaniciKodu, Sifre, Yetki, Ad, Soyad, OlusturmaTarihi, Aktif
                FROM Kullanicilar
                WHERE KullaniciKodu = @KullaniciKodu AND Sifre = @Sifre AND Aktif = 1";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@KullaniciKodu", kullaniciKodu),
                new SqlParameter("@Sifre", sifre)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Kullanici
                {
                    KullaniciID = Convert.ToInt32(row["KullaniciID"]),
                    KullaniciKodu = row["KullaniciKodu"].ToString() ?? string.Empty,
                    Sifre = row["Sifre"].ToString() ?? string.Empty,
                    Yetki = row["Yetki"].ToString() ?? string.Empty,
                    Ad = row["Ad"].ToString() ?? string.Empty,
                    Soyad = row["Soyad"].ToString() ?? string.Empty,
                    OlusturmaTarihi = row["OlusturmaTarihi"] != DBNull.Value ? Convert.ToDateTime(row["OlusturmaTarihi"]) : null,
                    Aktif = Convert.ToBoolean(row["Aktif"])
                };
            }

            return null;
        }

        public DataTable TumKullanicilariGetir()
        {
            string query = @"
                SELECT KullaniciID, KullaniciKodu, Yetki, Ad, Soyad, OlusturmaTarihi, Aktif
                FROM Kullanicilar
                ORDER BY KullaniciKodu";

            return DatabaseConnection.ExecuteQuery(query);
        }

        public bool KullaniciEkle(Kullanici kullanici)
        {
            string query = @"
                INSERT INTO Kullanicilar (KullaniciKodu, Sifre, Yetki, Ad, Soyad)
                VALUES (@KullaniciKodu, @Sifre, @Yetki, @Ad, @Soyad)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@KullaniciKodu", kullanici.KullaniciKodu),
                new SqlParameter("@Sifre", kullanici.Sifre),
                new SqlParameter("@Yetki", kullanici.Yetki),
                new SqlParameter("@Ad", kullanici.Ad),
                new SqlParameter("@Soyad", kullanici.Soyad)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool KullaniciGuncelle(Kullanici kullanici)
        {
            string query = @"
                UPDATE Kullanicilar
                SET Sifre = @Sifre, Yetki = @Yetki, Ad = @Ad, Soyad = @Soyad, Aktif = @Aktif
                WHERE KullaniciID = @KullaniciID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@KullaniciID", kullanici.KullaniciID),
                new SqlParameter("@Sifre", kullanici.Sifre),
                new SqlParameter("@Yetki", kullanici.Yetki),
                new SqlParameter("@Ad", kullanici.Ad),
                new SqlParameter("@Soyad", kullanici.Soyad),
                new SqlParameter("@Aktif", kullanici.Aktif)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool KullaniciSil(int kullaniciID)
        {
            string query = "DELETE FROM Kullanicilar WHERE KullaniciID = @KullaniciID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@KullaniciID", kullaniciID)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
