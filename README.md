# YMH219 - Not Defteri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen, notları bilgisayarda kalıcı olarak saklayan Windows Forms uygulaması. Notlar JSON biçiminde dosyaya serileştirilerek kaydedilir ve uygulama açıldığında otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms (ListBox, TextBox, Button, Label, MenuStrip, SaveFileDialog, MessageBox)
- System.IO (File, StreamReader, StreamWriter)
- System.Text.Json (JsonSerializer) ile serileştirme
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-NotepadApp.git`
2. `NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

## Temel Özellikler
- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**.
- Her notun **oluşturma** ve **düzenleme tarihi** tutulur ve gösterilir.
- Notlar `notlar.json` dosyasına **JSON olarak kaydedilir** (Dosya > Kaydet / Ctrl+S) ve uygulama açılışında **otomatik yüklenir**.
- Seçili not **.txt dosyası olarak dışa aktarılabilir**.
- Dosya bulunamadığında bilgi, dosya bozuk olduğunda hata mesajı gösterilir.
- Kaydedilmemiş değişiklik varken uygulama kapatılırsa kullanıcıya sorulur.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Not` | Tek bir not: başlık, içerik, oluşturma ve düzenleme tarihi |
| `NotYoneticisi` | `List<Not>` koleksiyonunu yönetir; JSON kaydetme/yükleme ve .txt dışa aktarma |
| `Form1` | Arayüz, menü ve buton olayları |

## Ekran Görüntüleri
**Not listesi ve düzenleme**

![Notlar](screenshots/notlar.png)

**Dışa aktarma / kaydetme**

![Dışa aktarma](screenshots/disa-aktarma.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- `notlar.json` dosyası uygulamanın çalıştığı klasörde (`bin\Debug\net10.0-windows`) tutulur.
- Değişiklikler dosyaya otomatik değil, Kaydet komutu ile yazılır.
- Arama/filtreleme, kategori ve zengin metin biçimlendirme eklenmemiştir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010