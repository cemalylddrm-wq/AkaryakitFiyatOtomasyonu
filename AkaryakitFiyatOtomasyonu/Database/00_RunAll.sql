/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 00_RunAll.sql
   Tüm kurulumu sırayla çalıştırır.
   Kullanım (AkaryakitFiyatOtomasyonu klasöründe):
     sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
   veya Kurulum.cmd dosyasına çift tıklayın.
   ============================================================ */
:on error exit

:r Database\01_CreateDatabase.sql
:r Database\02_Tables.sql
:r Database\03_SeedData.sql
:r Database\04_StoredProcedures.sql
:r Database\05_Trigger.sql
:r Database\06_DemoLog.sql
:r Database\07_EskiKayitlar.sql

PRINT N'=====================================================';
PRINT N'AkaryakitFiyatDB kurulumu başarıyla tamamlandı.';
PRINT N'=====================================================';
GO
