/* =============================================================
   AkaryakitOtomasyonu - 02_Tables.sql
   Aşama 2: 3. Normal Form'a uygun 8 tablo ve kısıtlar.

   1) Ulkeler          (ülke; para birimi / kur / telefon kodu burada, 3NF)
   2) Iller            (Türkiye ili veya yabancı başkent; UlkeId + BaskentMi)
   3) Ilceler          (il/başkent -> ilçe hiyerarşisi; 3NF)
   4) YakitTurleri
   5) Tedarikciler
   6) Istasyonlar
   7) FiyatListeleri
   8) Sevkiyatlar
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* 1) Ülkeler (Türkiye + yabancı ülkeler) -----------------------
   Para birimi, sembol, 1 birimin TL karşılığı (KurTL) ve ülke
   fiyat katsayısı ülkeye bağlıdır -> 3NF (Iller'de tekrarlanmaz). */
CREATE TABLE dbo.Ulkeler
(
    UlkeId       INT IDENTITY(1,1) NOT NULL,
    UlkeAdi      NVARCHAR(60)      NOT NULL,
    ParaBirimi   NVARCHAR(10)      NOT NULL,
    ParaSembolu  NVARCHAR(8)       NOT NULL,
    KurTL        DECIMAL(12,4)     NOT NULL,
    FiyatKatsayi DECIMAL(5,2)      NOT NULL CONSTRAINT DF_Ulkeler_FiyatKatsayi DEFAULT (1.00),
    TelefonKodu  NVARCHAR(8)       NOT NULL,
    CONSTRAINT PK_Ulkeler PRIMARY KEY (UlkeId),
    CONSTRAINT UQ_Ulkeler_UlkeAdi UNIQUE (UlkeAdi),
    CONSTRAINT CK_Ulkeler_KurTL CHECK (KurTL > 0),
    CONSTRAINT CK_Ulkeler_FiyatKatsayi CHECK (FiyatKatsayi BETWEEN 0.50 AND 2.00)
);
GO

/* 2) İller (81 Türkiye ili + yabancı ülke başkentleri) ----------
   Türkiye illerinde PlakaKodu 1-81 zorunludur; yabancı
   başkentlerde NULL olabilir. Bu nedenle plaka tekilliği
   06_Indexes.sql içinde filtrelenmiş UNIQUE index ile korunur.  */
CREATE TABLE dbo.Iller
(
    IlId        INT IDENTITY(1,1) NOT NULL,
    IlAdi       NVARCHAR(50)      NOT NULL,
    PlakaKodu   INT               NULL,
    Bolge       NVARCHAR(30)      NULL,
    UlkeId      INT               NOT NULL CONSTRAINT DF_Iller_UlkeId DEFAULT (1),
    BaskentMi   BIT               NOT NULL CONSTRAINT DF_Iller_BaskentMi DEFAULT (0),
    CONSTRAINT PK_Iller PRIMARY KEY (IlId),
    CONSTRAINT FK_Iller_Ulkeler FOREIGN KEY (UlkeId) REFERENCES dbo.Ulkeler (UlkeId),
    CONSTRAINT UQ_Iller_Ulke_IlAdi UNIQUE (UlkeId, IlAdi),
    CONSTRAINT CK_Iller_PlakaKodu CHECK (PlakaKodu IS NULL OR PlakaKodu BETWEEN 1 AND 81)
);
GO

/* 3) İlçeler ---------------------------------------------------- */
CREATE TABLE dbo.Ilceler
(
    IlceId      INT IDENTITY(1,1) NOT NULL,
    IlId        INT               NOT NULL,
    IlceAdi     NVARCHAR(60)      NOT NULL,
    CONSTRAINT PK_Ilceler PRIMARY KEY (IlceId),
    CONSTRAINT FK_Ilceler_Iller FOREIGN KEY (IlId) REFERENCES dbo.Iller (IlId),
    CONSTRAINT UQ_Ilceler_Il_Ilce UNIQUE (IlId, IlceAdi)
);
GO

/* 4) Yakıt Türleri (6 adet, BPET fiyat tablosu sütunları) ------ */
CREATE TABLE dbo.YakitTurleri
(
    YakitId     INT IDENTITY(1,1) NOT NULL,
    YakitAdi    NVARCHAR(30)      NOT NULL,
    Birim       NVARCHAR(10)      NOT NULL CONSTRAINT DF_YakitTurleri_Birim DEFAULT (N'Litre'),
    Aciklama    NVARCHAR(200)     NULL,
    CONSTRAINT PK_YakitTurleri PRIMARY KEY (YakitId),
    CONSTRAINT UQ_YakitTurleri_YakitAdi UNIQUE (YakitAdi),
    CONSTRAINT CK_YakitTurleri_Birim CHECK (Birim IN (N'Litre', N'Kg', N'Adet'))
);
GO

/* 5) Tedarikçiler ----------------------------------------------- */
CREATE TABLE dbo.Tedarikciler
(
    TedarikciId  INT IDENTITY(1,1) NOT NULL,
    FirmaAdi     NVARCHAR(100)     NOT NULL,
    YetkiliKisi  NVARCHAR(80)      NULL,
    Telefon      NVARCHAR(20)      NOT NULL,
    Eposta       NVARCHAR(100)     NULL,
    IlId         INT               NULL,
    CONSTRAINT PK_Tedarikciler PRIMARY KEY (TedarikciId),
    CONSTRAINT FK_Tedarikciler_Iller FOREIGN KEY (IlId) REFERENCES dbo.Iller (IlId)
);
GO

