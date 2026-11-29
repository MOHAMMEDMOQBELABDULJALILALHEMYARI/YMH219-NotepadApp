# Not Defteri Uygulaması (YMH 219 - Ek Uygulama Ödevi 6)

## Öğrenci Bilgileri
* **Ad Soyad:** Mohammed Moqbel Abduljalil Al Hemyari
* **Öğrenci No:** 240541605
* **Ders:** Nesne Tabanlı Programlama (YMH 219)

## Projenin Amacı
Bu proje, C# Windows Forms ve Nesne Tabanlı Programlama (OOP) prensipleri kullanılarak geliştirilmiş masaüstü bir Not Defteri (Notepad) uygulamasıdır. Kullanıcıların not eklemesine, mevcut notları görüntülemesine, güncellemesine, silmesine, JSON formatında kalıcı olarak saklamasına ve seçili notları `.txt` dosyası olarak dışa aktarmasına olanak tanır.

## Kullanılan Teknolojiler ve Özellikler
* **Programlama Dili:** C# (.NET Windows Forms)
* **OOP Yapısı:** `Not` sınıfı (Başlık, İçerik ve Oluşturma Tarihi özellikleri ile kapsülleme)
* **Veri Kalıcılığı:** `System.Text.Json` kütüphanesi ile notların otomatik olarak `notlar.json` dosyasına kaydedilmesi ve uygulama açılışında yüklenmesi
* **Dosya İşlemleri:** `SaveFileDialog` ve `File.WriteAllText` kullanılarak notların `.txt` formatında dışa aktarılması

## Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
git clone https://github.com/MOHAMMEDMOQBELABDULJALILALHEMYARI/YMH219-NotepadApp.git
