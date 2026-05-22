# Soru Bankası Otomasyonu

Bu proje, C# Windows Forms ve SQL Server kullanılarak geliştirilmiş basit bir **Soru Bankası Otomasyonu** uygulamasıdır. Uygulama üzerinden ders ve konu eklenebilir, sorular kaydedilebilir, kayıtlı sorular listelenebilir ve test çözme ekranı üzerinden sorular cevaplanabilir.

## Kullanılan Teknolojiler

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQL Server 2022 Express
- System.Data.SqlClient
- Visual Studio Community 2022

## Proje Özellikleri

- Ders ekleme
- Konu ekleme
- Derslere göre konu listeleme
- Soru ekleme
- Soruları listeleme
- Rastgele soru getirerek test çözme
- Cevaplanan soruların tekrar cevaplanmasını engelleme
- Çözülen soruların tekrar gelmemesi
- Tüm sorular bittiğinde kullanıcıya bilgi verme

## Veritabanı Bilgileri

Proje SQL Server üzerinde `SoruBankasiDb` adlı veritabanı ile çalışmaktadır.

Bağlantı bilgisi `DbBaglanti.cs` dosyasında yer almaktadır:

```csharp
Server=localhost\SQLEXPRESS;Database=SoruBankasiDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Kendi bilgisayarınızda farklı bir SQL Server adı kullanıyorsanız bu kısmı düzenlemeniz gerekir.

Örnek:

```csharp
Server=.;Database=SoruBankasiDb;Trusted_Connection=True;TrustServerCertificate=True;
```

veya

```csharp
Server=DESKTOP-XXXX\SQLEXPRESS;Database=SoruBankasiDb;Trusted_Connection=True;TrustServerCertificate=True;
```

## Veritabanı Tabloları

Projede 3 temel tablo bulunmaktadır:

### Dersler

| Alan | Açıklama |
|---|---|
| ders_id | Ders numarası, primary key |
| ders_adi | Ders adı |

### Konular

| Alan | Açıklama |
|---|---|
| konu_id | Konu numarası, primary key |
| ders_id | Dersler tablosuna bağlı foreign key |
| konu_adi | Konu adı |

### Sorular

| Alan | Açıklama |
|---|---|
| soru_id | Soru numarası, primary key |
| ders_id | Dersler tablosuna bağlı foreign key |
| konu_id | Konular tablosuna bağlı foreign key |
| soru_metni | Soru metni |
| A | A şıkkı |
| B | B şıkkı |
| C | C şıkkı |
| D | D şıkkı |
| dogru_cevap | Doğru cevap bilgisi |

## Veritabanı Diyagramı

Aşağıda projede kullanılan veritabanı diyagramı gösterilmiştir:

![Database Diagram](screenshots/database-diagram.png)

Veritabanında tablolar arasında aşağıdaki ilişkiler bulunmaktadır:

- Dersler → Konular: 1-N
- Dersler → Sorular: 1-N
- Konular → Sorular: 1-N

Her soru bir derse ve bir konuya bağlı olarak tutulmaktadır.

## Veritabanı Kurulumu

SQL Server Management Studio üzerinde aşağıdaki script çalıştırılarak veritabanı oluşturulabilir:

```sql
CREATE DATABASE SoruBankasiDb;
GO

USE SoruBankasiDb;
GO

CREATE TABLE Dersler (
    ders_id INT IDENTITY(1,1) PRIMARY KEY,
    ders_adi NVARCHAR(100) NOT NULL
);

CREATE TABLE Konular (
    konu_id INT IDENTITY(1,1) PRIMARY KEY,
    ders_id INT NOT NULL,
    konu_adi NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Konular_Dersler
        FOREIGN KEY (ders_id) REFERENCES Dersler(ders_id)
);

