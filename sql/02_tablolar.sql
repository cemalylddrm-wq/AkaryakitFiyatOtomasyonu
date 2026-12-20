/* ============================================================
   Adım 5 : İş tabloları ve kısıtları (3NF)
            Kategoriler, Tedarikciler, Urunler, Musteriler,
            Siparisler, SiparisDetaylari, Satislar

   DİKKAT: Betik tekrar çalıştırıldığında mevcut iş tablolarını
           (ve içindeki verileri) silip sıfırdan oluşturur.

   Çalıştırma:
     sqlcmd -S localhost -E -C -f 65001 -b -d EticaretSatisDB -i sql\02_tablolar.sql
   ============================================================ */

USE EticaretSatisDB;
GO

/* Eski tabloları bağımlılık sırasına göre temizle (tekrar çalıştırılabilirlik) */
DROP TABLE IF EXISTS dbo.Satislar;
DROP TABLE IF EXISTS dbo.SiparisDetaylari;
DROP TABLE IF EXISTS dbo.Siparisler;
DROP TABLE IF EXISTS dbo.Urunler;
DROP TABLE IF EXISTS dbo.Musteriler;
DROP TABLE IF EXISTS dbo.Kategoriler;
DROP TABLE IF EXISTS dbo.Tedarikciler;
GO

/* ------------------------------------------------------------
   1) Kategoriler  (kendi kendine referanslı hiyerarşi)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Kategoriler
(
    KategoriID       INT IDENTITY(1,1) NOT NULL,
    KategoriAd       NVARCHAR(80)  NOT NULL,
    Aciklama         NVARCHAR(300) NULL,
    UstKategoriID    INT           NULL,
    AktifMi          BIT           NOT NULL
        CONSTRAINT DF_Kategoriler_AktifMi DEFAULT (1),
    OlusturmaTarihi  DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Kategoriler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Kategoriler PRIMARY KEY CLUSTERED (KategoriID),
    CONSTRAINT UQ_Kategoriler_KategoriAd UNIQUE (KategoriAd),
    CONSTRAINT FK_Kategoriler_UstKategori FOREIGN KEY (UstKategoriID)
        REFERENCES dbo.Kategoriler (KategoriID),
    CONSTRAINT CK_Kategoriler_UstKategori CHECK (UstKategoriID IS NULL OR UstKategoriID <> KategoriID)
);
GO

/* ------------------------------------------------------------
   2) Tedarikciler
   ------------------------------------------------------------ */
CREATE TABLE dbo.Tedarikciler
(
    TedarikciID      INT IDENTITY(1,1) NOT NULL,
    FirmaAdi         NVARCHAR(150) NOT NULL,
    YetkiliKisi      NVARCHAR(100) NULL,
    Telefon          NVARCHAR(20)  NULL,
    Eposta           NVARCHAR(120) NULL,
    VergiNo          NVARCHAR(11)  NOT NULL,
    Adres            NVARCHAR(300) NULL,
    Sehir            NVARCHAR(60)  NULL,
    AktifMi          BIT           NOT NULL
        CONSTRAINT DF_Tedarikciler_AktifMi DEFAULT (1),
    OlusturmaTarihi  DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Tedarikciler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Tedarikciler PRIMARY KEY CLUSTERED (TedarikciID),
    CONSTRAINT UQ_Tedarikciler_VergiNo UNIQUE (VergiNo)
);
GO

