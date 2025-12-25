-- Sağlık Ocağı Hasta Takip Sistemi (SOHATS) Veritabanı Oluşturma Scripti
-- SQL Server için hazırlanmıştır

-- Veritabanını oluştur (eğer yoksa)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SOHATS')
BEGIN
    CREATE DATABASE SOHATS;
END
GO

USE SOHATS;
GO

-- 1. Kullanıcılar Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Kullanicilar]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Kullanicilar] (
        [KullaniciID] INT IDENTITY(1,1) PRIMARY KEY,
        [KullaniciKodu] NVARCHAR(50) NOT NULL UNIQUE,
        [Sifre] NVARCHAR(100) NOT NULL,
        [Yetki] NVARCHAR(20) NOT NULL CHECK ([Yetki] IN ('Admin', 'Personel')),
        [Ad] NVARCHAR(50) NOT NULL,
        [Soyad] NVARCHAR(50) NOT NULL,
        [OlusturmaTarihi] DATETIME DEFAULT GETDATE(),
        [Aktif] BIT DEFAULT 1
    );
END
GO

-- 2. Poliklinikler Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Poliklinikler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Poliklinikler] (
        [PoliklinikID] INT IDENTITY(1,1) PRIMARY KEY,
        [PoliklinikAdi] NVARCHAR(100) NOT NULL,
        [Durum] NVARCHAR(20) NOT NULL CHECK ([Durum] IN ('Geçerli', 'Geçersiz')),
        [Aciklama] NVARCHAR(500),
        [OlusturmaTarihi] DATETIME DEFAULT GETDATE()
    );
END
GO

-- 3. Doktorlar Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Doktorlar]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Doktorlar] (
        [DoktorID] INT IDENTITY(1,1) PRIMARY KEY,
        [DoktorKodu] NVARCHAR(50) NOT NULL UNIQUE,
        [Ad] NVARCHAR(50) NOT NULL,
        [Soyad] NVARCHAR(50) NOT NULL,
        [PoliklinikID] INT NOT NULL,
        [Aktif] BIT DEFAULT 1,
        FOREIGN KEY ([PoliklinikID]) REFERENCES [dbo].[Poliklinikler]([PoliklinikID])
    );
END
GO

-- 4. Hastalar Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Hastalar]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Hastalar] (
        [HastaID] INT IDENTITY(1,1) PRIMARY KEY,
        [DosyaNo] NVARCHAR(50) NOT NULL UNIQUE,
        [Ad] NVARCHAR(50) NOT NULL,
        [Soyad] NVARCHAR(50) NOT NULL,
        [TC] NVARCHAR(11),
        [DogumYeri] NVARCHAR(100),
        [DogumTarihi] DATE,
        [MedeniHal] NVARCHAR(20),
        [Adres] NVARCHAR(500),
        [Telefon] NVARCHAR(20),
        [Eposta] NVARCHAR(100),
        [OlusturmaTarihi] DATETIME DEFAULT GETDATE(),
        [GuncellemeTarihi] DATETIME
    );
END
GO

-- 5. Sevkler Tablosu (Visit)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sevkler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Sevkler] (
        [SevkID] INT IDENTITY(1,1) PRIMARY KEY,
        [DosyaNo] NVARCHAR(50) NOT NULL,
        [SevkTarihi] DATE NOT NULL,
        [PoliklinikID] INT NOT NULL,
        [Saat] TIME,
        [SiraNo] INT NOT NULL,
        [TaburcuDurumu] BIT DEFAULT 0,
        [TaburcuSaati] TIME,
        [Aciklama] NVARCHAR(500),
        [OlusturmaTarihi] DATETIME DEFAULT GETDATE(),
        FOREIGN KEY ([DosyaNo]) REFERENCES [dbo].[Hastalar]([DosyaNo]),
        FOREIGN KEY ([PoliklinikID]) REFERENCES [dbo].[Poliklinikler]([PoliklinikID]),
        CONSTRAINT [UQ_Sevk_DosyaNo_Tarih] UNIQUE ([DosyaNo], [SevkTarihi], [SiraNo])
    );