/* 6) İstasyonlar (il + ilçe + marka/istasyon adı) --------------- */
CREATE TABLE dbo.Istasyonlar
(
    IstasyonId   INT IDENTITY(1,1) NOT NULL,
    IstasyonAdi  NVARCHAR(100)     NOT NULL,
    IlId         INT               NOT NULL,
    IlceId       INT               NOT NULL,
    Adres        NVARCHAR(200)     NULL,
    Telefon      NVARCHAR(20)      NULL,
    Aktif        BIT               NOT NULL CONSTRAINT DF_Istasyonlar_Aktif DEFAULT (1),
    CONSTRAINT PK_Istasyonlar PRIMARY KEY (IstasyonId),
    CONSTRAINT FK_Istasyonlar_Iller FOREIGN KEY (IlId) REFERENCES dbo.Iller (IlId),
    CONSTRAINT FK_Istasyonlar_Ilceler FOREIGN KEY (IlceId) REFERENCES dbo.Ilceler (IlceId)
);
GO

/* 7) FiyatListeleri (fiyat geçmişi) -----------------------------
   Her zam/indirim yeni bir satır ekler. Güncel fiyat = aynı
   istasyon+yakıt için en büyük FiyatId'li satırdır.
   OncekiFiyat'ı INSERT trigger'ı doldurur; DegisimYuzdesi ve
   DegisimTuru hesaplanmış (PERSISTED) sütunlardır.            */
CREATE TABLE dbo.FiyatListeleri
(
    FiyatId           INT IDENTITY(1,1) NOT NULL,
    IstasyonId        INT               NOT NULL,
    YakitId           INT               NOT NULL,
    BirimFiyat        DECIMAL(10,2)     NOT NULL,
    OncekiFiyat       DECIMAL(10,2)     NULL,
    DegisimYuzdesi    AS (CONVERT(DECIMAL(10,2),
                          CASE WHEN OncekiFiyat IS NULL OR OncekiFiyat = 0 THEN NULL
                               ELSE (BirimFiyat - OncekiFiyat) * 100.0 / OncekiFiyat END)) PERSISTED,
    DegisimTuru       AS (CASE WHEN OncekiFiyat IS NULL THEN N'İlk Fiyat'
                               WHEN BirimFiyat > OncekiFiyat THEN N'Zam'
                               WHEN BirimFiyat < OncekiFiyat THEN N'İndirim'
                               ELSE N'Değişmedi' END) PERSISTED,
    GuncellemeTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_FiyatListeleri_Tarih DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_FiyatListeleri PRIMARY KEY (FiyatId),
    CONSTRAINT FK_FiyatListeleri_Istasyonlar FOREIGN KEY (IstasyonId) REFERENCES dbo.Istasyonlar (IstasyonId),
    CONSTRAINT FK_FiyatListeleri_YakitTurleri FOREIGN KEY (YakitId) REFERENCES dbo.YakitTurleri (YakitId),
    CONSTRAINT CK_FiyatListeleri_Fiyat CHECK (BirimFiyat > 0),
    CONSTRAINT CK_FiyatListeleri_OncekiFiyat CHECK (OncekiFiyat IS NULL OR OncekiFiyat > 0)
);
GO

/* 8) Sevkiyatlar ------------------------------------------------ */
CREATE TABLE dbo.Sevkiyatlar
(
    SevkiyatId        INT IDENTITY(1,1) NOT NULL,
    TedarikciId       INT               NOT NULL,
    IstasyonId        INT               NOT NULL,
    YakitId           INT               NOT NULL,
    Miktar            DECIMAL(12,2)     NOT NULL,
    BirimAlisFiyati   DECIMAL(10,2)     NOT NULL,
    Tutar             AS (CONVERT(DECIMAL(14,2), Miktar * BirimAlisFiyati)) PERSISTED,
    SevkiyatTarihi    DATETIME2(0)      NOT NULL CONSTRAINT DF_Sevkiyatlar_Tarih DEFAULT (SYSDATETIME()),
    Durum             NVARCHAR(20)      NOT NULL CONSTRAINT DF_Sevkiyatlar_Durum DEFAULT (N'Planlandı'),
    CONSTRAINT PK_Sevkiyatlar PRIMARY KEY (SevkiyatId),
    CONSTRAINT FK_Sevkiyatlar_Tedarikciler FOREIGN KEY (TedarikciId) REFERENCES dbo.Tedarikciler (TedarikciId),
    CONSTRAINT FK_Sevkiyatlar_Istasyonlar FOREIGN KEY (IstasyonId) REFERENCES dbo.Istasyonlar (IstasyonId),
    CONSTRAINT FK_Sevkiyatlar_YakitTurleri FOREIGN KEY (YakitId) REFERENCES dbo.YakitTurleri (YakitId),
    CONSTRAINT CK_Sevkiyatlar_Miktar CHECK (Miktar > 0),
    CONSTRAINT CK_Sevkiyatlar_BirimAlisFiyati CHECK (BirimAlisFiyati > 0),
    CONSTRAINT CK_Sevkiyatlar_Durum CHECK (Durum IN (N'Planlandı', N'Yolda', N'Teslim Edildi', N'İptal'))
);
GO

PRINT N'8 tablo ve kısıtlar oluşturuldu.';
GO