/* ------------------------------------------------------------
   3) Urunler  (TRIGGER'LI TABLO #1)
      KategoriAd / FirmaAd burada TUTULMAZ -> yalnızca FK (3NF)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Urunler
(
    UrunID           INT IDENTITY(1,1) NOT NULL,
    UrunKodu         NVARCHAR(30)  NOT NULL,
    UrunAdi          NVARCHAR(150) NOT NULL,
    KategoriID       INT           NOT NULL,
    TedarikciID      INT           NOT NULL,
    BirimFiyat       DECIMAL(18,2) NOT NULL,
    StokMiktari      INT           NOT NULL,
    AktifMi          BIT           NOT NULL
        CONSTRAINT DF_Urunler_AktifMi DEFAULT (1),
    OlusturmaTarihi  DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Urunler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Urunler PRIMARY KEY CLUSTERED (UrunID),
    CONSTRAINT UQ_Urunler_UrunKodu UNIQUE (UrunKodu),
    CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY (KategoriID)
        REFERENCES dbo.Kategoriler (KategoriID),
    CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY (TedarikciID)
        REFERENCES dbo.Tedarikciler (TedarikciID),
    CONSTRAINT CK_Urunler_BirimFiyat CHECK (BirimFiyat >= 0),
    CONSTRAINT CK_Urunler_StokMiktari CHECK (StokMiktari >= 0)
);
GO

/* ------------------------------------------------------------
   4) Musteriler  (INSTEAD OF DELETE trigger'lı tablo - soft delete)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Musteriler
(
    MusteriID        INT IDENTITY(1,1) NOT NULL,
    Ad               NVARCHAR(60)  NOT NULL,
    Soyad            NVARCHAR(60)  NOT NULL,
    Eposta           NVARCHAR(120) NOT NULL,
    Telefon          NVARCHAR(20)  NULL,
    Adres            NVARCHAR(300) NULL,
    Sehir            NVARCHAR(60)  NULL,
    AktifMi          BIT           NOT NULL
        CONSTRAINT DF_Musteriler_AktifMi DEFAULT (1),
    SilindiMi        BIT           NOT NULL
        CONSTRAINT DF_Musteriler_SilindiMi DEFAULT (0),
    SilinmeTarihi    DATETIME2(0)  NULL,
    KayitTarihi      DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Musteriler_KayitTarihi DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Musteriler PRIMARY KEY CLUSTERED (MusteriID),
    CONSTRAINT UQ_Musteriler_Eposta UNIQUE (Eposta),
    CONSTRAINT CK_Musteriler_SilindiTarihi CHECK
    (
        (SilindiMi = 1 AND SilinmeTarihi IS NOT NULL)
        OR
        (SilindiMi = 0 AND SilinmeTarihi IS NULL)
    )
);
GO

/* ------------------------------------------------------------
   5) Siparisler  (TRIGGER'LI TABLO #2)
      Müşteri adı/e-postası burada TUTULMAZ -> yalnızca MusteriID (3NF)
      Toplam tutar burada TUTULMAZ -> kalemlerden hesaplanır (3NF)
   ------------------------------------------------------------ */