CREATE TABLE Sorular (
    soru_id INT IDENTITY(1,1) PRIMARY KEY,
    ders_id INT NOT NULL,
    konu_id INT NOT NULL,
    soru_metni NVARCHAR(MAX) NOT NULL,
    A NVARCHAR(255) NOT NULL,
    B NVARCHAR(255) NOT NULL,
    C NVARCHAR(255) NOT NULL,
    D NVARCHAR(255) NOT NULL,
    dogru_cevap NVARCHAR(1) NOT NULL,
    CONSTRAINT FK_Sorular_Dersler
        FOREIGN KEY (ders_id) REFERENCES Dersler(ders_id),
    CONSTRAINT FK_Sorular_Konular
        FOREIGN KEY (konu_id) REFERENCES Konular(konu_id)
);
```

İsteğe bağlı örnek veri:

```sql
INSERT INTO Dersler (ders_adi)
VALUES ('Veritabanı'), ('Programlama');

INSERT INTO Konular (ders_id, konu_adi)
VALUES 
(1, 'SQL Temelleri'),
(1, 'Tablolar ve İlişkiler'),
(2, 'C# Temelleri');

INSERT INTO Sorular (ders_id, konu_id, soru_metni, A, B, C, D, dogru_cevap)
VALUES
(1, 1, 'SQL Server üzerinde veri çekmek için hangi komut kullanılır?', 'SELECT', 'INSERT', 'UPDATE', 'DELETE', 'A'),
(1, 2, 'Primary key ne için kullanılır?', 'Tabloyu silmek için', 'Kayıtları benzersiz tanımlamak için', 'Veritabanını kapatmak için', 'Şifreleme yapmak için', 'B'),
(2, 3, 'C# dilinde metinsel veri tipi hangisidir?', 'int', 'double', 'string', 'bool', 'C');
```

## Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza indirin veya klonlayın.

```bash
git clone https://github.com/kullanici-adiniz/SoruBankasi.git
```

2. Visual Studio Community 2022 ile `SoruBankasi.sln` dosyasını açın.

3. SQL Server Management Studio üzerinden `SoruBankasiDb` veritabanını oluşturun.

4. Yukarıdaki veritabanı scriptini çalıştırın.

5. `DbBaglanti.cs` dosyasındaki bağlantı adresini kendi SQL Server bilginize göre kontrol edin.

6. Visual Studio üzerinde projeyi başlatın.

## Uygulama Kullanımı

### Ana Menü

Uygulama açıldığında ana menü ekranı gelir. Bu ekrandan diğer sayfalara geçiş yapılır.

### Konular

Bu ekranda yeni ders eklenebilir ve seçilen derse bağlı konu eklenebilir.

Kullanım:

1. Ders adı girilir.
2. Ders ekle butonuna basılır.
3. Eklenen ders seçilir.
4. Konu adı girilir.
5. Konu ekle butonuna basılır.

### Soru Ekle

Bu ekranda seçilen ders ve konuya soru eklenir.

Kullanım:

1. Ders seçilir.
2. Konu seçilir.
3. Soru metni yazılır.
4. A, B, C ve D seçenekleri doldurulur.
5. Doğru cevap seçilir.
6. Kaydet butonuna basılır.

### Soruları Listele

Bu ekranda veritabanına kaydedilen sorular görüntülenir.

### Test Çöz

Bu ekranda kayıtlı sorular rastgele şekilde kullanıcıya gösterilir. Kullanıcı cevap verdikten sonra aynı soru tekrar cevaplanamaz. Çözülen sorular tekrar gelmez. Tüm sorular bittiğinde kullanıcıya bilgi mesajı gösterilir.

## Uygulama Görselleri

### Ana Menü

![Ana Menü](screenshots/ana-menu.png)

### Ders ve Konu Yönetimi

![Ders ve Konu Yönetimi](screenshots/konular.png)

### Soru Ekle

![Soru Ekle](screenshots/soru-ekle.png)

### Soruları Listele

![Soruları Listele](screenshots/sorulari-listele.png)

### Test Çöz

![Test Çöz](screenshots/test-coz.png)

## Proje Durumu

Projenin temel işlemleri çalışır durumdadır. Ders, konu ve soru ekleme işlemleri yapılabilir. Kullanıcı test çözme ekranında soruları rastgele sırayla cevaplayabilir.

## Geliştirici

Bu proje, okul ödevi kapsamında geliştirilmiştir.


## Not

Bu sürümde SQL Server bağlantısı için .NET Framework içinde gelen `System.Data.SqlClient` kullanılmıştır. Bu yüzden `Microsoft.Data.SqlClient.SNI.x86.dll` hatası alınmaz.
