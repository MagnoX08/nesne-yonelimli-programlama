using System;
using System.Drawing;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;

namespace TeknikServisTakip.Forms
{
    /// <summary>
    /// Uygulamanın ana menü ekranı. Üç temel ekrana yönlendirme ve canlı özet sunar.
    /// </summary>
    public class FrmAnaMenu : Form
    {
        private readonly Veritabani _db;
        private Label lblOzet;
        private Button btnMusteriYonetimi;
        private Button btnYeniIsEmri;
        private Button btnIsEmriTakip;

        public FrmAnaMenu(Veritabani db)
        {
            _db = db;
            ArayuzuOlustur();
            OzetiYenile();
        }

        private void ArayuzuOlustur()
        {
            Text = "Akıllı Teknik Servis ve İş Emri Takip Sistemi";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(760, 440);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.FromArgb(24, 52, 92)
            };

            var lblBaslik = new Label
            {
                Text = "Akıllı Teknik Servis ve İş Emri Takip Sistemi",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(28, 22),
                AutoSize = true
            };

            var lblAlt = new Label
            {
                Text = "C# WinForms • OOP (Kapsülleme, Kalıtım, Polimorfizm, Interface, Enum) • SQLite",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(205, 220, 240),
                Location = new Point(30, 56),
                AutoSize = true
            };

            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Controls.Add(lblAlt);
            Controls.Add(pnlHeader);

            lblOzet = new Label
            {
                Location = new Point(30, 120),
                Size = new Size(700, 48),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 45, 65),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lblOzet);

            btnMusteriYonetimi = ButonOlustur("1. Müşteri Yönetimi", "Müşteri ekle, güncelle ve listele", new Point(30, 195), Color.FromArgb(37, 99, 235));
            btnMusteriYonetimi.Click += (s, e) =>
            {
                using (var frm = new FrmMusteri(_db))
                    frm.ShowDialog(this);
                OzetiYenile();
            };

            btnYeniIsEmri = ButonOlustur("2. Cihaz / İş Emri Oluştur", "Bilgisayar veya telefon kaydı ve iş emri açma", new Point(270, 195), Color.FromArgb(16, 130, 95));
            btnYeniIsEmri.Click += (s, e) =>
            {
                using (var frm = new FrmIsEmri(_db))
                    frm.ShowDialog(this);
                OzetiYenile();
            };

            btnIsEmriTakip = ButonOlustur("3. İş Emri Takip / Listeleme", "Filtrele, ara, durum güncelle ve dashboard", new Point(510, 195), Color.FromArgb(99, 72, 180));
            btnIsEmriTakip.Click += (s, e) =>
            {
                using (var frm = new FrmTakip(_db))
                    frm.ShowDialog(this);
                OzetiYenile();
            };

            Controls.Add(btnMusteriYonetimi);
            Controls.Add(btnYeniIsEmri);
            Controls.Add(btnIsEmriTakip);

            var lblFooter = new Label
            {
                Text = $"Veritabanı: {System.IO.Path.GetFileName(_db.DbDosyaYolu)} ({_db.DbDosyaYolu})",
                Font = new Font("Segoe UI", 8.0f, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 115, 135),
                Location = new Point(30, 392),
                Size = new Size(700, 36),
                AutoEllipsis = true
            };
            Controls.Add(lblFooter);
        }

        private Button ButonOlustur(string baslik, string aciklama, Point konum, Color renk)
        {
            var btn = new Button
            {
                Text = $"{baslik}\n\n{aciklama}",
                Location = konum,
                Size = new Size(220, 165),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void OzetiYenile()
        {
            try
            {
                var ozet = _db.DurumOzetleriniGetir();
                lblOzet.Text =
                    $"Toplam: {ozet["Toplam"]}   |   " +
                    $"Bekliyor: {ozet["Bekliyor"]}   |   " +
                    $"İnceleniyor: {ozet["İnceleniyor"]}   |   " +
                    $"Parça Bekliyor: {ozet["Parça Bekliyor"]}   |   " +
                    $"Tamamlandı: {ozet["Tamamlandı"]}";
            }
            catch (Exception ex)
            {
                lblOzet.Text = "Özet yüklenemedi.";
                MessageBox.Show($"Veritabanı özeti okunurken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
