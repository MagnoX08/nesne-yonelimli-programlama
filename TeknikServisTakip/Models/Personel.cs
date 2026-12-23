using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Kisi sınıfından türetilen Personel sınıfı.
    /// Hem this(...) hem de base(...) constructor zinciri içerir.
    /// </summary>
    public class Personel : Kisi
    {
        private string _personelNo = string.Empty;
        private string _uzmanlik = string.Empty;

        public string PersonelNo
        {
            get { return _personelNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Personel numarası boş olamaz.");
                _personelNo = value.Trim();
            }
        }

        public string Uzmanlik
        {
            get { return _uzmanlik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Uzmanlık alanı boş olamaz.");
                _uzmanlik = value.Trim();
            }
        }

        public Personel() : base()
        {
        }

        // this(...) ile aynı sınıftaki diğer constructor'a zincirleme
        public Personel(string adSoyad, string telefon, string personelNo, string uzmanlik)
            : this(0, adSoyad, telefon, personelNo, uzmanlik)
        {
        }

        // base(...) ile Kisi constructor'ına zincirleme
        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public override string BilgiGetir()
        {
            return $"[Personel #{PersonelNo}] {base.BilgiGetir()} | Uzmanlık: {Uzmanlik}";
        }

        public override string ToString()
        {
            return $"{AdSoyad} - {Uzmanlik}";
        }
    }
}
