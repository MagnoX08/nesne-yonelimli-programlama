AKILLI TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ
=============================================

1. PROJE YAPISI (Katmanlı Mimari)
---------------------------------
- Models/
  - Enums.cs              : CihazTuru ve IsEmriDurumu enum tanımları + Türkçe dönüşüm yardımcıları
  - IBakimYapilabilir.cs  : Bakım raporu ve tahmini süre arayüzü (Interface)
  - Kisi.cs               : Temel sınıf (private alanlar, AdSoyad/Telefon doğrulama, constructor overloading, eğitim amaçlı ~Kisi finalizer, virtual BilgiGetir)
  - Musteri.cs            : Kisi'den türetilmiştir (Eposta, Adres, base(...), override BilgiGetir)
  - Personel.cs           : Kisi'den türetilmiştir (PersonelNo, Uzmanlik, this(...) ve base(...) constructor zinciri, override BilgiGetir)
  - Cihaz.cs              : Temel sınıf, IBakimYapilabilir uygular (SeriNo private set, Marka/Model doğrulama, Debug.WriteLine, virtual BilgiGetir)
  - Bilgisayar.cs         : Cihaz'dan türetilmiştir (Ram zorunlu, Islemci, base(...), override BilgiGetir ve BakimRaporuOlustur)
  - Telefon.cs            : Cihaz'dan türetilmiştir (IsletimSistemi zorunlu, base(...), override BilgiGetir ve BakimRaporuOlustur)
  - IsEmri.cs             : Musteri, Cihaz ve Personel nesnelerini birlikte kullanan bağımsız sınıf; tüm iş kurallarını doğrular

- DataAccess/
  - Veritabani.cs         : Tüm SQLite işlemlerini tek merkezde toplar (using/Dispose, parametreli sorgular, transaction)

- Forms/
  - FrmAnaMenu.cs         : Ana menü ve canlı özet çubuğu
  - FrmMusteri.cs         : Müşteri ekleme, güncelleme ve DataGridView listeleme
  - FrmIsEmri.cs          : ComboBox ile müşteri/personel seçimi, cihaz türüne göre Bilgisayar/Telefon nesnesi oluşturma
  - FrmTakip.cs           : İş emri listeleme, durum filtresi, arama kutusu (müşteri/seri no), mini dashboard, durum güncelleme ve List<Cihaz> polimorfizm testi

- Database/
  - TeknikServis.db       : Hazır SQLite veritabanı (örnek kayıtlarla)
  - schema.sql            : Tablo oluşturma ve örnek veri scripti

2. KALITIM VE OOP İLİŞKİLERİ
----------------------------
- Kisi -> Musteri, Personel
- Cihaz -> Bilgisayar, Telefon
- Cihaz : IBakimYapilabilir
- IsEmri : Musteri + Cihaz + Personel + IsEmriDurumu (Composition)
- Polimorfizm: FrmTakip ekranındaki "Polimorfizm Testi" butonu List<Cihaz> içinde Bilgisayar ve Telefon nesnelerini birlikte tutup override BilgiGetir() ve BakimRaporuOlustur() metotlarını çağırır.

3. KULLANILAN VERİTABANI
------------------------
- SQLite (Microsoft.Data.Sqlite NuGet paketi v8.0.10)
- Tablolar: Musteriler, Personeller, Cihazlar, IsEmirleri
- İlişkiler:
  - 1 Müşteri -> N Cihaz (FOREIGN KEY MusteriId)
  - 1 Cihaz -> N İş Emri (FOREIGN KEY CihazId)
  - 1 Personel -> N İş Emri (FOREIGN KEY PersonelId)
- Ek kısıtlamalar: Cihazlar.SeriNo UNIQUE, IsEmirleri.TahminiUcret CHECK (>= 0)

4. UYGULAMANIN ÇALIŞTIRILMASI
-----------------------------
1. Visual Studio 2022 (veya üzeri) ile TeknikServisTakip.sln dosyasını açın.
2. NuGet paketlerinin geri yüklenmesini bekleyin (Microsoft.Data.Sqlite otomatik yüklenir; gerekirse: Araçlar > NuGet Paket Yöneticisi > Çözüm için NuGet Paketlerini Geri Yükle).
3. .NET 8 Desktop Development iş yükünün kurulu olduğundan emin olun.
4. F5 (Başlat) tuşuna basın.
5. Database/TeknikServis.db dosyası yoksa veya boşsa uygulama ilk açılışta otomatik olarak oluşturup örnek verileri ekler.

5. TESLİM ÖNCESİ ÖĞRENCİNİN TAMAMLAYACAĞI ADIMLAR
-------------------------------------------------
- Uygulamayı Windows'ta Visual Studio ile çalıştırıp en az 3 ekran görüntüsü (FrmMusteri, FrmIsEmri, FrmTakip) ve kısa bir ekran kayıt videosu ekleyin.
- Teslim sırasında kod parçalarını (ör. Kisi telefon kontrolü, Cihaz SeriNo private set, IsEmri durum geçiş kuralı, Veritabani parametreli sorgu) açıklayabilmeye hazır olun.
