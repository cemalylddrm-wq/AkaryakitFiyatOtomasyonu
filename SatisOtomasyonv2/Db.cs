using System;
using System.Data;
using System.Data.SqlClient;

namespace SatisOtomasyonv2
{
    /// <summary>
    /// Veritabanı erişim yardımcısı. Tüm işlemler Stored Procedure ile yapılır.
    /// </summary>
    public static class Db
    {
        // SQL Server bağlantı dizesi.
        // Varsayılan örnek "." (makine adı / localhost). Farklı örnek için Data Source değerini değiştirin (ör. .\SQLEXPRESS).
        public const string ConnectionString =
            @"Data Source=.;Initial Catalog=AkaryakitOtomasyonu;Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>Sonuç kümesi döndüren SP'leri (Listele vb.) DataTable olarak çalıştırır.</summary>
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

        /// <summary>İlk satırın ilk sütununu döndüren SP'leri (Ekle → YeniId) çalıştırır.</summary>
        public static object Calistir(string spAdi, params SqlParameter[] parametreler)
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

        /// <summary>SQL parametresi üretir (decimal için ölçek, tarih için DateTime2 ayarlanır).</summary>
        public static SqlParameter P(string ad, object deger)
        {
            if (deger == null)
                return new SqlParameter(ad, DBNull.Value);

            if (deger is decimal)
                return new SqlParameter(ad, SqlDbType.Decimal) { Precision = 18, Scale = 3, Value = deger };

            if (deger is DateTime)
                return new SqlParameter(ad, SqlDbType.DateTime2) { Value = deger };

            return new SqlParameter(ad, deger);
        }
    }
}
