using System;
using System.Data;
using System.Data.SqlClient;
using SOHATS.DataAccess.Entities;

namespace SOHATS.DataAccess.DAL
{
    public class HastaDAL
    {
        public Hasta? HastaGetirDosyaNoIle(string dosyaNo)
        {
            string query = @"
                SELECT HastaID, DosyaNo, Ad, Soyad, TC, DogumYeri, DogumTarihi, 
                       MedeniHal, Adres, Telefon, Eposta, OlusturmaTarihi, GuncellemeTarihi
                FROM Hastalar
                WHERE DosyaNo = @DosyaNo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DosyaNo", dosyaNo)
            };

            DataTable dataTable = DatabaseConnection.ExecuteQuery(query, parameters);

            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                return new Hasta
                {
                    HastaID = Convert.ToInt32(row["HastaID"]),
                    DosyaNo = row["DosyaNo"].ToString() ?? string.Empty,
                    Ad = row["Ad"].ToString() ?? string.Empty,
                    Soyad = row["Soyad"].ToString() ?? string.Empty,
                    TC = row["TC"] != DBNull.Value ? row["TC"].ToString() : null,
                    DogumYeri = row["DogumYeri"] != DBNull.Value ? row["DogumYeri"].ToString() : null,
                    DogumTarihi = row["DogumTarihi"] != DBNull.Value ? Convert.ToDateTime(row["DogumTarihi"]) : null,
                    MedeniHal = row["MedeniHal"] != DBNull.Value ? row["MedeniHal"].ToString() : null,
                    Adres = row["Adres"] != DBNull.Value ? row["Adres"].ToString() : null,
                    Telefon = row["Telefon"] != DBNull.Value ? row["Telefon"].ToString() : null,
                    Eposta = row["Eposta"] != DBNull.Value ? row["Eposta"].ToString() : null,
                    OlusturmaTarihi = row["OlusturmaTarihi"] != DBNull.Value ? Convert.ToDateTime(row["OlusturmaTarihi"]) : null,
                    GuncellemeTarihi = row["GuncellemeTarihi"] != DBNull.Value ? Convert.ToDateTime(row["GuncellemeTarihi"]) : null
                };
            }

            return null;
        }

        public DataTable HastaAra(string ad, string soyad)
        {
            string query = @"
                SELECT DosyaNo, Ad, Soyad, TC, DogumYeri, DogumTarihi, Telefon
                FROM Hastalar
                WHERE (@Ad IS NULL OR Ad LIKE '%' + @Ad + '%')
                  AND (@Soyad IS NULL OR Soyad LIKE '%' + @Soyad + '%')
                ORDER BY Ad, Soyad";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Ad", string.IsNullOrWhiteSpace(ad) ? DBNull.Value : ad),
                new SqlParameter("@Soyad", string.IsNullOrWhiteSpace(soyad) ? DBNull.Value : soyad)
            };

            return DatabaseConnection.ExecuteQuery(query, parameters);
        }

        public bool HastaEkle(Hasta hasta)
        {
            string query = @"
                INSERT INTO Hastalar (DosyaNo, Ad, Soyad, TC, DogumYeri, DogumTarihi, 
                                     MedeniHal, Adres, Telefon, Eposta)
                VALUES (@DosyaNo, @Ad, @Soyad, @TC, @DogumYeri, @DogumTarihi, 
                        @MedeniHal, @Adres, @Telefon, @Eposta)";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DosyaNo", hasta.DosyaNo),
                new SqlParameter("@Ad", hasta.Ad),
                new SqlParameter("@Soyad", hasta.Soyad),
                new SqlParameter("@TC", (object?)hasta.TC ?? DBNull.Value),
                new SqlParameter("@DogumYeri", (object?)hasta.DogumYeri ?? DBNull.Value),
                new SqlParameter("@DogumTarihi", (object?)hasta.DogumTarihi ?? DBNull.Value),
                new SqlParameter("@MedeniHal", (object?)hasta.MedeniHal ?? DBNull.Value),
                new SqlParameter("@Adres", (object?)hasta.Adres ?? DBNull.Value),
                new SqlParameter("@Telefon", (object?)hasta.Telefon ?? DBNull.Value),
                new SqlParameter("@Eposta", (object?)hasta.Eposta ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }

        public bool HastaGuncelle(Hasta hasta)
        {
            string query = @"
                UPDATE Hastalar
                SET Ad = @Ad, Soyad = @Soyad, TC = @TC, DogumYeri = @DogumYeri, 
                    DogumTarihi = @DogumTarihi, MedeniHal = @MedeniHal, 
                    Adres = @Adres, Telefon = @Telefon, Eposta = @Eposta,
                    GuncellemeTarihi = GETDATE()
                WHERE DosyaNo = @DosyaNo";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@DosyaNo", hasta.DosyaNo),
                new SqlParameter("@Ad", hasta.Ad),
                new SqlParameter("@Soyad", hasta.Soyad),
                new SqlParameter("@TC", (object?)hasta.TC ?? DBNull.Value),
                new SqlParameter("@DogumYeri", (object?)hasta.DogumYeri ?? DBNull.Value),
                new SqlParameter("@DogumTarihi", (object?)hasta.DogumTarihi ?? DBNull.Value),
                new SqlParameter("@MedeniHal", (object?)hasta.MedeniHal ?? DBNull.Value),
                new SqlParameter("@Adres", (object?)hasta.Adres ?? DBNull.Value),
                new SqlParameter("@Telefon", (object?)hasta.Telefon ?? DBNull.Value),
                new SqlParameter("@Eposta", (object?)hasta.Eposta ?? DBNull.Value)
            };

            int result = DatabaseConnection.ExecuteNonQuery(query, parameters);
            return result > 0;
        }
    }
}
