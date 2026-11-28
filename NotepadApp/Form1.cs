using System;
using System.IO;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private const string DosyaAdi = "notlar.json";

        private NotYoneticisi yonetici;
        private bool degisiklikVar;   // kaydedilmemiş değişiklik var mı?

        public Form1()
        {
            InitializeComponent();
            yonetici = new NotYoneticisi(Path.Combine(Application.StartupPath, DosyaAdi));
            degisiklikVar = false;
            NotlariYukle(false); // açılışta otomatik yükleme
        }

        // ---------- Dosya işlemleri ----------

        // Notları dosyadan yükler. mesajGoster true ise dosya yoksa kullanıcıya bilgi verilir.
        private void NotlariYukle(bool mesajGoster)
        {
            try
            {
                bool bulundu = yonetici.Yukle();
                if (bulundu)
                {
                    DurumYaz(yonetici.Sayi + " not yüklendi.");
                }
                else
                {
                    DurumYaz("Kayıtlı not dosyası bulunamadı. İlk kayıtta yeni dosya oluşturulacak.");
                    if (mesajGoster)
                        MessageBox.Show("Not dosyası bulunamadı:\n" + yonetici.DosyaYolu, "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                DurumYaz("Notlar yüklenemedi.");
                MessageBox.Show(ex.Message, "Yükleme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            degisiklikVar = false;
            ListeyiYenile(-1);
        }

        // Notları dosyaya kaydeder. Başarılıysa true döner.
        private bool NotlariKaydet()
        {
            try
            {
                yonetici.Kaydet();
                degisiklikVar = false;
                DurumYaz(yonetici.Sayi + " not kaydedildi (" + DateTime.Now.ToString("HH:mm:ss") + ").");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar kaydedilemedi.\n" + ex.Message, "Kaydetme Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void menuKaydet_Click(object sender, EventArgs e)
        {
            NotlariKaydet();
        }

        private void menuYukle_Click(object sender, EventArgs e)
        {
            if (degisiklikVar)
            {
                DialogResult cevap = MessageBox.Show(
                    "Kaydedilmemiş değişiklikler kaybolacak. Yine de dosyadan yüklensin mi?",
                    "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap != DialogResult.Yes)
                    return;
            }
            NotlariYukle(true);
        }

        private void menuDisaAktar_Click(object sender, EventArgs e)
        {
            int index = lstNotlar.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Lütfen dışa aktarılacak notu listeden seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog.FileName = "not.txt";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                yonetici.DisaAktar(index, saveFileDialog.FileName);
                DurumYaz("Not dışa aktarıldı: " + saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not dışa aktarılamadı.\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            Close(); // FormClosing olayı kaydedilmemiş değişiklikleri sorar
        }

        // ---------- Not işlemleri ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            lstNotlar.ClearSelected();
            AlanlariTemizle();
            DurumYaz("Yeni not: başlık ve içerik yazıp \"Ekle / Güncelle\"ye basın.");
        }

        // Seçili not varsa günceller, yoksa yeni not ekler.
        private void btnNotKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Not başlığı boş olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = lstNotlar.SelectedIndex;
            if (index >= 0)
            {
                yonetici.Guncelle(index, baslik, txtIcerik.Text);
                DurumYaz("Not güncellendi. Dosyaya yazmak için Dosya > Kaydet (Ctrl+S).");
            }
            else
            {
                yonetici.Ekle(baslik, txtIcerik.Text);
                index = yonetici.Sayi - 1;
                DurumYaz("Yeni not eklendi. Dosyaya yazmak için Dosya > Kaydet (Ctrl+S).");
            }

            degisiklikVar = true;
            ListeyiYenile(index);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int index = lstNotlar.SelectedIndex;
            if (index < 0)
            {
                MessageBox.Show("Lütfen silinecek notu listeden seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + yonetici[index].Baslik + "\" notu silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            yonetici.Sil(index);
            degisiklikVar = true;
            ListeyiYenile(-1);
            DurumYaz("Not silindi. Dosyaya yazmak için Dosya > Kaydet (Ctrl+S).");
        }

        // Listeden bir not seçildiğinde bilgileri sağ tarafa yazılır.
        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstNotlar.SelectedIndex;
            if (index < 0)
            {
                AlanlariTemizle();
                return;
            }

            Not not = yonetici[index];
            txtBaslik.Text = not.Baslik;
            txtIcerik.Text = not.Icerik;
            lblTarih.Text = "Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm") +
                            "     Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        }

        // ---------- Yardımcı metotlar ----------

        // Listeyi yeniden doldurur ve istenen notu seçer (-1: hiçbiri).
        private void ListeyiYenile(int secilecekIndex)
        {
            lstNotlar.Items.Clear();
            for (int i = 0; i < yonetici.Sayi; i++)
            {
                lstNotlar.Items.Add(yonetici[i].ToString());
            }
            lblNotlar.Text = "Notlar (" + yonetici.Sayi + ")";

            if (secilecekIndex >= 0 && secilecekIndex < lstNotlar.Items.Count)
                lstNotlar.SelectedIndex = secilecekIndex;
            else
                AlanlariTemizle();
        }

        private void AlanlariTemizle()
        {
            txtBaslik.Text = "";
            txtIcerik.Text = "";
            lblTarih.Text = "Oluşturma: -     Düzenleme: -";
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        // Kaydedilmemiş değişiklik varsa kapatmadan önce sorulur.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!degisiklikVar)
                return;

            DialogResult cevap = MessageBox.Show(
                "Kaydedilmemiş değişiklikler var. Çıkmadan önce kaydedilsin mi?",
                "Not Defteri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                if (!NotlariKaydet())
                    e.Cancel = true; // kaydedilemediyse kapanma
            }
            else if (cevap == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
    }
}