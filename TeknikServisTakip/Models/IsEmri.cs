using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Müşteri, Cihaz ve Personel nesnelerini bir arada kullanan bağımsız İş Emri sınıfı (composition).
    /// Zorlaştırıcı iş kurallarının tamamı burada doğrulanır.
    /// </summary>
    public class IsEmri
    {
        private int _id;
        private string _arizaAciklamasi = string.Empty;
        private IsEmriDurumu _durum = IsEmriDurumu.Bekliyor;
        private decimal _tahminiUcret;
        private string _yapilanIslem = string.Empty;

        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Id), "İş emri Id negatif olamaz.");
                _id = value;
            }
        }

        public Musteri Musteri { get; set; }
        public Cihaz Cihaz { get; set; }
        public Personel Personel { get; set; }

        public DateTime TeslimTarihi { get; set; } = DateTime.Now;

        public string ArizaAciklamasi
        {
            get { return _arizaAciklamasi; }
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz.Length < 10)
                    throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
                _arizaAciklamasi = temiz;
            }
        }

        public IsEmriDurumu Durum
        {
            get { return _durum; }
            private set { _durum = value; }
        }

        public decimal TahminiUcret
        {
            get { return _tahminiUcret; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(TahminiUcret), "Tahmini ücret 0'dan küçük olamaz.");
                _tahminiUcret = value;
            }
        }

        public string YapilanIslem
        {
            get { return _yapilanIslem; }
            set { _yapilanIslem = (value ?? string.Empty).Trim(); }
        }

        public IsEmri()
        {
        }

        public IsEmri(
            int id,
            Musteri musteri,
            Cihaz cihaz,
            Personel personel,
            string arizaAciklamasi,
            IsEmriDurumu durum,
            DateTime teslimTarihi,
            decimal tahminiUcret,
            string yapilanIslem)
        {
            if (musteri == null)
                throw new ArgumentException("İş emri için müşteri seçilmelidir.");
            if (cihaz == null)
                throw new ArgumentException("İş emri için cihaz bilgisi oluşturulmalıdır.");
            if (personel == null)
                throw new ArgumentException("İş emri için sorumlu personel seçilmelidir.");

            Id = id;
            Musteri = musteri;
            Cihaz = cihaz;
            Personel = personel;
            ArizaAciklamasi = arizaAciklamasi;
            TeslimTarihi = teslimTarihi;
            TahminiUcret = tahminiUcret;
            YapilanIslem = yapilanIslem;

            // İlk durum ataması sırasında da Tamamlandı -> Yapılan İşlem kuralını uygula
            DurumGuncelle(durum, yapilanIslem);
        }

        /// <summary>
        /// İş kurallarına uygun biçimde durum günceller.
        /// 1) Tamamlandı durumundaki bir iş emri tekrar Bekliyor durumuna alınamaz.
        /// 2) Tamamlandı durumunda Yapılan İşlem boş bırakılamaz.
        /// </summary>
        public void DurumGuncelle(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            string temizIslem = (yapilanIslem ?? string.Empty).Trim();

            if (_durum == IsEmriDurumu.Tamamlandi && yeniDurum == IsEmriDurumu.Bekliyor)
            {
                throw new InvalidOperationException("Tamamlandı durumundaki bir iş emri tekrar 'Bekliyor' durumuna alınamaz.");
            }

            if (yeniDurum == IsEmriDurumu.Tamamlandi && string.IsNullOrWhiteSpace(temizIslem))
            {
                throw new ArgumentException("İş emri 'Tamamlandı' olarak işaretlenirken 'Yapılan İşlem' alanı boş bırakılamaz.");
            }

            _durum = yeniDurum;
            _yapilanIslem = temizIslem;
        }
    }

    /// <summary>
    /// DataGridView ekranında iş emri satırlarını göstermek için kullanılan görünüm modeli.
    /// </summary>
    public class IsEmriListeSatiri
    {
        public int Id { get; set; }
        public string MusteriAdi { get; set; }
        public string CihazTuru { get; set; }
        public string MarkaModel { get; set; }
        public string SeriNo { get; set; }
        public string EkBilgi { get; set; }
        public string PersonelAdi { get; set; }
        public string ArizaAciklamasi { get; set; }
        public string Durum { get; set; }
        public string TeslimTarihi { get; set; }
        public decimal TahminiUcret { get; set; }
        public string YapilanIslem { get; set; }
    }
}