END
GO

-- 6. İşlemler Tablosu (Procedures)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Islemler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Islemler] (
        [IslemID] INT IDENTITY(1,1) PRIMARY KEY,
        [IslemAdi] NVARCHAR(200) NOT NULL,
        [BirimFiyat] DECIMAL(18,2) NOT NULL DEFAULT 0,
        [Aktif] BIT DEFAULT 1,
        [Aciklama] NVARCHAR(500)
    );
END
GO

-- 7. Yapılan İşlemler Tablosu
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[YapilanIslemler]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[YapilanIslemler] (
        [YapilanIslemID] INT IDENTITY(1,1) PRIMARY KEY,
        [SevkID] INT NOT NULL,
        [IslemID] INT NOT NULL,
        [DoktorKodu] NVARCHAR(50),
        [Miktar] INT NOT NULL DEFAULT 1,
        [BirimFiyat] DECIMAL(18,2) NOT NULL,
        [ToplamTutar] DECIMAL(18,2) NOT NULL,
        [Aciklama] NVARCHAR(500),
        FOREIGN KEY ([SevkID]) REFERENCES [dbo].[Sevkler]([SevkID]),
        FOREIGN KEY ([IslemID]) REFERENCES [dbo].[Islemler]([IslemID])
    );
END
GO

-- Index'ler
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Hastalar_DosyaNo')
BEGIN
    CREATE INDEX IX_Hastalar_DosyaNo ON [dbo].[Hastalar]([DosyaNo]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Hastalar_AdSoyad')
BEGIN
    CREATE INDEX IX_Hastalar_AdSoyad ON [dbo].[Hastalar]([Ad], [Soyad]);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Sevkler_Tarih')
BEGIN
    CREATE INDEX IX_Sevkler_Tarih ON [dbo].[Sevkler]([SevkTarihi]);
END
GO

-- Varsayılan veriler (Örnek Admin kullanıcı - Şifre: admin123)
IF NOT EXISTS (SELECT * FROM [dbo].[Kullanicilar] WHERE [KullaniciKodu] = 'admin')
BEGIN
    INSERT INTO [dbo].[Kullanicilar] ([KullaniciKodu], [Sifre], [Yetki], [Ad], [Soyad])
    VALUES ('admin', 'admin123', 'Admin', 'Admin', 'Kullanıcı');
END
GO

-- Örnek Poliklinikler
IF NOT EXISTS (SELECT * FROM [dbo].[Poliklinikler] WHERE [PoliklinikAdi] = 'Genel Pratisyen')
BEGIN
    INSERT INTO [dbo].[Poliklinikler] ([PoliklinikAdi], [Durum], [Aciklama])
    VALUES ('Genel Pratisyen', 'Geçerli', 'Genel muayene ve tedavi');
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Poliklinikler] WHERE [PoliklinikAdi] = 'Çocuk Sağlığı')
BEGIN
    INSERT INTO [dbo].[Poliklinikler] ([PoliklinikAdi], [Durum], [Aciklama])
    VALUES ('Çocuk Sağlığı', 'Geçerli', 'Çocuk hastalıkları ve bakımı');
END
GO

-- Örnek İşlemler
IF NOT EXISTS (SELECT * FROM [dbo].[Islemler] WHERE [IslemAdi] = 'Muayene')
BEGIN
    INSERT INTO [dbo].[Islemler] ([IslemAdi], [BirimFiyat], [Aciklama])
    VALUES ('Muayene', 50.00, 'Genel muayene ücreti');
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Islemler] WHERE [IslemAdi] = 'Kan Tahlili')
BEGIN
    INSERT INTO [dbo].[Islemler] ([IslemAdi], [BirimFiyat], [Aciklama])
    VALUES ('Kan Tahlili', 100.00, 'Tam kan sayımı');
END
GO

PRINT 'Veritabanı başarıyla oluşturuldu!';
GO

