# Proje Kuralları ve Geliştirme Yönergeleri (AGENTS.md)

Bu belge, **.NET MAUI Blazor Hybrid** projesinde geliştirme yaparken uyulması gereken temel standartları ve kuralları belirler.

---

## 1. Teknoloji Yığını ve Hedef Platform
- **Framework:** .NET 10 (C# 13+)
- **Uygulama Tipi:** .NET MAUI Blazor Hybrid
- **Hedef Platform:** `net10.0-android`
  - Android SDK Dizin Konumu: `C:\Users\Pc\AppData\Local\Android\Sdk`
  - Java JDK: Microsoft OpenJDK 17 (`C:\Program Files\Microsoft\jdk-17.0.21.21-hotspot\`)
  - Test Edilen Fiziksel Cihaz: Samsung Galaxy M31s (`SM-M317F`, Seri No: `R58R22XSTRM`)

---

## 2. Derleme ve Cihazda Çalıştırma Komutları

### Android Derleme (Bağımsız Paket - Standalone APK)
```bash
dotnet build -f net10.0-android -p:TargetFrameworks=net10.0-android -p:AndroidSdkDirectory="C:\Users\Pc\AppData\Local\Android\Sdk"
```
*(Not: [App.csproj](file:///C:/Users/Pc/Desktop/App/App.csproj) dosyasında `<EmbedAssembliesIntoApk>true</EmbedAssembliesIntoApk>` aktif olduğundan oluşturulan APK bağımsız çalışır).*

### Telefona Yükleme ve Başlatma
```bash
# 1. APK Yükleme
C:\Users\Pc\AppData\Local\Android\Sdk\platform-tools\adb.exe -s R58R22XSTRM install -r "bin\Debug\net10.0-android\com.companyname.app-Signed.apk"

# 2. Uygulamayı Başlatma
C:\Users\Pc\AppData\Local\Android\Sdk\platform-tools\adb.exe -s R58R22XSTRM shell "am start -n com.companyname.app/crc64a27fdd34899c7945.MainActivity"
```

### Windows Üzerinde Hızlı Arayüz Testi
```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0 -p:TargetFrameworks=net10.0-windows10.0.19041.0
```

---

## 3. Mimari Standartlar (Temiz Mimari - Clean Architecture)
Proje, Temiz Mimari prensiplerine uygun olarak katmanlara ayrılmalıdır:

1. **Domain / Çekirdek (Core):**
   - İş modelleri, varlıklar (entities), enum'lar ve temel arayüzler (interfaces).
   - Dış kütüphane bağımlılıklarından izole olmalıdır.

2. **Application / Hizmetler (Services):**
   - İş mantığı, servis sözleşmeleri, veri erişim soyutlamaları.
   - Dependency Injection (DI) için interface tanımları (`MauiProgram.cs` içinde register edilmelidir).

3. **UI / Arayüz (Blazor Hybrid Components):**
   - Razor bileşenleri (`Components/Pages`, `Components/Layout`, `Components/Shared`).
   - UI bileşenleri iş mantığını doğrudan barındırmamalı, inject edilen servisler üzerinden haberleşmelidir.
   - CSS ve stil yapıları scoped CSS veya `wwwroot/app.css` üzerinden yönetilmelidir.

4. **Platform Özellikleri (Platforms/Android):**
   - Android'e özgü izinler, donanım veya platform servisleri MAUI DI ya da `Partial` sınıflar üzerinden soyutlanmalıdır.

---

## 4. Geliştirme Kuralları
- **Her Özellik Sonrası Derleme Kontrolü:**
  - Eklenen veya değiştirilen her özellik, sayfa ya da servisin ardından derleme hatası bırakılmamalıdır.
- **İsimlendirme ve Ad Alanı (Namespace) Kuralı:**
  - Proje kök ad alanı `App` olduğundan, Razor dosyalarındaki using direktiflerinde `global::App` referansı kullanılmalıdır.
- **Kod Temizliği ve Standartlar:**
  - C# modern sözdizimi özellikleri (nullable reference types, pattern matching, file-scoped namespaces) kullanılmalıdır.
  - Asenkron programlama (`async/await`) standartlarına titizlikle uyulmalıdır.
