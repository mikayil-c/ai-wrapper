# AIWrapper

Bu proje, eğitim amacıyla geliştirilmiş bir AI Wrapper Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler

- C#
- .NET 8.0
- Windows Forms
- Google.GenAI

---

## Kurulum ve Çalıştırma (Geliştiriciler İçin)

Bu projeyi kendi bilgisayarınızda derlemek ve çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

### 1. Gereksinimler

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (veya uyumlu bir sürüm)
- .NET Desktop Development (Masaüstü Geliştirme) iş yükü kurulu olmalıdır.

### 2. Projeyi İndirme (Clone)

Projeyi bilgisayarınıza indirmek için terminal veya komut satırına şu kodu yazın:

```bash
git clone https://github.com/mikayil-c/ai-wrapper.git
```

### 3. Projeyi Visual Studio'da Açma

İndirdiğiniz klasörün içindeki etkinlik.sln dosyasına çift tıklayarak projeyi Visual Studio'da açın.

Proje açıldığında, dışarıdan eklenen NuGet paketlerinin indirilmesi için üst menüden Build > Rebuild Solution (Çözümü Yeniden Derle) seçeneğine tıklayın. (NuGet paketleri otomatik olarak geri yüklenecektir).

### 4. Yapılandırma (ÖNEMLİ)

> **Not:** Güvenlik nedeniyle API key GitHub'a yüklenmemiştir. Projeyi çalıştırmadan önce kendi Google Gemini API anahtarınızı eklemelisiniz.

1. Proje içindeki `ApiService.cs` dosyasını açın.
2. İlgili satırı bularak kendi API anahtarınızı tırnak içine yapıştırın:
   ```csharp
   var apiKey = "API_KEY";
   ```

### 5. Çalıştırma

Tüm ayarları tamamladıktan sonra F5 tuşuna basarak veya üst menüden Start (Başlat) butonuna tıklayarak uygulamayı çalıştırabilirsiniz.

---

## Lisans

Bu proje MIT Lisansı altında lisanslanmıştır. İstediğiniz gibi kullanabilir ve geliştirebilirsiniz.
