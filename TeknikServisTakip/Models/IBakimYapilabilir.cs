namespace TeknikServisTakip.Models
{
    /// <summary>
    /// Bakım/onarım yapılabilir cihazların uygulayacağı arayüz (+2 Interface kullanımı).
    /// </summary>
    public interface IBakimYapilabilir
    {
        decimal TahminiBakimSuresiSaat { get; }
        string BakimRaporuOlustur();
    }
}
