using System;
using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Bilgisayar ve Telefon sınıflarının türetildiği temel Cihaz sınıfı.
    /// SeriNo dışarıdan doğrudan değiştirilemez (private set).
    /// </summary>
    public class Cihaz : IBakimYapilabilir
    {
        private int _id;
        private string _marka = string.Empty;
        private string _model = string.Empty;
        private string _seriNo = string.Empty;

        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Id), "Cihaz Id negatif olamaz.");
                _id = value;
            }
        }

        public int MusteriId { get; set; }

        public CihazTuru Tur { get; protected set; } = CihazTuru.Bilgisayar;

        public string Marka
        {
            get { return _marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Cihaz markası boş olamaz.");
                _marka = value.Trim();
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Cihaz modeli boş olamaz.");
                _model = value.Trim();
            }
        }

        // Veri gizleme: SeriNo dışarıdan doğrudan değiştirilemez (private set)
        public string SeriNo
        {
            get { return _seriNo; }
            private set
            {
                string temiz = (value ?? string.Empty).Trim().ToUpperInvariant();
                if (temiz.Length < 5)
                    throw new ArgumentException("Seri numarası en az 5 karakter olmalıdır.");
                _seriNo = temiz;
            }
        }

        public virtual decimal TahminiBakimSuresiSaat => 1.0m;

        public Cihaz()
        {
            _seriNo = "BELIRSIZ";
            Debug.WriteLine("[Cihaz] Parametresiz constructor çalıştı.");
        }

        public Cihaz(int id, int musteriId, string marka, string model, string seriNo, CihazTuru tur)
        {
            Id = id;
            MusteriId = musteriId;
            Marka = marka;
            Model = model;
            SeriNo = seriNo;
            Tur = tur;
            Debug.WriteLine($"[Cihaz] Nesne oluşturuldu: {Marka} {Model} (SeriNo={SeriNo})");
        }

        public virtual string EkBilgiOzet()
        {
            return string.Empty;
        }

        public virtual string BilgiGetir()
        {
            return $"{EnumYardimci.CihazTuruMetni(Tur)}: {Marka} {Model} (Seri No: {SeriNo})";
        }

        public virtual string BakimRaporuOlustur()
        {
            return $"{BilgiGetir()} | Standart donanım/yazılım kontrolü. Tahmini süre: {TahminiBakimSuresiSaat:0.#} saat.";
        }
    }
}
