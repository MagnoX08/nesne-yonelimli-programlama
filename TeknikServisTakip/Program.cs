using System;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                var db = new Veritabani();
                db.VeritabaniniHazirla();
                Application.Run(new FrmAnaMenu(db));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Uygulama başlatılırken beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Kritik Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
