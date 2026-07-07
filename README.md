# 📁 FileAnalyzer: Modüler Metin Analiz Aracı

Bu proje, farklı dosya formatlarındaki (.txt, .docx) içerikleri ayrıştıran, gelişmiş metin ön işleme ve istatistiksel analiz teknikleri sunan modüler bir C# konsol uygulamasıdır.

## 🏗️ Proje Mimarisi

Uygulama, sürdürülebilir ve test edilebilir bir yapı için **n-tier (katmanlı) mimari** prensiplerine göre tasarlanmıştır:

* **Interfaces Layer**
    * `IFileReader`: Dosya okuma işlemleri için soyut bir sözleşme sunar. Yeni formatlar için genişletilebilirlik sağlar.
* **Services Layer**
    * `TxtFileReader` & `DocxFileReader`: İlgili dosya formatlarını ayrıştıran özelleşmiş iş mantığı birimleri.
    * `ContentAnalyzer`: Noktalama analizi, frekans sayımı ve filtreleme işlemlerini yapan analiz motoru.
    * `Logger`: Sistem hatalarını ve işlem geçmişini kayıt altına alan yardımcı servis.
* **UI/Core Layer**
    * `Program.cs`: Uygulamanın giriş noktası ve servislerin birleştirildiği (Composition Root) ana katman.

## 🚀 Kullanılan Teknolojiler

* **.NET / C#**
* **LINQ:** Veri sorgulama ve analiz işlemleri için yüksek performanslı sorgulama.
* **Regex:** Metin temizleme, bağlaç filtreleme ve desen yakalama.
* **DocumentFormat.OpenXml:** Word (.docx) dosyalarının alt katmanlarına erişim.
* **SOLID Prensipleri:** Modüler, yönetilebilir ve "temiz kod" (Clean Code) yapısı.

## 🛠️ Başlangıç

1. **Gereksinimler:**
   * .NET SDK 6.0 veya üzeri.
   * JetBrains Rider veya Visual Studio IDE.
2. **Paket Yönetimi:**
   * Proje içerisinde `DocumentFormat.OpenXml` NuGet paketinin kurulu olduğundan emin olun.
3. **Çalıştırma:**
   * `FileAnalyzer.sln` dosyasını IDE ile açın.
   * Uygulamayı derleyin ve çalıştırın.
   * Konsol üzerinden analiz etmek istediğiniz bir `.txt` veya `.docx` dosyasını seçin.

## 🔮 Gelecek Vizyonu (Genişletilebilirlik)

* **PDF Desteği:** `IFileReader` arayüzünü implemente eden bir `PdfFileReader` sınıfı oluşturularak, sistemin ana mantığına dokunmadan PDF dosyaları analiz edilebilir hale getirilebilir.
* **Yeni Analiz Modülleri:** `ContentAnalyzer` sınıfı, farklı analiz tipleri (örn: duygu analizi, kelime kökü bulma) için daha modüler hale getirilebilir.
* **Görsel Arayüz (GUI):** Mevcut servis mantığı korunarak, bir WPF veya WinForms projesine taşınabilir.

---

### Proje Durumu
* **Dosya Okuma:** ✅ (TXT, DOCX)
* **İstatistiksel Analiz:** ✅
* **Hata Yönetimi & Loglama:** ✅
* **Modüler Yapı:** ✅
