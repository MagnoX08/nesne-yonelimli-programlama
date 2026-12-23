using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Cihaz sınıfından türetilen Bilgisayar sınıfı. RAM bilgisi zorunludur.
    /// </summary>
    public class Bilgisayar : Cihaz
    {
        private string _ram = string.Empty;
        private string _islemci = string.Empty;

        public string Ram
        {
            get { return _ram; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Bilgisayar için RAM bilgisi zorunludur (ör. 16 GB DDR4).");
                _ram = value.Trim();
            }
        }

        public string Islemci
        {
            get { return _islemci; }
            set
            {
                _islemci = (value ?? string.Empty).Trim();
            }
        }

        public override decimal TahminiBakimSuresiSaat => 2.5m;

        public Bilgisayar() : base()
        {
            Tur = CihazTuru.Bilgisayar;
        }

        public Bilgisayar(int id, int musteriId, string marka, string model, string seriNo, string ram, string islemci)
            : base(id, musteriId, marka, model, seriNo, CihazTuru.Bilgisayar)
        {
            Ram = ram;
            Islemci = islemci;
        }

        public override string EkBilgiOzet()
        {
            return string.IsNullOrWhiteSpace(Islemci)
                ? $"RAM: {Ram}"
                : $"RAM: {Ram} | İşlemci: {Islemci}";
        }

        public override string BilgiGetir()
        {
            return $"[Bilgisayar] {Marka} {Model} | SeriNo: {SeriNo} | {EkBilgiOzet()}";
        }

        public override string BakimRaporuOlustur()
        {
            return $"{BilgiGetir()} | Termal macun, fan temizliği ve RAM/CPU testi önerilir. Tahmini süre: {TahminiBakimSuresiSaat:0.#} saat.";
        }
    }
}
