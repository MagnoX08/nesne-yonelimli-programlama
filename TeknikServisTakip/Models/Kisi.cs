using System;
using System.Diagnostics;
using System.Linq;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Müşteri ve Personel sınıflarının türetildiği temel sınıf.
    /// Kapsülleme, veri gizleme, doğrulama, constructor overloading ve eğitim amaçlı finalizer içerir.
    /// </summary>
    public class Kisi
    {
        // Private alanlar (veri gizleme / encapsulation)
        private int _id;
        private string _adSoyad = "Tanımsız";
        private string _telefon = "0000000000";

        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Id), "Id negatif olamaz.");
                _id = value;
            }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Ad Soyad boş olamaz ve en az 3 karakter olmalıdır.");
                _adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get { return _telefon; }
            set
            {
                string ham = (value ?? string.Empty).Trim();
                string sadeceRakam = new string(ham.Where(char.IsDigit).ToArray());

                if (string.IsNullOrWhiteSpace(ham) || sadeceRakam.Length < 10 || sadeceRakam.Length > 15)
                {
                    throw new ArgumentException("Telefon numarası boş olamaz ve 10-15 rakam içermelidir (ör. 0532 123 45 67).");
                }

                // Tüm rakamlar aynı ise (ör. 0000000000 veya 1111111111) anlamsız kabul et
                if (sadeceRakam.Distinct().Count() == 1)
                {
                    throw new ArgumentException("Lütfen geçerli bir telefon numarası giriniz.");
                }

                _telefon = ham;
            }
        }

        // Parametresiz constructor (overloading)
        public Kisi()
        {
            Debug.WriteLine("[Kisi] Parametresiz constructor çalıştı.");
        }

        // Parametreli constructor (overloading)
        public Kisi(int id, string adSoyad, string telefon)
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
            Debug.WriteLine($"[Kisi] Nesne oluşturuldu: {AdSoyad} (Id={Id})");
        }

        // Eğitim amaçlı destructor / finalizer:
        // NOT: C# dilinde finalizer (~Kisi) Garbage Collector (GC) tarafından çalıştırılır;
        // ne zaman çalışacağı garanti edilmez. Veritabanı bağlantısı gibi IDisposable kaynaklar
        // finalizer ile değil, mutlaka using/Dispose bloğu ile kapatılmalıdır.
        ~Kisi()
        {
            Debug.WriteLine($"[Kisi] Finalizer çalıştı: {_adSoyad}");
        }

        public virtual string BilgiGetir()
        {
            return $"Ad Soyad: {AdSoyad} | Telefon: {Telefon}";
        }

        public override string ToString()
        {
            return AdSoyad;
        }
    }
}
