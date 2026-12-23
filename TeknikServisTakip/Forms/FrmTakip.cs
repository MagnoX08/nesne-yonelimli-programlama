using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>
    /// İş emri takip/listeleme, filtreleme, arama, dashboard, durum güncelleme
    /// ve List&lt;Cihaz&gt; polimorfizm gösterim ekranı.
    /// </summary>
    public class FrmTakip : Form
    {
        private readonly Veritabani _db;
        private int _seciliIsEmriId;

        private Label lblToplam;
        private Label lblBekliyor;
        private Label lblInceleniyor;
        private Label lblParca;
        private Label lblTamamlandi;

        private ComboBox cmbDurumFiltre;
        private TextBox txtArama;
        private DataGridView dgvIsEmirleri;

        private ComboBox cmbYeniDurum;
        private TextBox txtYapilanIslem;
        private Button btnGuncelle;
        private Button btnPolimorfizm;

        public FrmTakip(Veritabani db)
        {
            _db = db;
            ArayuzuOlustur();
            Load += (s, e) => VerileriYenile();
        }

        private void ArayuzuOlustur()
        {
            Text = "İş Emri Takip ve Listeleme";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1120, 668);
            BackColor = Color.FromArgb(245, 247, 250);

            // Mini Dashboard Kartları (+2)
            lblToplam = KartOlustur("Toplam: 0", new Point(16, 14), Color.FromArgb(30, 58, 138));
            lblBekliyor = KartOlustur("Bekliyor: 0", new Point(236, 14), Color.FromArgb(180, 83, 9));
            lblInceleniyor = KartOlustur("İnceleniyor: 0", new Point(456, 14), Color.FromArgb(2, 132, 199));
            lblParca = KartOlustur("Parça Bekliyor: 0", new Point(676, 14), Color.FromArgb(124, 58, 237));
            lblTamamlandi = KartOlustur("Tamamlandı: 0", new Point(896, 14), Color.FromArgb(21, 128, 61));

            Controls.AddRange(new Control[] { lblToplam, lblBekliyor, lblInceleniyor, lblParca, lblTamamlandi });

            // Filtre & Arama Barı
            var pnlFiltre = new Panel
            {
                Location = new Point(16, 80),
                Size = new Size(1088, 52),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblFiltre = new Label { Text = "Durum Filtresi:", Location = new Point(14, 16), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            cmbDurumFiltre = new ComboBox { Location = new Point(120, 12), Size = new Size(170, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "İnceleniyor", "Parça Bekliyor", "Tamamlandı" });
            cmbDurumFiltre.SelectedIndex = 0;
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => ListeyiYenile();

            var lblAra = new Label { Text = "Ara (Müşteri Adı / Seri No):", Location = new Point(320, 16), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            txtArama = new TextBox { Location = new Point(510, 12), Size = new Size(270, 26), Font = new Font("Segoe UI", 9.5f) };
            txtArama.TextChanged += (s, e) => ListeyiYenile();

            var btnYenile = new Button
            {
                Text = "Listeyi Yenile",
                Location = new Point(800, 10),
                Size = new Size(115, 30),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => VerileriYenile();

            btnPolimorfizm = new Button
            {
                Text = "Polimorfizm Testi",
                Location = new Point(926, 10),
                Size = new Size(146, 30),
                BackColor = Color.FromArgb(99, 72, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnPolimorfizm.FlatAppearance.BorderSize = 0;
            btnPolimorfizm.Click += BtnPolimorfizm_Click;

            pnlFiltre.Controls.AddRange(new Control[] { lblFiltre, cmbDurumFiltre, lblAra, txtArama, btnYenile, btnPolimorfizm });
            Controls.Add(pnlFiltre);

            // DataGridView
            dgvIsEmirleri = new DataGridView
            {
                Location = new Point(16, 144),
                Size = new Size(1088, 360),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", FillWeight = 35 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MusteriAdi", HeaderText = "Müşteri", FillWeight = 95 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CihazTuru", HeaderText = "Tür", FillWeight = 70 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MarkaModel", HeaderText = "Marka / Model", FillWeight = 110 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SeriNo", HeaderText = "Seri No", FillWeight = 90 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EkBilgi", HeaderText = "Teknik Özellik", FillWeight = 115 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PersonelAdi", HeaderText = "Personel", FillWeight = 90 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ArizaAciklamasi", HeaderText = "Arıza Açıklaması", FillWeight = 135 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Durum", HeaderText = "Durum", FillWeight = 85 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TeslimTarihi", HeaderText = "Teslim", FillWeight = 75 });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TahminiUcret", HeaderText = "Ücret (TL)", FillWeight = 75, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvIsEmirleri.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "YapilanIslem", HeaderText = "Yapılan İşlem", FillWeight = 120 });
            dgvIsEmirleri.CellClick += DgvIsEmirleri_CellClick;
            Controls.Add(dgvIsEmirleri);

            // Güncelleme Paneli
            var grpGuncelle = new GroupBox
            {
                Text = "Seçili İş Emrinin Durumunu ve Yapılan İşlemi Güncelle",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 518),
                Size = new Size(1088, 132),
                BackColor = Color.White
            };

            var lblYeniDurum = new Label { Text = "Yeni Durum:", Location = new Point(18, 38), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            cmbYeniDurum = new ComboBox { Location = new Point(112, 34), Size = new Size(190, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cmbYeniDurum.Items.AddRange(new object[] { "Bekliyor", "İnceleniyor", "Parça Bekliyor", "Tamamlandı" });
            cmbYeniDurum.SelectedIndex = 0;

            var lblIslem = new Label { Text = "Yapılan İşlem:", Location = new Point(324, 38), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtYapilanIslem = new TextBox { Location = new Point(428, 28), Size = new Size(470, 50), Multiline = true, Font = new Font("Segoe UI", 9.5f) };

            btnGuncelle = new Button
            {
                Text = "Durumu Güncelle",
                Location = new Point(914, 30),
                Size = new Size(156, 46),
                BackColor = Color.FromArgb(16, 130, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Click += BtnGuncelle_Click;

            var lblKuralNotu = new Label
            {
                Text = "Not: 'Tamamlandı' durumundaki iş emri 'Bekliyor' durumuna alınamaz. 'Tamamlandı' seçiliyse 'Yapılan İşlem' boş bırakılamaz.",
                Location = new Point(18, 94),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 60, 60)
            };

            grpGuncelle.Controls.AddRange(new Control[] { lblYeniDurum, cmbYeniDurum, lblIslem, txtYapilanIslem, btnGuncelle, lblKuralNotu });
            Controls.Add(grpGuncelle);
        }

        private Label KartOlustur(string metin, Point konum, Color renk)
        {
            return new Label
            {
                Text = metin,
                Location = konum,
                Size = new Size(208, 52),
                BackColor = renk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void VerileriYenile()
        {
            DashboardYenile();
            ListeyiYenile();
        }

        private void DashboardYenile()
        {
            try
            {
                var ozet = _db.DurumOzetleriniGetir();
                lblToplam.Text = $"Toplam: {ozet["Toplam"]}";
                lblBekliyor.Text = $"Bekliyor: {ozet["Bekliyor"]}";
                lblInceleniyor.Text = $"İnceleniyor: {ozet["İnceleniyor"]}";
                lblParca.Text = $"Parça Bekliyor: {ozet["Parça Bekliyor"]}";
                lblTamamlandi.Text = $"Tamamlandı: {ozet["Tamamlandı"]}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dashboard güncellenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeyiYenile()
        {
            try
            {
                string filtre = cmbDurumFiltre.SelectedItem?.ToString() ?? "Tümü";
                string arama = txtArama.Text;

                dgvIsEmirleri.DataSource = null;
                dgvIsEmirleri.DataSource = _db.IsEmirleriniListele(filtre, arama);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İş emirleri listelenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvIsEmirleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvIsEmirleri.Rows[e.RowIndex].DataBoundItem is IsEmriListeSatiri satir)
            {
                _seciliIsEmriId = satir.Id;
                cmbYeniDurum.SelectedItem = satir.Durum;
                txtYapilanIslem.Text = satir.YapilanIslem;
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliIsEmriId <= 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir iş emri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                IsEmriDurumu yeniDurum = EnumYardimci.DurumCoz(cmbYeniDurum.SelectedItem?.ToString());
                _db.IsEmriDurumGuncelle(_seciliIsEmriId, yeniDurum, txtYapilanIslem.Text);
                MessageBox.Show("İş emri durumu başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _seciliIsEmriId = 0;
                txtYapilanIslem.Clear();
                VerileriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İş Kuralı / Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Polimorfizm bonusu: List&lt;Cihaz&gt; içerisinde Bilgisayar ve Telefon nesnelerini birlikte tutup
        /// override edilmiş BilgiGetir() ve IBakimYapilabilir.BakimRaporuOlustur() metotlarını çağırır.
        /// </summary>
        private void BtnPolimorfizm_Click(object sender, EventArgs e)
        {
            try
            {
                List<Cihaz> cihazlar = _db.CihazNesneleriniGetir();
                var sb = new StringBuilder();
                sb.AppendLine("List<Cihaz> üzerinden override BilgiGetir() çağrısı:\n");

                foreach (Cihaz cihaz in cihazlar)
                {
                    sb.AppendLine("• " + cihaz.BilgiGetir());
                    sb.AppendLine("  ↳ " + cihaz.BakimRaporuOlustur());
                    sb.AppendLine();
                }

                MessageBox.Show(sb.ToString(), "Polimorfizm ve Interface Gösterimi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Polimorfizm testi sırasında hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
