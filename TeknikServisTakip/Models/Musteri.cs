using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Kisi sınıfından türetilen Müşteri sınıfı.
    /// </summary>
    public class Musteri : Kisi
    {
        private string _eposta = string.Empty;
        private string _adres = string.Empty;

        public string Eposta
        {
            get { return _eposta; }
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(temiz) && (!temiz.Contains("@") || !temiz.Contains(".")))
                    throw new ArgumentException("E-posta adresi geçerli bir formatta olmalıdır (ör. ad@alan.com).");
                _eposta = temiz;
            }
        }

        public string Adres
        {
            get { return _adres; }
            set
            {
                _adres = (value ?? string.Empty).Trim();
            }
        }

        public Musteri() : base()
        {
        }

        // Constructor chaining: base(...) ile temel sınıf constructor'ı çağrılır
        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = adres;
        }

        public override string BilgiGetir()
        {
            return $"[Müşteri] {base.BilgiGetir()} | E-posta: {Eposta} | Adres: {Adres}";
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({Telefon})";
        }
    }
}
