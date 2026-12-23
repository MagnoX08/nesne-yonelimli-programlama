using System;
using System.Drawing;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    /// <summary>
    /// Müşteri ekleme, güncelleme ve DataGridView üzerinde listeleme ekranı.
    /// </summary>
    public class FrmMusteri : Form
    {
        private readonly Veritabani _db;
        private int _seciliMusteriId;

        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private TextBox txtEposta;
        private TextBox txtAdres;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnTemizle;
        private DataGridView dgvMusteriler;

        public FrmMusteri(Veritabani db)
        {
            _db = db;
            ArayuzuOlustur();
            Load += (s, e) => ListeyiYenile();
        }

        private void ArayuzuOlustur()
        {
            Text = "Müşteri Yönetimi";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(880, 520);
            BackColor = Color.FromArgb(245, 247, 250);

            var grpForm = new GroupBox
            {
                Text = "Müşteri Bilgileri",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(16, 16),
                Size = new Size(848, 175),
                BackColor = Color.White
            };

            var lblAd = new Label { Text = "Ad Soyad:", Location = new Point(20, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtAdSoyad = new TextBox { Location = new Point(110, 30), Size = new Size(280, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblTel = new Label { Text = "Telefon:", Location = new Point(430, 34), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtTelefon = new TextBox { Location = new Point(510, 30), Size = new Size(310, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblMail = new Label { Text = "E-posta:", Location = new Point(20, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtEposta = new TextBox { Location = new Point(110, 70), Size = new Size(280, 26), Font = new Font("Segoe UI", 9.5f) };

            var lblAdres = new Label { Text = "Adres:", Location = new Point(430, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtAdres = new TextBox { Location = new Point(510, 70), Size = new Size(310, 26), Font = new Font("Segoe UI", 9.5f) };

            btnKaydet = new Button
            {
                Text = "Müşteri Kaydet",
                Location = new Point(110, 120),
                Size = new Size(160, 36),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            btnGuncelle = new Button
            {
                Text = "Seçili Kaydı Güncelle",
                Location = new Point(284, 120),
                Size = new Size(180, 36),
                BackColor = Color.FromArgb(16, 130, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.Click += BtnGuncelle_Click;

            btnTemizle = new Button
            {
                Text = "Alanları Temizle",
                Location = new Point(478, 120),
                Size = new Size(150, 36),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => AlanlariTemizle();

            grpForm.Controls.AddRange(new Control[]
            {
                lblAd, txtAdSoyad, lblTel, txtTelefon,
                lblMail, txtEposta, lblAdres, txtAdres,
                btnKaydet, btnGuncelle, btnTemizle
            });
            Controls.Add(grpForm);

            dgvMusteriler = new DataGridView
            {
                Location = new Point(16, 206),
                Size = new Size(848, 296),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvMusteriler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", FillWeight = 35 });
            dgvMusteriler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AdSoyad", HeaderText = "Ad Soyad", FillWeight = 110 });
            dgvMusteriler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefon", HeaderText = "Telefon", FillWeight = 90 });
            dgvMusteriler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Eposta", HeaderText = "E-posta", FillWeight = 130 });
            dgvMusteriler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Adres", HeaderText = "Adres", FillWeight = 130 });
            dgvMusteriler.CellClick += DgvMusteriler_CellClick;
            Controls.Add(dgvMusteriler);
        }

        private void ListeyiYenile()
        {
            try
            {
                dgvMusteriler.DataSource = null;
                dgvMusteriler.DataSource = _db.MusterileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteriler listelenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var musteri = new Musteri(0, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
                _db.MusteriEkle(musteri);
                MessageBox.Show("Müşteri başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama / Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMusteriId <= 0)
            {
                MessageBox.Show("Lütfen güncellemek için tablodan bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var musteri = new Musteri(_seciliMusteriId, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
                _db.MusteriGuncelle(musteri);
                MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama / Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMusteriler.Rows[e.RowIndex];
            if (row.DataBoundItem is Musteri m)
            {
                _seciliMusteriId = m.Id;
                txtAdSoyad.Text = m.AdSoyad;
                txtTelefon.Text = m.Telefon;
                txtEposta.Text = m.Eposta;
                txtAdres.Text = m.Adres;
            }
        }

        private void AlanlariTemizle()
        {
            _seciliMusteriId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }
    }
}
