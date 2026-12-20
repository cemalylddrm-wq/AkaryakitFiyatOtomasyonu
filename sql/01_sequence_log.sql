/* ============================================================
   Adım 4 : Yardımcı nesneler
            - Seq_SiparisNo / Seq_SatisNo sequence'ları
            - IslemLoglari (trigger denetim log tablosu)
   Çalıştırma:
     sqlcmd -S localhost -E -C -f 65001 -b -d EticaretSatisDB -i sql\01_sequence_log.sql
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- 1) Sequence nesneleri ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = OBJECT_ID(N'dbo.Seq_SiparisNo'))
BEGIN
    CREATE SEQUENCE dbo.Seq_SiparisNo
        AS BIGINT
        START WITH 1001
        INCREMENT BY 1;
    PRINT N'Seq_SiparisNo oluşturuldu.';
END
ELSE
    PRINT N'Seq_SiparisNo zaten mevcut.';
GO

IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE object_id = OBJECT_ID(N'dbo.Seq_SatisNo'))
BEGIN
    CREATE SEQUENCE dbo.Seq_SatisNo
        AS BIGINT
        START WITH 5001
        INCREMENT BY 1;
    PRINT N'Seq_SatisNo oluşturuldu.';
END
ELSE
    PRINT N'Seq_SatisNo zaten mevcut.';
GO

/* ---------- 2) IslemLoglari tablosu ---------- */
IF OBJECT_ID(N'dbo.IslemLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IslemLoglari
    (
        LogID        BIGINT IDENTITY(1,1) NOT NULL,
        TabloAd      NVARCHAR(60)  NOT NULL,
        IslemTuru    NVARCHAR(20)  NOT NULL,
        KayitID      INT           NULL,
        Aciklama     NVARCHAR(400) NULL,
        Kullanici    NVARCHAR(128) NOT NULL
            CONSTRAINT DF_IslemLoglari_Kullanici DEFAULT (SUSER_SNAME()),
        IslemTarihi  DATETIME2(0)  NOT NULL
            CONSTRAINT DF_IslemLoglari_IslemTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_IslemLoglari PRIMARY KEY CLUSTERED (LogID),
        CONSTRAINT CK_IslemLoglari_IslemTuru
            CHECK (IslemTuru IN (N'Ekle', N'Guncelle', N'Sil', N'SoftDelete'))
    );
    PRINT N'IslemLoglari tablosu oluşturuldu.';
END
ELSE
    PRINT N'IslemLoglari tablosu zaten mevcut.';
GO

/* ---------- Doğrulama ---------- */
SELECT name AS SequenceAdi, CAST(start_value AS BIGINT) AS Baslangic, CAST(increment AS INT) AS Artis
FROM sys.sequences
WHERE name IN (N'Seq_SiparisNo', N'Seq_SatisNo');

SELECT c.column_id AS Sira, c.name AS Sutun, t.name AS Tip, c.max_length AS Uzunluk, c.is_nullable AS BosOlablilir
FROM sys.columns c
JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID(N'dbo.IslemLoglari')
ORDER BY c.column_id;
GO
