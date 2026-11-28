using System;

namespace NotepadApp
{
    // Tek bir notu temsil eden sınıf: başlık, içerik, oluşturma ve düzenleme tarihi.
    public class Not
    {
        private string baslik;
        private string icerik;
        private DateTime olusturmaTarihi;
        private DateTime duzenlemeTarihi;

        // JSON'dan geri yüklerken kullanılan boş yapıcı (serileştirme için gerekli)
        public Not()
        {
            baslik = "";
            icerik = "";
        }

        // Yeni not oluştururken kullanılan yapıcı
        public Not(string baslik, string icerik)
        {
            this.baslik = baslik;
            this.icerik = icerik;
            olusturmaTarihi = DateTime.Now;
            duzenlemeTarihi = DateTime.Now;
        }

        public string Baslik
        {
            get { return baslik; }
            set { baslik = value; }
        }

        public string Icerik
        {
            get { return icerik; }
            set { icerik = value; }
        }

        public DateTime OlusturmaTarihi
        {
            get { return olusturmaTarihi; }
            set { olusturmaTarihi = value; }
        }

        public DateTime DuzenlemeTarihi
        {
            get { return duzenlemeTarihi; }
            set { duzenlemeTarihi = value; }
        }

        // Notun başlığını ve içeriğini değiştirir, düzenleme tarihini günceller.
        public void Guncelle(string yeniBaslik, string yeniIcerik)
        {
            baslik = yeniBaslik;
            icerik = yeniIcerik;
            duzenlemeTarihi = DateTime.Now;
        }

        // ListBox'ta görünecek yazı
        public override string ToString()
        {
            return baslik + "   (" + duzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + ")";
        }
    }
}