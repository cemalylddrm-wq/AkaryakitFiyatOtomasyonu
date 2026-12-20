/* =============================================================
   AkaryakitOtomasyonu - 01_CreateDatabase.sql
   Aşama 1: Veritabanını temiz kurulumla oluşturur.
   DİKKAT: Aynı adlı veritabanı varsa önce siler.
   ============================================================= */
USE master;
GO

IF DB_ID(N'AkaryakitOtomasyonu') IS NOT NULL
BEGIN
    ALTER DATABASE [AkaryakitOtomasyonu] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [AkaryakitOtomasyonu];
END
GO

CREATE DATABASE [AkaryakitOtomasyonu];
GO

ALTER DATABASE [AkaryakitOtomasyonu] SET RECOVERY SIMPLE;
GO

PRINT N'AkaryakitOtomasyonu veritabanı oluşturuldu.';
GO