CREATE TABLE dbo.Siparisler
(
    SiparisID        INT IDENTITY(1,1) NOT NULL,
    SiparisNo        NVARCHAR(30)  NOT NULL
        CONSTRAINT DF_Siparisler_SiparisNo
        DEFAULT (N'SIP-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_SiparisNo AS NVARCHAR(20)), 6)),
    MusteriID        INT           NOT NULL,
    SiparisTarihi    DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Siparisler_SiparisTarihi DEFAULT (SYSDATETIME()),
    Durum            NVARCHAR(20)  NOT NULL
        CONSTRAINT DF_Siparisler_Durum DEFAULT (N'Bekliyor'),
    Aciklama         NVARCHAR(300) NULL,
    OlusturmaTarihi  DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Siparisler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Siparisler PRIMARY KEY CLUSTERED (SiparisID),
    CONSTRAINT UQ_Siparisler_SiparisNo UNIQUE (SiparisNo),
    CONSTRAINT FK_Siparisler_Musteriler FOREIGN KEY (MusteriID)
        REFERENCES dbo.Musteriler (MusteriID),
    CONSTRAINT CK_Siparisler_Durum CHECK
        (Durum IN (N'Bekliyor', N'Hazirlaniyor', N'Kargoda', N'TeslimEdildi', N'Iptal'))
);
GO

/* ------------------------------------------------------------
   6) SiparisDetaylari  (sipariş kalemleri; 1NF/3NF için ara tablo)
      Ürün adı TUTULMAZ -> UrunID; fiyat sipariş anındaki anlık görüntüdür.
      Aynı siparişte aynı ürün tek satır (UQ_SiparisID_UrunID).
   ------------------------------------------------------------ */
CREATE TABLE dbo.SiparisDetaylari
(
    SiparisDetayID   INT IDENTITY(1,1) NOT NULL,
    SiparisID        INT           NOT NULL,
    UrunID           INT           NOT NULL,
    Adet             INT           NOT NULL,
    BirimFiyat       DECIMAL(18,2) NOT NULL,
    SatirTutar       AS (CONVERT(DECIMAL(18,2), Adet * BirimFiyat)) PERSISTED,

    CONSTRAINT PK_SiparisDetaylari PRIMARY KEY CLUSTERED (SiparisDetayID),
    CONSTRAINT FK_SiparisDetaylari_Siparisler FOREIGN KEY (SiparisID)
        REFERENCES dbo.Siparisler (SiparisID) ON DELETE CASCADE,
    CONSTRAINT FK_SiparisDetaylari_Urunler FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler (UrunID),
    CONSTRAINT UQ_SiparisDetaylari_SiparisUrun UNIQUE (SiparisID, UrunID),
    CONSTRAINT CK_SiparisDetaylari_Adet CHECK (Adet > 0),
    CONSTRAINT CK_SiparisDetaylari_BirimFiyat CHECK (BirimFiyat >= 0)
);
GO

/* ------------------------------------------------------------
   7) Satislar  (TRIGGER'LI TABLO #3)
      Sipariş başına tek satış (UQ_Satislar_SiparisID).
      MusteriID burada TUTULMAZ -> SiparisID uzerinden erisilir (3NF).
   ------------------------------------------------------------ */
CREATE TABLE dbo.Satislar
(
    SatisID          INT IDENTITY(1,1) NOT NULL,
    SatisNo          NVARCHAR(30)  NOT NULL
        CONSTRAINT DF_Satislar_SatisNo
        DEFAULT (N'SAT-' + RIGHT(N'000000' + CAST(NEXT VALUE FOR dbo.Seq_SatisNo AS NVARCHAR(20)), 6)),
    SiparisID        INT           NOT NULL,
    SatisTarihi      DATETIME2(0)  NOT NULL
        CONSTRAINT DF_Satislar_SatisTarihi DEFAULT (SYSDATETIME()),
    OdemeYontemi     NVARCHAR(20)  NOT NULL,
    ToplamTutar      DECIMAL(18,2) NOT NULL,
    Durum            NVARCHAR(20)  NOT NULL
        CONSTRAINT DF_Satislar_Durum DEFAULT (N'Tamamlandi'),

    CONSTRAINT PK_Satislar PRIMARY KEY CLUSTERED (SatisID),
    CONSTRAINT UQ_Satislar_SatisNo UNIQUE (SatisNo),
    CONSTRAINT UQ_Satislar_SiparisID UNIQUE (SiparisID),
    CONSTRAINT FK_Satislar_Siparisler FOREIGN KEY (SiparisID)
        REFERENCES dbo.Siparisler (SiparisID),
    CONSTRAINT CK_Satislar_OdemeYontemi CHECK
        (OdemeYontemi IN (N'Nakit', N'KrediKarti', N'Havale', N'Kapida')),
    CONSTRAINT CK_Satislar_Durum CHECK (Durum IN (N'Tamamlandi', N'Iade')),
    CONSTRAINT CK_Satislar_ToplamTutar CHECK (ToplamTutar >= 0)
);
GO

/* ---------- Doğrulama ---------- */
SELECT t.name AS Tablo,
       COUNT(c.column_id) AS SutunSayisi
FROM sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name IN (N'Kategoriler', N'Tedarikciler', N'Urunler', N'Musteriler',
                 N'Siparisler', N'SiparisDetaylari', N'Satislar', N'IslemLoglari')
GROUP BY t.name
ORDER BY t.name;

SELECT COUNT(*) AS YabanciAnahtarSayisi
FROM sys.foreign_keys
WHERE parent_object_id IN (OBJECT_ID(N'dbo.Kategoriler'), OBJECT_ID(N'dbo.Tedarikciler'),
                           OBJECT_ID(N'dbo.Urunler'), OBJECT_ID(N'dbo.Musteriler'),
                           OBJECT_ID(N'dbo.Siparisler'), OBJECT_ID(N'dbo.SiparisDetaylari'),
                           OBJECT_ID(N'dbo.Satislar'));
GO
