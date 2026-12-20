/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 02
   Sade şema: YakitTurleri, Istasyonlar, FiyatKayitlari + FiyatLog
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

CREATE TABLE dbo.YakitTurleri
(
    YakitId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_YakitTurleri PRIMARY KEY,
    YakitAdi NVARCHAR(40)      NOT NULL CONSTRAINT UQ_YakitTurleri_YakitAdi UNIQUE
);
GO

CREATE TABLE dbo.Istasyonlar
(
    IstasyonId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Istasyonlar PRIMARY KEY,
    IstasyonAdi NVARCHAR(80)      NOT NULL,
    Sehir       NVARCHAR(40)      NOT NULL,
    AktifMi     BIT               NOT NULL CONSTRAINT DF_Istasyonlar_AktifMi DEFAULT (1)
);
GO

CREATE TABLE dbo.FiyatKayitlari
(
    FiyatId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FiyatKayitlari PRIMARY KEY,
    IstasyonId        INT               NOT NULL,
    YakitId           INT               NOT NULL,
    Fiyat             DECIMAL(10,2)     NOT NULL,
    GuncellemeTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_FiyatKayitlari_Tarih DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_FiyatKayitlari_Istasyonlar FOREIGN KEY (IstasyonId) REFERENCES dbo.Istasyonlar (IstasyonId),
    CONSTRAINT FK_FiyatKayitlari_YakitTurleri FOREIGN KEY (YakitId) REFERENCES dbo.YakitTurleri (YakitId),
    CONSTRAINT UQ_FiyatKayitlari_Istasyon_Yakit UNIQUE (IstasyonId, YakitId)
);
GO

/* Trigger'ın fiyat değişimlerini yazdığı basit log tablosu (opsiyonel katman). */
CREATE TABLE dbo.FiyatLog
(
    LogId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FiyatLog PRIMARY KEY,
    FiyatId    INT               NOT NULL,
    IstasyonId INT               NOT NULL,
    YakitId    INT               NOT NULL,
    EskiFiyat  DECIMAL(10,2)     NULL,
    YeniFiyat  DECIMAL(10,2)     NOT NULL,
    Islem      NVARCHAR(20)      NOT NULL,
    LogTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_FiyatLog_Tarih DEFAULT (SYSDATETIME())
);
GO

CREATE INDEX IX_FiyatKayitlari_GuncellemeTarihi
    ON dbo.FiyatKayitlari (GuncellemeTarihi DESC);
GO

CREATE INDEX IX_FiyatLog_LogTarihi
    ON dbo.FiyatLog (LogTarihi DESC);
GO
