# C# WinForms OOP Ödevi — İşaretlenmiş TODO Listesi

## 3. TODO - Aşama 1: Proje ve Sınıf Tasarımı
- [x] Windows Forms App projesini oluştur ve proje adını `TeknikServisTakip` olarak belirle.
- [x] `Models` klasörü oluştur; `Kisi`, `Musteri`, `Personel`, `Cihaz`, `Bilgisayar`, `Telefon` ve `IsEmri` sınıflarını ayrı `.cs` dosyalarında oluştur.
- [x] `Kisi` sınıfında en az iki private alan kullan (`_id`, `_adSoyad`, `_telefon`) ve property üzerinden erişim sağla.
- [x] Telefon bilgisinin boş veya anlamsız değer almasını engelleyen bir `set` kontrolü yaz (`Kisi.Telefon`).
- [x] `Cihaz` sınıfında `SeriNo` değerini dışarıdan doğrudan değiştirilemeyecek biçimde tasarla (`private set`).
- [x] En az iki farklı constructor yaz: parametresiz ve parametreli constructor (`Kisi`, `Cihaz`, `Musteri`, `Personel`, `Bilgisayar`, `Telefon`, `IsEmri`).
- [x] Türetilmiş sınıflarda `base(...)` kullanarak temel sınıf constructor’ını çağır (`Musteri`, `Personel`, `Bilgisayar`, `Telefon`).
- [x] En az bir sınıfta nesnenin oluşturulduğunu gözlemlemek için constructor içinde `Debug.WriteLine` çıktı üret (`Kisi`, `Cihaz`).
- [x] Destructor/finalizer (`~Kisi`) kavramını göstermek amacıyla yalnızca eğitim amaçlı bir örnek ekle; finalizer’ın ne zaman çalışacağının garanti edilmediğini kod yorumunda belirt.
- [x] `Kisi -> Musteri/Personel` ve `Cihaz -> Bilgisayar/Telefon` kalıtım ilişkilerini kur.

## 4. TODO - Aşama 2: Veritabanı
- [x] `Musteriler` tablosu: `Id, AdSoyad, Telefon, Eposta, Adres`.
- [x] `Personeller` tablosu: `Id, AdSoyad, Telefon, PersonelNo, Uzmanlik`.
- [x] `Cihazlar` tablosu: `Id, MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi`.
- [x] `IsEmirleri` tablosu: `Id, CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem`.
- [x] Primary key alanlarını tanımla ve en az iki foreign key ilişkisi kur (3 FK tanımlandı: `MusteriId`, `CihazId`, `PersonelId`).
- [x] Veritabanı bağlantı kodunu ayrı bir `Veritabani` sınıfında topla (`DataAccess/Veritabani.cs`).
- [x] Parametreli SQL sorguları kullan; string birleştirme ile kullanıcı girdisi ekleme.
- [x] En az `INSERT`, `SELECT` ve `UPDATE` işlemlerini gerçekleştir.
- [x] Veritabanı işlemlerinde hata oluştuğunda kullanıcıya anlaşılır mesaj göster (`MessageBox`).

## 5. TODO - Aşama 3: WinForms Arayüzü
- [x] `FrmMusteri`: müşteri ekleme ve `DataGridView` üzerinde listeleme (+ güncelleme).
- [x] `FrmIsEmri`: ComboBox ile müşteri/personel seçimi; cihaz türüne göre `Bilgisayar` veya `Telefon` nesnesi oluşturma.
- [x] `FrmIsEmri`: arıza açıklaması, marka, model, seri no, durum ve tahmini ücret alanları.
- [x] `FrmTakip`: tüm iş emirlerini `DataGridView` üzerinde gösterme.
- [x] `DataGridView` satırından seçilen iş emrinin durumunu `Güncelle` butonuyla değiştirme.
- [x] Durum için `Bekliyor`, `İnceleniyor`, `Parça Bekliyor`, `Tamamlandı` seçeneklerini kullan.
- [x] Hatalı sayısal girişlerde uygulamanın çökmesini engelle (`decimal.TryParse`).
- [x] Form kontrollerine `txtAdSoyad`, `btnKaydet` gibi anlamlı isimler ver.
- [x] Başarılı kayıt/güncelleme sonrasında form alanlarını temizle ve listeyi yenile.

