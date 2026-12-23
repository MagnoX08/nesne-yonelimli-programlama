using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Cihaz sınıfından türetilen Telefon sınıfı. İşletim sistemi bilgisi zorunludur.
    /// </summary>
    public class Telefon : Cihaz
    {
        private string _isletimSistemi = string.Empty;

        public string IsletimSistemi
        {
            get { return _isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon için İşletim Sistemi bilgisi zorunludur (ör. Android 14 / iOS 18).");
                _isletimSistemi = value.Trim();
            }
        }

        public override decimal TahminiBakimSuresiSaat => 1.5m;

        public Telefon() : base()
        {
            Tur = CihazTuru.Telefon;
        }

        public Telefon(int id, int musteriId, string marka, string model, string seriNo, string isletimSistemi)
            : base(id, musteriId, marka, model, seriNo, CihazTuru.Telefon)
        {
            IsletimSistemi = isletimSistemi;
        }

        public override string EkBilgiOzet()
        {
            return $"İşletim Sistemi: {IsletimSistemi}";
        }

        public override string BilgiGetir()
        {
            return $"[Telefon] {Marka} {Model} | SeriNo: {SeriNo} | {EkBilgiOzet()}";
        }

        public override string BakimRaporuOlustur()
        {
            return $"{BilgiGetir()} | Batarya sağlığı, ekran/dokunmatik ve yazılım kontrolü önerilir. Tahmini süre: {TahminiBakimSuresiSaat:0.#} saat.";
        }
    }
}
