using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>
    /// Tüm veritabanı bağlantı ve sorgu işlemlerini tek merkezde toplayan sınıf.
    /// Tüm bağlantılar using bloğu ile kapatılır ve tüm sorgular parametrelidir.
    /// </summary>
    public class Veritabani
    {
        private readonly string _dbDosyaYolu;
        private readonly string _connectionString;

        public string DbDosyaYolu => _dbDosyaYolu;

        public Veritabani()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dbDir = Path.Combine(baseDir, "Database");
            Directory.CreateDirectory(dbDir);

            _dbDosyaYolu = Path.Combine(dbDir, "TeknikServis.db");
            _connectionString = $"Data Source={_dbDosyaYolu};Foreign Keys=True;";
        }

        private SqliteConnection BaglantiOlustur()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using (var pragma = conn.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            return conn;
        }

        /// <summary>
        /// Tablolar yoksa oluşturur; örnek kayıt yoksa başlangıç verilerini ekler.
        /// </summary>
        public void VeritabaniniHazirla()
        {
            using (var conn = BaglantiOlustur())
            {
                string ddl = @"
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
                    );";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = ddl;
                    cmd.ExecuteNonQuery();
                }

                // Eğer personel tablosu boşsa örnek verileri ekle
                long personelSayisi = 0;
                using (var countCmd = conn.CreateCommand())
                {
                    countCmd.CommandText = "SELECT COUNT(*) FROM Personeller;";
                    personelSayisi = Convert.ToInt64(countCmd.ExecuteScalar());
                }

                if (personelSayisi == 0)
                {
                    OrnekVerileriEkle(conn);
                }
            }
        }

        private void OrnekVerileriEkle(SqliteConnection conn)
        {
            using (var tx = conn.BeginTransaction())
            {
                // Personeller
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES
                        ('Ahmet Kaya', '0532 100 20 30', 'P-101', 'Bilgisayar Donanım'),
                        ('Zeynep Demir', '0533 200 30 40', 'P-102', 'Telefon & Mobil'),
                        ('Mehmet Yıldız', '0534 300 40 50', 'P-103', 'Anakart & Yazılım');";
                    cmd.ExecuteNonQuery();
                }

                // Müşteriler
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) VALUES
                        ('Ayşe Yılmaz', '0541 111 22 33', 'ayse.yilmaz@example.com', 'Kadıköy / İstanbul'),
                        ('Burak Şahin', '0542 222 33 44', 'burak.sahin@example.com', 'Kartal / İstanbul'),
                        ('Elif Çelik', '0543 333 44 55', 'elif.celik@example.com', 'Üsküdar / İstanbul');";
                    cmd.ExecuteNonQuery();
                }

                // Cihazlar
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi) VALUES
                        (1, 'Bilgisayar', 'Lenovo', 'ThinkPad T14', 'LNV-2026-001', 'RAM: 16 GB | İşlemci: i7-1355U'),
                        (2, 'Telefon', 'Samsung', 'Galaxy S24', 'SMG-2026-002', 'İşletim Sistemi: Android 14'),
                        (3, 'Bilgisayar', 'Apple', 'MacBook Air M2', 'APL-2026-003', 'RAM: 8 GB | İşlemci: Apple M2'),
                        (1, 'Telefon', 'Apple', 'iPhone 15', 'APL-2026-004', 'İşletim Sistemi: iOS 18');";
                    cmd.ExecuteNonQuery();
                }

                // İş Emirleri
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem) VALUES
                        (1, 1, 'Cihaz açılırken aşırı ısınıyor ve fan yüksek ses çıkarıyor.', 'İnceleniyor', '2026-12-20', 1250.00, 'Termal macun kontrolü başlatıldı.'),
                        (2, 2, 'Ekran dokunmatiği alt kısımda tepki vermiyor ve çatlak mevcut.', 'Parça Bekliyor', '2026-12-21', 4800.00, 'Orijinal ekran siparişi geçildi.'),
                        (3, 3, 'Şarj almıyor ve batarya yüzdesi sürekli sabit kalıyor.', 'Bekliyor', '2026-12-22', 2200.00, ''),
                        (4, 2, 'Hoparlörden arama sırasında cızırtılı ses geliyor.', 'Tamamlandı', '2026-12-18', 950.00, 'İç hoparlör temizlendi ve değiştirildi.');";
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }

        // ==================== MÜŞTERİ İŞLEMLERİ ====================

        public List<Musteri> MusterileriGetir()
        {
            var liste = new List<Musteri>();

            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY Id DESC;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var musteri = new Musteri(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                        );
                        liste.Add(musteri);
                    }
                }
            }

            return liste;
        }

        public void MusteriEkle(Musteri musteri)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres)
                    VALUES (@adSoyad, @telefon, @eposta, @adres);";
                cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@eposta", musteri.Eposta ?? string.Empty);
                cmd.Parameters.AddWithValue("@adres", musteri.Adres ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
        }

        public void MusteriGuncelle(Musteri musteri)
        {
            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE Musteriler
                    SET AdSoyad = @adSoyad, Telefon = @telefon, Eposta = @eposta, Adres = @adres
                    WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", musteri.Id);
                cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                cmd.Parameters.AddWithValue("@telefon", musteri.Telefon);
                cmd.Parameters.AddWithValue("@eposta", musteri.Eposta ?? string.Empty);
                cmd.Parameters.AddWithValue("@adres", musteri.Adres ?? string.Empty);
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== PERSONEL İŞLEMLERİ ====================

        public List<Personel> PersonelleriGetir()
        {
            var liste = new List<Personel>();

            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY AdSoyad;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var p = new Personel(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4)
                        );
                        liste.Add(p);
                    }
                }
            }

            return liste;
        }

        // ==================== CİHAZ & İŞ EMRİ İŞLEMLERİ ====================

        public bool SeriNoVarMi(string seriNo)
        {
            string temiz = (seriNo ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Cihazlar WHERE UPPER(SeriNo) = @seriNo;";
                cmd.Parameters.AddWithValue("@seriNo", temiz);
                long adet = Convert.ToInt64(cmd.ExecuteScalar());
                return adet > 0;
            }
        }

        public void CihazVeIsEmriEkle(Cihaz cihaz, IsEmri isEmri)
        {
            if (SeriNoVarMi(cihaz.SeriNo))
            {
                throw new InvalidOperationException($"'{cihaz.SeriNo}' seri numaralı cihaz zaten kayıtlı. Aynı SeriNo ile ikinci kayıt yapılamaz.");
            }

            using (var conn = BaglantiOlustur())
            using (var tx = conn.BeginTransaction())
            {
                long yeniCihazId;

                using (var cmdCihaz = conn.CreateCommand())
                {
                    cmdCihaz.Transaction = tx;
                    cmdCihaz.CommandText = @"
                        INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi)
                        VALUES (@musteriId, @cihazTuru, @marka, @model, @seriNo, @ekBilgi);
                        SELECT last_insert_rowid();";
                    cmdCihaz.Parameters.AddWithValue("@musteriId", isEmri.Musteri.Id);
                    cmdCihaz.Parameters.AddWithValue("@cihazTuru", EnumYardimci.CihazTuruMetni(cihaz.Tur));
                    cmdCihaz.Parameters.AddWithValue("@marka", cihaz.Marka);
                    cmdCihaz.Parameters.AddWithValue("@model", cihaz.Model);
                    cmdCihaz.Parameters.AddWithValue("@seriNo", cihaz.SeriNo);
                    cmdCihaz.Parameters.AddWithValue("@ekBilgi", cihaz.EkBilgiOzet());
                    yeniCihazId = Convert.ToInt64(cmdCihaz.ExecuteScalar());
                }

                using (var cmdIsEmri = conn.CreateCommand())
                {
                    cmdIsEmri.Transaction = tx;
                    cmdIsEmri.CommandText = @"
                        INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                        VALUES (@cihazId, @personelId, @ariza, @durum, @teslimTarihi, @ucret, @yapilanIslem);";
                    cmdIsEmri.Parameters.AddWithValue("@cihazId", yeniCihazId);
                    cmdIsEmri.Parameters.AddWithValue("@personelId", isEmri.Personel.Id);
                    cmdIsEmri.Parameters.AddWithValue("@ariza", isEmri.ArizaAciklamasi);
                    cmdIsEmri.Parameters.AddWithValue("@durum", EnumYardimci.DurumMetni(isEmri.Durum));
                    cmdIsEmri.Parameters.AddWithValue("@teslimTarihi", isEmri.TeslimTarihi.ToString("yyyy-MM-dd"));
                    cmdIsEmri.Parameters.AddWithValue("@ucret", Convert.ToDouble(isEmri.TahminiUcret));
                    cmdIsEmri.Parameters.AddWithValue("@yapilanIslem", isEmri.YapilanIslem ?? string.Empty);
                    cmdIsEmri.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }

        public List<IsEmriListeSatiri> IsEmirleriniListele(string durumFiltre = "Tümü", string aramaMetni = "")
        {
            var liste = new List<IsEmriListeSatiri>();
            string sql = @"
                SELECT ie.Id, m.AdSoyad, c.CihazTuru, c.Marka || ' ' || c.Model, c.SeriNo, c.EkBilgi,
                       p.AdSoyad, ie.ArizaAciklamasi, ie.Durum, ie.TeslimTarihi, ie.TahminiUcret,
                       COALESCE(ie.YapilanIslem, '')
                FROM IsEmirleri ie
                INNER JOIN Cihazlar c ON ie.CihazId = c.Id
                INNER JOIN Musteriler m ON c.MusteriId = m.Id
                INNER JOIN Personeller p ON ie.PersonelId = p.Id
                WHERE (@durum = 'Tümü' OR ie.Durum = @durum)
                  AND (@arama = '' OR LOWER(m.AdSoyad) LIKE @aramaLike OR LOWER(c.SeriNo) LIKE @aramaLike)
                ORDER BY ie.Id DESC;";

            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                string temizDurum = string.IsNullOrWhiteSpace(durumFiltre) ? "Tümü" : durumFiltre.Trim();
                string temizArama = (aramaMetni ?? string.Empty).Trim().ToLowerInvariant();

                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@durum", temizDurum);
                cmd.Parameters.AddWithValue("@arama", temizArama);
                cmd.Parameters.AddWithValue("@aramaLike", $"%{temizArama}%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new IsEmriListeSatiri
                        {
                            Id = reader.GetInt32(0),
                            MusteriAdi = reader.GetString(1),
                            CihazTuru = reader.GetString(2),
                            MarkaModel = reader.GetString(3),
                            SeriNo = reader.GetString(4),
                            EkBilgi = reader.GetString(5),
                            PersonelAdi = reader.GetString(6),
                            ArizaAciklamasi = reader.GetString(7),
                            Durum = reader.GetString(8),
                            TeslimTarihi = reader.GetString(9),
                            TahminiUcret = Convert.ToDecimal(reader.GetDouble(10)),
                            YapilanIslem = reader.GetString(11)
                        });
                    }
                }
            }

            return liste;
        }

        public void IsEmriDurumGuncelle(int isEmriId, IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            string temizIslem = (yapilanIslem ?? string.Empty).Trim();

            using (var conn = BaglantiOlustur())
            {
                string mevcutDurumStr;
                using (var selectCmd = conn.CreateCommand())
                {
                    selectCmd.CommandText = "SELECT Durum FROM IsEmirleri WHERE Id = @id;";
                    selectCmd.Parameters.AddWithValue("@id", isEmriId);
                    object sonuc = selectCmd.ExecuteScalar();
                    if (sonuc == null)
                        throw new InvalidOperationException("Güncellenecek iş emri bulunamadı.");
                    mevcutDurumStr = sonuc.ToString();
                }

                IsEmriDurumu mevcutDurum = EnumYardimci.DurumCoz(mevcutDurumStr);

                // İş kuralı 1: Tamamlandı durumundaki iş emri Bekliyor durumuna alınamaz
                if (mevcutDurum == IsEmriDurumu.Tamamlandi && yeniDurum == IsEmriDurumu.Bekliyor)
                {
                    throw new InvalidOperationException("Tamamlandı durumundaki bir iş emri tekrar 'Bekliyor' durumuna alınamaz.");
                }

                // İş kuralı 2: Tamamlandı durumunda Yapılan İşlem boş olamaz
                if (yeniDurum == IsEmriDurumu.Tamamlandi && string.IsNullOrWhiteSpace(temizIslem))
                {
                    throw new ArgumentException("İş emri tamamlandığında 'Yapılan İşlem' alanı boş bırakılamaz.");
                }

                using (var updateCmd = conn.CreateCommand())
                {
                    updateCmd.CommandText = @"
                        UPDATE IsEmirleri
                        SET Durum = @durum, YapilanIslem = @yapilanIslem
                        WHERE Id = @id;";
                    updateCmd.Parameters.AddWithValue("@durum", EnumYardimci.DurumMetni(yeniDurum));
                    updateCmd.Parameters.AddWithValue("@yapilanIslem", temizIslem);
                    updateCmd.Parameters.AddWithValue("@id", isEmriId);
                    updateCmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Dashboard için durum bazlı iş emri sayılarını döndürür (+2).
        /// </summary>
        public Dictionary<string, int> DurumOzetleriniGetir()
        {
            var ozet = new Dictionary<string, int>
            {
                ["Toplam"] = 0,
                ["Bekliyor"] = 0,
                ["İnceleniyor"] = 0,
                ["Parça Bekliyor"] = 0,
                ["Tamamlandı"] = 0
            };

            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Durum, COUNT(*) FROM IsEmirleri GROUP BY Durum;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string durum = reader.GetString(0);
                        int adet = reader.GetInt32(1);
                        ozet["Toplam"] += adet;
                        if (ozet.ContainsKey(durum))
                            ozet[durum] = adet;
                    }
                }
            }

            return ozet;
        }

        /// <summary>
        /// Polimorfizm gösterimi için veritabanındaki cihazları List<Cihaz> olarak döndürür.
        /// Gerçek Bilgisayar ve Telefon alt sınıf nesneleri oluşturulur.
        /// </summary>
        public List<Cihaz> CihazNesneleriniGetir()
        {
            var cihazlar = new List<Cihaz>();

            using (var conn = BaglantiOlustur())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi FROM Cihazlar ORDER BY Id;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        int musteriId = reader.GetInt32(1);
                        string tur = reader.GetString(2);
                        string marka = reader.GetString(3);
                        string model = reader.GetString(4);
                        string seriNo = reader.GetString(5);
                        string ekBilgi = reader.GetString(6);

                        if (string.Equals(tur, "Telefon", StringComparison.OrdinalIgnoreCase))
                        {
                            string os = ekBilgi.Replace("İşletim Sistemi:", string.Empty).Trim();
                            if (string.IsNullOrWhiteSpace(os)) os = "Belirtilmedi";
                            cihazlar.Add(new Telefon(id, musteriId, marka, model, seriNo, os));
                        }
                        else
                        {
                            string ram = ekBilgi;
                            string islemci = string.Empty;
                            if (ekBilgi.Contains("|"))
                            {
                                var parcalar = ekBilgi.Split('|');
                                ram = parcalar[0].Replace("RAM:", string.Empty).Trim();
                                islemci = parcalar[1].Replace("İşlemci:", string.Empty).Trim();
                            }
                            else
                            {
                                ram = ekBilgi.Replace("RAM:", string.Empty).Trim();
                            }
                            if (string.IsNullOrWhiteSpace(ram)) ram = "Belirtilmedi";
                            cihazlar.Add(new Bilgisayar(id, musteriId, marka, model, seriNo, ram, islemci));
                        }
                    }
                }
            }

            return cihazlar;
        }
    }
}
