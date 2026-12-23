-- Akıllı Teknik Servis ve İş Emri Takip Sistemi
-- SQLite Veritabanı Oluşturma ve Örnek Veri Scripti

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Musteriler (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    Eposta TEXT,
    Adres TEXT
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    PersonelNo TEXT NOT NULL UNIQUE,
    Uzmanlik TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId INTEGER NOT NULL,
    CihazTuru TEXT NOT NULL,
    Marka TEXT NOT NULL,
    Model TEXT NOT NULL,
    SeriNo TEXT NOT NULL UNIQUE,
    EkBilgi TEXT NOT NULL,
    FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
);

CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CihazId INTEGER NOT NULL,
    PersonelId INTEGER NOT NULL,
    ArizaAciklamasi TEXT NOT NULL,
    Durum TEXT NOT NULL,
    TeslimTarihi TEXT NOT NULL,
    TahminiUcret REAL NOT NULL CHECK (TahminiUcret >= 0),
    YapilanIslem TEXT,
    FOREIGN KEY (CihazId) REFERENCES Cihazlar(Id),
    FOREIGN KEY (PersonelId) REFERENCES Personeller(Id)
);

INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES
('Ahmet Kaya', '0532 100 20 30', 'P-101', 'Bilgisayar Donanım'),
('Zeynep Demir', '0533 200 30 40', 'P-102', 'Telefon & Mobil'),
('Mehmet Yıldız', '0534 300 40 50', 'P-103', 'Anakart & Yazılım');

INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) VALUES
('Ayşe Yılmaz', '0541 111 22 33', 'ayse.yilmaz@example.com', 'Kadıköy / İstanbul'),
('Burak Şahin', '0542 222 33 44', 'burak.sahin@example.com', 'Kartal / İstanbul'),
('Elif Çelik', '0543 333 44 55', 'elif.celik@example.com', 'Üsküdar / İstanbul');

INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi) VALUES
(1, 'Bilgisayar', 'Lenovo', 'ThinkPad T14', 'LNV-2026-001', 'RAM: 16 GB | İşlemci: i7-1355U'),
(2, 'Telefon', 'Samsung', 'Galaxy S24', 'SMG-2026-002', 'İşletim Sistemi: Android 14'),
(3, 'Bilgisayar', 'Apple', 'MacBook Air M2', 'APL-2026-003', 'RAM: 8 GB | İşlemci: Apple M2'),
(1, 'Telefon', 'Apple', 'iPhone 15', 'APL-2026-004', 'İşletim Sistemi: iOS 18');

INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem) VALUES
(1, 1, 'Cihaz açılırken aşırı ısınıyor ve fan yüksek ses çıkarıyor.', 'İnceleniyor', '2026-12-20', 1250.00, 'Termal macun kontrolü başlatıldı.'),
(2, 2, 'Ekran dokunmatiği alt kısımda tepki vermiyor ve çatlak mevcut.', 'Parça Bekliyor', '2026-12-21', 4800.00, 'Orijinal ekran siparişi geçildi.'),
(3, 3, 'Şarj almıyor ve batarya yüzdesi sürekli sabit kalıyor.', 'Bekliyor', '2026-12-22', 2200.00, ''),
(4, 2, 'Hoparlörden arama sırasında cızırtılı ses geliyor.', 'Tamamlandı', '2026-12-18', 950.00, 'İç hoparlör temizlendi ve değiştirildi.');
