/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 01
   Yalnızca bu projeye ait AkaryakitFiyatDB veritabanını oluşturur.
   Mevcut AkaryakitOtomasyonu veritabanına dokunmaz.
   ============================================================ */
USE [master];
GO

IF DB_ID(N'AkaryakitFiyatDB') IS NOT NULL
BEGIN
    ALTER DATABASE [AkaryakitFiyatDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [AkaryakitFiyatDB];
END;
GO

CREATE DATABASE [AkaryakitFiyatDB];
GO

USE [AkaryakitFiyatDB];
GO
