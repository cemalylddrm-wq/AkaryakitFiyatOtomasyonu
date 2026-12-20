/* =============================================================
   AkaryakitOtomasyonu - 00_RunAll.sql
   Tüm kurulumu sırayla çalıştırır (sqlcmd toplu kurulum).

   Kullanım (proje kök dizininden):
     sqlcmd -S "." -E -C -f 65001 -i "Database\00_RunAll.sql"

   Not: 01_CreateDatabase.sql mevcut AkaryakitOtomasyonu
        veritabanını silip sıfırdan oluşturur.
   ============================================================= */
:on error exit

:r Database\01_CreateDatabase.sql
:r Database\02_Tables.sql
:r Database\03_SeedData.sql
:r Database\04_StoredProcedures.sql
:r Database\05_Triggers.sql
:r Database\06_Indexes.sql
:r Database\07_DemoIslemler.sql

PRINT N'=====================================================';
PRINT N'Tüm kurulum başarıyla tamamlandı.';
PRINT N'=====================================================';
GO
