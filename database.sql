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
