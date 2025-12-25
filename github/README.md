# SOHATS - Sağlık Ocağı Hasta Takip Sistemi

Sağlık ocaklarında hastaların kayıt, poliklinik sevk, muayene işlemleri, ücretlendirme ve raporlama süreçlerini yöneten bir otomasyon sistemidir.

## Teknoloji Yığını

- **Dil:** C#
- **Framework:** .NET 8.0
- **Arayüz:** Windows Forms (WinForms)
- **Veritabanı:** SQL Server
- **Mimari:** Katmanlı Mimari (Data Access, Business, UI)
- **Veri Erişimi:** ADO.NET (Parametreli sorgular ile SQL Injection koruması)

## Proje Yapısı

```
SOHATS/
├── SOHATS.DataAccess/      # Veri Erişim Katmanı (DAL)
├── SOHATS.Business/         # İş Mantığı Katmanı (BLL)
├── SOHATS.UI/               # Kullanıcı Arayüzü Katmanı
├── Database/                # SQL Veritabanı Scriptleri
└── SOHATS.sln              # Visual Studio Solution Dosyası
```

## Kurulum

### 1. Veritabanı Kurulumu

1. SQL Server Management Studio (SSMS) veya SQL Server'ı açın
2. `Database/CreateDatabase.sql` dosyasını çalıştırın
3. Veritabanı otomatik olarak oluşturulacak ve örnek veriler eklenecektir

**Varsayılan Admin Kullanıcı:**
- Kullanıcı Adı: `admin`
- Şifre: `admin123`

### 2. Bağlantı String Ayarlama

Veritabanı bağlantı string'ini `SOHATS.DataAccess/DatabaseConnection.cs` dosyasındaki `_connectionString` değişkeninde düzenleyebilirsiniz:

```csharp
_connectionString = "Server=localhost;Database=SOHATS;Integrated Security=True;TrustServerCertificate=True;";
```

SQL Server Authentication kullanıyorsanız:

```csharp
_connectionString = "Server=localhost;Database=SOHATS;User Id=kullanici_adi;Password=sifre;TrustServerCertificate=True;";
```

### 3. Projeyi Derleme

1. Visual Studio 2022 veya üzeri sürümü açın
2. `SOHATS.sln` dosyasını açın
3. Solution'ı derleyin (Build Solution)

### 4. Projeyi Çalıştırma

1. `SOHATS.UI` projesini Startup Project olarak ayarlayın
2. F5 tuşuna basarak veya "Start" butonuna tıklayarak projeyi çalıştırın

## Kullanım

### Giriş
- Sistem açıldığında giriş formu görünür
- Varsayılan admin kullanıcısı ile giriş yapabilirsiniz
- Admin yetkisi olan kullanıcılar "Referanslar" menüsünü görebilir

### Hasta İşlemleri
1. Ana menüden "Hasta Kabul" seçeneğini seçin
2. Dosya No alanına hasta dosya numarasını girin ve Enter'a basın
3. Hasta bilgileri otomatik olarak yüklenecektir
4. Poliklinik seçin (Sıra No otomatik oluşturulur)
5. İşlem ekleyin (Muayene, Tahlil vb.)
6. İşlemleri kaydedin
7. Gerekirse "Taburcu" butonuna tıklayın

### Referanslar (Sadece Admin)
- **Poliklinik Tanıtma:** Yeni poliklinik ekleme, düzenleme, silme
- **Kullanıcı Tanıtma:** Yeni kullanıcı ekleme ve yönetme
- **Doktor Tanıtma:** Doktor bilgilerini yönetme

### Raporlar
1. Ana menüden "Raporlar" seçeneğini seçin
2. Tarih aralığı seçin
3. Taburcu filtresi seçin (Hepsi/Taburcu Olmuş/Taburcu Olmamış)
4. "Sorgula" butonuna tıklayın

## Veritabanı Şeması

- **Kullanicilar:** Sistem kullanıcıları ve yetkileri
- **Poliklinikler:** Poliklinik tanımları
- **Doktorlar:** Doktor bilgileri
- **Hastalar:** Hasta kayıtları
- **Sevkler:** Poliklinik sevk kayıtları
- **Islemler:** Yapılabilecek işlemler ve fiyatları
- **YapilanIslemler:** Sevklerde yapılan işlemler

## Önemli Notlar

- Tüm SQL sorguları parametreli olarak yazılmıştır (SQL Injection koruması)
- Hata yönetimi Try-Catch blokları ile sağlanmıştır
- Kodlama standartlarına uygun olarak Türkçe değişken isimlendirmeleri kullanılmıştır
- Transaction desteği kritik işlemler için eklenmiştir

## Lisans

Bu proje eğitim amaçlı olarak hazırlanmıştır.

