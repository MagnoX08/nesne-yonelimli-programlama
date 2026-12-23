using System;

namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Servise bırakılan cihazların türünü temsil eder (+2 Enum kullanımı).
    /// </summary>
    public enum CihazTuru
    {
        Bilgisayar = 0,
        Telefon = 1
    }

    /// <summary>
    /// İş emri yaşam döngüsü durumlarını temsil eder (+2 Enum kullanımı).
    /// </summary>
    public enum IsEmriDurumu
    {
        Bekliyor = 0,
        Inceleniyor = 1,
        ParcaBekliyor = 2,
        Tamamlandi = 3
    }

    /// <summary>
    /// Enum değerlerini Türkçe arayüz metnine ve veritabanı değerine dönüştüren yardımcı sınıf.
    /// </summary>
    public static class EnumYardimci
    {
        public static string DurumMetni(IsEmriDurumu durum)
        {
            return durum switch
            {
                IsEmriDurumu.Bekliyor => "Bekliyor",
                IsEmriDurumu.Inceleniyor => "İnceleniyor",
                IsEmriDurumu.ParcaBekliyor => "Parça Bekliyor",
                IsEmriDurumu.Tamamlandi => "Tamamlandı",
                _ => "Bekliyor"
            };
        }

        public static IsEmriDurumu DurumCoz(string metin)
        {
            return (metin ?? string.Empty).Trim() switch
            {
                "İnceleniyor" => IsEmriDurumu.Inceleniyor,
                "Inceleniyor" => IsEmriDurumu.Inceleniyor,
                "Parça Bekliyor" => IsEmriDurumu.ParcaBekliyor,
                "ParcaBekliyor" => IsEmriDurumu.ParcaBekliyor,
                "Tamamlandı" => IsEmriDurumu.Tamamlandi,
                "Tamamlandi" => IsEmriDurumu.Tamamlandi,
                _ => IsEmriDurumu.Bekliyor
            };
        }

        public static string CihazTuruMetni(CihazTuru tur)
        {
            return tur == CihazTuru.Bilgisayar ? "Bilgisayar" : "Telefon";
        }

        public static CihazTuru CihazTuruCoz(string metin)
        {
            return string.Equals((metin ?? string.Empty).Trim(), "Telefon", StringComparison.OrdinalIgnoreCase)
                ? CihazTuru.Telefon
                : CihazTuru.Bilgisayar;
        }
    }
}
