using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AkaryakitFiyatOtomasyonu
{
    /// <summary>
    /// Veritabanı erişiminin tek noktası. Her metot Stored Procedure çağırır;
    /// uygulama içinde hiçbir yerde inline SQL kullanılmaz.
    /// </summary>
    internal static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var ayar = ConfigurationManager.ConnectionStrings["AkaryakitDB"];
                if (ayar == null || string.IsNullOrWhiteSpace(ayar.ConnectionString))
                    throw new InvalidOperationException(
                        "App.config içinde 'AkaryakitDB' bağlantı dizesi bulunamadı.");
                return ayar.ConnectionString;
            }
        }

        /// <summary>Sonuç kümesi döndüren SP'ler için DataTable döndürür.</summary>
        public static DataTable Listele(string spAdi, params SqlParameter[] parametreler)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spAdi, conn) { CommandType = CommandType.StoredProcedure })
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>İlk satırın ilk sütununu döndüren SP'ler için (ör. yeni ID).</summary>
        public static object TekDeger(string spAdi, params SqlParameter[] parametreler)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spAdi, conn) { CommandType = CommandType.StoredProcedure })
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Ekle / güncelle / sil gibi işlem SP'leri için etkilenen satır sayısı.</summary>
        public static int Calistir(string spAdi, params SqlParameter[] parametreler)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spAdi, conn) { CommandType = CommandType.StoredProcedure })
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Bağlı sunucu ve veritabanı bilgisini döndürür.</summary>
        public static string SunucuBilgisi()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string sunucu = conn.DataSource == "." ? "yerel SQL Server" : conn.DataSource;
                return sunucu + "  •  " + conn.Database;
            }
        }

        /// <summary>Tipi koruyarak SqlParameter üretir.</summary>
        public static SqlParameter P(string ad, object deger)
        {
            if (deger == null)
                return new SqlParameter(ad, DBNull.Value);

            if (deger is decimal)
                return new SqlParameter(ad, SqlDbType.Decimal)
                {
                    Precision = 10,
                    Scale = 2,
                    Value = deger
                };

            if (deger is DateTime)
                return new SqlParameter(ad, SqlDbType.DateTime2) { Value = deger };

            return new SqlParameter(ad, deger);
        }

        /// <summary>SQL hatalarını kullanıcıya gösterilecek sade mesajlara çevirir.</summary>
        public static string HataMesaji(Exception ex)
        {
            var sqlEx = ex as SqlException;
            if (sqlEx == null) return ex.Message;

            // Trigger ve stored procedure'lardan gelen özel mesajlar.
            if (sqlEx.Number >= 50000 && sqlEx.Number < 50100)
                return sqlEx.Message;

            switch (sqlEx.Number)
            {
                case 2627:
                case 2601:
                    return "Bu istasyon ve yakıt için ikinci bir fiyat kaydı oluşturulamaz. Güncelle butonunu kullanın.";
                case 547:
                    return "İlişkili kayıt olduğu için bu işlem yapılamıyor (yabancı anahtar kısıtı).";
                case 4060:
                case 53:
                case -1:
                    return "Veritabanına bağlanılamadı. App.config bağlantı dizesini ve SQL Server hizmetini kontrol edin.";
                case 18456:
                    return "SQL Server kimlik doğrulaması başarısız. Windows kullanıcısıyla bağlanmayı deneyin.";
            }

            return sqlEx.Message;
        }
    }
}
