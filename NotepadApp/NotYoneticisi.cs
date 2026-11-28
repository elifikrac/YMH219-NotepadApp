using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace NotepadApp
{
    // Not listesini (List<Not>) yöneten ve dosyaya kaydedip yükleyen sınıf.
    public class NotYoneticisi
    {
        private List<Not> notlar;
        private string dosyaYolu;

        public NotYoneticisi(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
            notlar = new List<Not>();
        }

        public string DosyaYolu
        {
            get { return dosyaYolu; }
        }

        public int Sayi
        {
            get { return notlar.Count; }
        }

        // İndeksleyici: yonetici[i] ile i. nota erişilir.
        public Not this[int index]
        {
            get { return notlar[index]; }
        }

        public void Ekle(string baslik, string icerik)
        {
            notlar.Add(new Not(baslik, icerik));
        }

        public void Guncelle(int index, string baslik, string icerik)
        {
            notlar[index].Guncelle(baslik, icerik);
        }

        public void Sil(int index)
        {
            notlar.RemoveAt(index);
        }

        // Not listesini JSON biçiminde dosyaya yazar (serileştirme).
        public void Kaydet()
        {
            JsonSerializerOptions ayarlar = new JsonSerializerOptions();
            ayarlar.WriteIndented = true; // dosya okunabilir olsun diye satır satır yazılır

            string json = JsonSerializer.Serialize(notlar, ayarlar);

            StreamWriter yazici = new StreamWriter(dosyaYolu);
            yazici.Write(json);
            yazici.Close();
        }

        // Notları JSON dosyasından geri yükler (seri durumdan çıkarma).
        // Dosya yoksa false döner. Dosya bozuksa hata fırlatır.
        public bool Yukle()
        {
            if (!File.Exists(dosyaYolu))
                return false;

            StreamReader okuyucu = new StreamReader(dosyaYolu);
            string json = okuyucu.ReadToEnd();
            okuyucu.Close();

            List<Not> yuklenen;
            try
            {
                yuklenen = JsonSerializer.Deserialize<List<Not>>(json);
            }
            catch (JsonException)
            {
                throw new Exception("Not dosyası bozuk veya okunamıyor:\n" + dosyaYolu);
            }

            if (yuklenen == null)
                yuklenen = new List<Not>();

            notlar = yuklenen;
            return true;
        }

        // Tek bir notu düz metin (.txt) dosyası olarak dışa aktarır.
        public void DisaAktar(int index, string txtYolu)
        {
            Not not = notlar[index];

            StreamWriter yazici = new StreamWriter(txtYolu);
            yazici.WriteLine(not.Baslik);
            yazici.WriteLine("Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
            yazici.WriteLine("Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
            yazici.WriteLine("----------------------------------------");
            yazici.WriteLine(not.Icerik);
            yazici.Close();
        }
    }
}