using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();
        private readonly string dosyaYolu = "notlar.json";

        private ListBox lstNotlar;
        private TextBox txtBaslik;
        private RichTextBox rtbIcerik;
        private Button btnEkle, btnGuncelle, btnSil, btnDisaAktar, btnTemizle;
        private Label lblDurum;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            NotlariYukle();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Not Defteri Uygulaması (YMH 219)";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblListe = new Label { Text = "Kayıtlı Notlar:", Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lstNotlar = new ListBox { Location = new Point(15, 40), Size = new Size(250, 340) };
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            Label lblBaslik = new Label { Text = "Not Başlığı:", Location = new Point(285, 15), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtBaslik = new TextBox { Location = new Point(285, 40), Size = new Size(440, 25) };

            Label lblIcerik = new Label { Text = "Not İçeriği:", Location = new Point(285, 75), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            rtbIcerik = new RichTextBox { Location = new Point(285, 100), Size = new Size(440, 230) };

            btnEkle = new Button { Text = "Yeni Ekle", Location = new Point(285, 345), Size = new Size(82, 35) };
            btnEkle.Click += BtnEkle_Click;

            btnGuncelle = new Button { Text = "Güncelle", Location = new Point(374, 345), Size = new Size(82, 35) };
            btnGuncelle.Click += BtnGuncelle_Click;

            btnSil = new Button { Text = "Sil", Location = new Point(463, 345), Size = new Size(82, 35) };
            btnSil.Click += BtnSil_Click;

            btnDisaAktar = new Button { Text = ".TXT Aktar", Location = new Point(552, 345), Size = new Size(85, 35) };
            btnDisaAktar.Click += BtnDisaAktar_Click;

            btnTemizle = new Button { Text = "Temizle", Location = new Point(643, 345), Size = new Size(82, 35) };
            btnTemizle.Click += (s, e) => AlanlariTemizle();

            lblDurum = new Label { Text = "Hazır.", Location = new Point(15, 400), AutoSize = true, ForeColor = Color.DarkGreen };

            this.Controls.AddRange(new Control[] {
                lblListe, lstNotlar, lblBaslik, txtBaslik, lblIcerik, rtbIcerik,
                btnEkle, btnGuncelle, btnSil, btnDisaAktar, btnTemizle, lblDurum
            });
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                MessageBox.Show("Lütfen başlık ve içerik alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Not yeniNot = new Not
            {
                Baslik = txtBaslik.Text.Trim(),
                Icerik = rtbIcerik.Text,
                Tarih = DateTime.Now
            };

            notlar.Add(yeniNot);
            NotlariKaydet();
            ListeyiGuncelle();
            AlanlariTemizle();
            lblDurum.Text = "Yeni not eklendi ve JSON dosyasına kaydedildi.";
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            int secili = lstNotlar.SelectedIndex;
            if (secili < 0)
            {
                MessageBox.Show("Güncellemek için listeden bir not seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            notlar[secili].Baslik = txtBaslik.Text.Trim();
            notlar[secili].Icerik = rtbIcerik.Text;
            notlar[secili].Tarih = DateTime.Now;

            NotlariKaydet();
            ListeyiGuncelle();
            lblDurum.Text = "Seçili not güncellendi.";
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int secili = lstNotlar.SelectedIndex;
            if (secili < 0)
            {
                MessageBox.Show("Silmek için listeden bir not seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            notlar.RemoveAt(secili);
            NotlariKaydet();
            ListeyiGuncelle();
            AlanlariTemizle();
            lblDurum.Text = "Not silindi.";
        }

        private void BtnDisaAktar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Dışa aktarmak için bir not seçiniz veya yazınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Metin Dosyası (*.txt)|*.txt", FileName = $"{txtBaslik.Text.Trim()}.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string metin = $"Başlık: {txtBaslik.Text}\nTarih: {DateTime.Now:dd.MM.yyyy HH:mm}\n-------------------------\n{rtbIcerik.Text}";
                        File.WriteAllText(sfd.FileName, metin);
                        lblDurum.Text = "Not .txt olarak dışa aktarıldı.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dışa aktarma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int secili = lstNotlar.SelectedIndex;
            if (secili >= 0 && secili < notlar.Count)
            {
                txtBaslik.Text = notlar[secili].Baslik;
                rtbIcerik.Text = notlar[secili].Icerik;
            }
        }

        private void NotlariKaydet()
        {
            try
            {
                var ayarlar = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(notlar, ayarlar);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NotlariYukle()
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    string json = File.ReadAllText(dosyaYolu);
                    notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
                    ListeyiGuncelle();
                    lblDurum.Text = $"{notlar.Count} adet not yüklendi.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okuma hatası (bozuk JSON): " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notlar = new List<Not>();
            }
        }

        private void ListeyiGuncelle()
        {
            lstNotlar.Items.Clear();
            foreach (var n in notlar)
            {
                lstNotlar.Items.Add(n);
            }
        }

        private void AlanlariTemizle()
        {
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lstNotlar.ClearSelected();
        }
    }
}