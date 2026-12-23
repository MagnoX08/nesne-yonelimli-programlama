using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>
    /// Cihaz ve İş Emri oluşturma ekranı.
    /// Seçilen cihaz türüne göre Bilgisayar veya Telefon nesnesi üretir.
    /// </summary>
    public class FrmIsEmri : Form
    {
        private readonly Veritabani _db;

        private ComboBox cmbMusteri;
        private ComboBox cmbPersonel;
        private ComboBox cmbCihazTuru;
        private ComboBox cmbDurum;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtSeriNo;
        private TextBox txtRam;
        private TextBox txtIslemci;
        private TextBox txtIsletimSistemi;
        private TextBox txtTahminiUcret;
        private DateTimePicker dtpTeslimTarihi;
        private TextBox txtArizaAciklamasi;
        private TextBox txtYapilanIslem;
        private Panel pnlBilgisayar;
        private Panel pnlTelefon;
        private Button btnKaydet;
        private Button btnTemizle;

        public FrmIsEmri(Veritabani db)
        {
            _db = db;
            ArayuzuOlustur();
            ComboBoxlariDoldur();
            CihazTuruPaneliniGuncelle();
        }

        private void ArayuzuOlustur()
        {
            Text = "Cihaz ve İş Emri Oluştur";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 580);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            var grpSecim = new GroupBox
            {
                Text = "Müşteri, Personel ve Cihaz Türü",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 14),
                Size = new Size(728, 128),
                BackColor = Color.White
            };

            var lblMusteri = new Label { Text = "Müşteri:", Location = new Point(20, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbMusteri = new ComboBox { Location = new Point(130, 30), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };

            var lblPersonel = new Label { Text = "Sorumlu Personel:", Location = new Point(390, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbPersonel = new ComboBox { Location = new Point(515, 30), Size = new Size(190, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };

            var lblTur = new Label { Text = "Cihaz Türü:", Location = new Point(20, 78), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbCihazTuru = new ComboBox { Location = new Point(130, 74), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbCihazTuru.Items.AddRange(new object[] { "Bilgisayar", "Telefon" });
            cmbCihazTuru.SelectedIndex = 0;
            cmbCihazTuru.SelectedIndexChanged += (s, e) => CihazTuruPaneliniGuncelle();

            var lblDurum = new Label { Text = "Başlangıç Durumu:", Location = new Point(390, 78), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbDurum = new ComboBox { Location = new Point(515, 74), Size = new Size(190, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbDurum.Items.AddRange(new object[] { "Bekliyor", "İnceleniyor", "Parça Bekliyor", "Tamamlandı" });
            cmbDurum.SelectedIndex = 0;

            grpSecim.Controls.AddRange(new Control[] { lblMusteri, cmbMusteri, lblPersonel, cmbPersonel, lblTur, cmbCihazTuru, lblDurum, cmbDurum });
            Controls.Add(grpSecim);

            var grpCihaz = new GroupBox
            {
                Text = "Cihaz Bilgileri",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 154),
                Size = new Size(728, 162),
                BackColor = Color.White
            };

            var lblMarka = new Label { Text = "Marka:", Location = new Point(20, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtMarka = new TextBox { Location = new Point(130, 30), Size = new Size(210, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblModel = new Label { Text = "Model:", Location = new Point(370, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtModel = new TextBox { Location = new Point(445, 30), Size = new Size(260, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblSeriNo = new Label { Text = "Seri No (Tekil):", Location = new Point(20, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtSeriNo = new TextBox { Location = new Point(130, 70), Size = new Size(210, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblTeslim = new Label { Text = "Teslim Tarihi:", Location = new Point(370, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            dtpTeslimTarihi = new DateTimePicker { Location = new Point(470, 70), Size = new Size(235, 26), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9.5f) };

            // Bilgisayar özel alanları (RAM zorunlu)
            pnlBilgisayar = new Panel { Location = new Point(16, 108), Size = new Size(696, 44) };
            var lblRam = new Label { Text = "RAM (Zorunlu):", Location = new Point(4, 10), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtRam = new TextBox { Location = new Point(114, 6), Size = new Size(210, 26), Font = new Font("Segoe UI", 9.5f) };
            var lblCpu = new Label { Text = "İşlemci:", Location = new Point(354, 10), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtIslemci = new TextBox { Location = new Point(429, 6), Size = new Size(260, 26), Font = new Font("Segoe UI", 9.5f) };
            pnlBilgisayar.Controls.AddRange(new Control[] { lblRam, txtRam, lblCpu, txtIslemci });

            // Telefon özel alanı (İşletim Sistemi zorunlu)
            pnlTelefon = new Panel { Location = new Point(16, 108), Size = new Size(696, 44) };
            var lblOs = new Label { Text = "İşletim Sistemi *:", Location = new Point(4, 10), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtIsletimSistemi = new TextBox { Location = new Point(130, 6), Size = new Size(340, 26), Font = new Font("Segoe UI", 9.5f) };
            pnlTelefon.Controls.AddRange(new Control[] { lblOs, txtIsletimSistemi });

            grpCihaz.Controls.AddRange(new Control[] { lblMarka, txtMarka, lblModel, txtModel, lblSeriNo, txtSeriNo, lblTeslim, dtpTeslimTarihi, pnlBilgisayar, pnlTelefon });
            Controls.Add(grpCihaz);

            var grpIsEmri = new GroupBox
            {
                Text = "Arıza ve Ücret Bilgileri",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 328),
                Size = new Size(728, 178),
                BackColor = Color.White
            };

            var lblAriza = new Label { Text = "Arıza Açıklaması\n(en az 10 karakter):", Location = new Point(20, 34), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtArizaAciklamasi = new TextBox { Location = new Point(150, 30), Size = new Size(555, 52), Multiline = true, Font = new Font("Segoe UI", 9.5f) };

            var lblIslem = new Label { Text = "Yapılan İşlem\n(Tamamlandı için zorunlu):", Location = new Point(20, 96), AutoSize = true, Font = new Font("Segoe UI", 9f) };
            txtYapilanIslem = new TextBox { Location = new Point(175, 92), Size = new Size(320, 44), Multiline = true, Font = new Font("Segoe UI", 9.5f) };

            var lblUcret = new Label { Text = "Tahmini Ücret (TL):", Location = new Point(512, 92), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtTahminiUcret = new TextBox { Location = new Point(512, 114), Size = new Size(193, 26), Font = new Font("Segoe UI", 9.5f), Text = "0" };

            grpIsEmri.Controls.AddRange(new Control[] { lblAriza, txtArizaAciklamasi, lblIslem, txtYapilanIslem, lblUcret, txtTahminiUcret });
            Controls.Add(grpIsEmri);

            btnKaydet = new Button
            {
                Text = "İş Emrini Kaydet",
                Location = new Point(220, 522),
                Size = new Size(180, 40),
                BackColor = Color.FromArgb(16, 130, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            btnTemizle = new Button
            {
                Text = "Formu Temizle",
                Location = new Point(416, 522),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => AlanlariTemizle();

            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
        }

        private void ComboBoxlariDoldur()
        {
            try
            {
                cmbMusteri.DataSource = _db.MusterileriGetir();
                cmbPersonel.DataSource = _db.PersonelleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteri/Personel listesi yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CihazTuruPaneliniGuncelle()
        {
            bool bilgisayarMi = cmbCihazTuru.SelectedItem?.ToString() == "Bilgisayar";
            pnlBilgisayar.Visible = bilgisayarMi;
            pnlTelefon.Visible = !bilgisayarMi;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedItem is not Musteri seciliMusteri)
            {
                MessageBox.Show("Lütfen bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPersonel.SelectedItem is not Personel seciliPersonel)
            {
                MessageBox.Show("Lütfen sorumlu personel seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ucretMetni = txtTahminiUcret.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(ucretMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tahminiUcret))
            {
                MessageBox.Show("Tahmini ücret alanına geçerli bir sayı giriniz (ör. 1250 veya 450.50).", "Geçersiz Sayı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTahminiUcret.Focus();
                return;
            }

            try
            {
                // Cihaz türüne göre gerçek alt sınıf nesnesi oluşturulur (Bilgisayar veya Telefon)
                Cihaz cihaz;
                if (cmbCihazTuru.SelectedItem?.ToString() == "Bilgisayar")
                {
                    cihaz = new Bilgisayar(0, seciliMusteri.Id, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtRam.Text, txtIslemci.Text);
                }
                else
                {
                    cihaz = new Telefon(0, seciliMusteri.Id, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);
                }

                IsEmriDurumu durum = EnumYardimci.DurumCoz(cmbDurum.SelectedItem?.ToString());

                var isEmri = new IsEmri(
                    0,
                    seciliMusteri,
                    cihaz,
                    seciliPersonel,
                    txtArizaAciklamasi.Text,
                    durum,
                    dtpTeslimTarihi.Value.Date,
                    tahminiUcret,
                    txtYapilanIslem.Text
                );

                _db.CihazVeIsEmriEkle(cihaz, isEmri);

                MessageBox.Show(
                    $"İş emri başarıyla oluşturuldu!\n\n{cihaz.BakimRaporuOlustur()}",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                AlanlariTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İş Kuralı / Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtSeriNo.Clear();
            txtRam.Clear();
            txtIslemci.Clear();
            txtIsletimSistemi.Clear();
            txtArizaAciklamasi.Clear();
            txtYapilanIslem.Clear();
            txtTahminiUcret.Text = "0";
            cmbDurum.SelectedIndex = 0;
            dtpTeslimTarihi.Value = DateTime.Now;
            txtMarka.Focus();
        }
    }
}
