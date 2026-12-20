/* ============================================================
   Adım 3 : EticaretSatisDB veritabanının oluşturulması
   Çalıştırma:
     sqlcmd -S localhost -E -C -f 65001 -b -i sql\00_veritabani_olustur.sql
   ============================================================ */

IF DB_ID(N'EticaretSatisDB') IS NULL
BEGIN
    CREATE DATABASE EticaretSatisDB;
    PRINT N'EticaretSatisDB veritabanı oluşturuldu.';
END
ELSE
BEGIN
    PRINT N'EticaretSatisDB zaten mevcut; yeniden oluşturulmadı.';
END;
GO

-- Geliştirme ortamı için basit kurtarma modeli (log dosyası gereksiz büyümesin)
ALTER DATABASE EticaretSatisDB SET RECOVERY SIMPLE;
GO

USE EticaretSatisDB;
GO

SELECT DB_NAME() AS Veritabani,
       CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(30)) AS SqlSurumu,
       SYSDATETIME() AS KontrolZamani;
GO