## 6. TODO - Aşama 4: OOP Özelliklerini Kanıtlama
- [x] Kapsülleme: `private` alan + `public` property ile erişim (5'ten fazla private alan).
- [x] Veri gizleme: `Cihaz.SeriNo` `private set` ve `IsEmri.Durum` `private set`.
- [x] Property doğrulaması: ücret negatif olamaz, ad boş olamaz, telefon anlamsız olamaz, seri no en az 5 karakter, arıza açıklaması en az 10 karakter, RAM/İşletim Sistemi zorunlu.
- [x] Constructor overloading: aynı sınıfta en az iki constructor.
- [x] Constructor chaining: `this(...)` (`Personel`) ve `base(...)` (`Musteri`, `Personel`, `Bilgisayar`, `Telefon`).
- [x] Kalıtım: iki ayrı kalıtım ağacı (`Kisi`, `Cihaz`).
- [x] `override`: temel sınıflarda `virtual BilgiGetir()` ve alt sınıflarda `override`.
- [x] Polimorfizm bonusu: `List<Cihaz>` içinde `Bilgisayar` ve `Telefon` nesnelerini tutup `BilgiGetir()` çağırma (`FrmTakip -> Polimorfizm Testi`).
- [x] Finalizer: yalnızca kavramsal gösterim ve açıklayıcı yorum (`~Kisi`).
- [x] Veritabanı kaynağı: `using` bloğu ile güvenli biçimde kapatma.

## 7. Zorlaştırıcı İş Kuralları
- [x] Aynı `SeriNo` ile ikinci cihaz kaydı yapılamaz (kod + SQLite `UNIQUE`).
- [x] `Tamamlandı` durumundaki bir iş emri tekrar `Bekliyor` durumuna alınamaz.
- [x] Tahmini ücret `0`’dan küçük olamaz (kod + SQLite `CHECK`).
- [x] İş emri oluşturulabilmesi için müşteri, cihaz ve personel seçilmiş olmalıdır.
- [x] Telefon nesnesinde işletim sistemi; Bilgisayar nesnesinde RAM bilgisi zorunludur.
- [x] Arıza açıklaması en az 10 karakter olmalıdır.
- [x] İş emri tamamlandığında `Yapılan İşlem` alanı boş bırakılamaz.
- [x] Liste ekranında Durum filtresi bulunur.
- [x] Arama kutusu ile müşteri adı veya seri numarasına göre filtreleme (+2).
- [x] İş emri toplamlarını durumlara göre gösteren mini dashboard (+2).
- [x] Interface kullanımı: `IBakimYapilabilir` (+2).
- [x] Enum kullanımı: `CihazTuru` ve `IsEmriDurumu` (+2).
- [x] Katmanlı yapı: `Models`, `DataAccess`, `Forms` (+2).

## 8. Teslimde İstenen Dosyalar
- [x] Visual Studio proje klasörünün tamamı (`.sln` / `.csproj` ve kaynak kodlar) — `TeknikServisTakip.zip` içinde.
- [x] Veritabanı dosyası ve SQL oluşturma scripti — `Database/TeknikServis.db` ve `Database/schema.sql`.
- [x] Kısa `README.txt`.
- [x] Bu TODO sayfasının işaretlenmiş hali (`TODO_Isaretli.md`).
- [ ] Uygulamanın en az 3 ekran görüntüsü ve ekran kayıt videosu *(Windows/Visual Studio ortamında çalıştırdıktan sonra sizin tarafınızdan eklenecek)*.
