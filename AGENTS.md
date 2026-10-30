# Project Rules and Development Guidelines (AGENTS.md)

This document defines the core standards and guidelines for developing this **.NET MAUI Blazor Hybrid** project.

---

## 1. Technology Stack & Target Platform
- **Framework:** .NET 10 (C# 13+)
- **Application Type:** .NET MAUI Blazor Hybrid
- **Target Platform:** `net10.0-android`
  - Android SDK Directory: `C:\Users\Pc\AppData\Local\Android\Sdk`
  - Java JDK: Microsoft OpenJDK 17 (`C:\Program Files\Microsoft\jdk-17.0.21.21-hotspot\`)
  - Tested Physical Device: Samsung Galaxy M31s (`SM-M317F`, Serial: `R58R22XSTRM`)

---

## 2. Build & Device Deployment Commands

### Android Build (Standalone APK)
```bash
dotnet build -f net10.0-android -p:TargetFrameworks=net10.0-android -p:AndroidSdkDirectory="C:\Users\Pc\AppData\Local\Android\Sdk"
```
*(Note: [App.csproj](file:///C:/Users/Pc/Desktop/App/App.csproj) has `<EmbedAssembliesIntoApk>true</EmbedAssembliesIntoApk>` enabled so the generated APK runs standalone).*

### Install & Launch on Device
```bash
# 1. Install APK
C:\Users\Pc\AppData\Local\Android\Sdk\platform-tools\adb.exe -s R58R22XSTRM install -r "bin\Debug\net10.0-android\com.companyname.app-Signed.apk"

# 2. Launch App
C:\Users\Pc\AppData\Local\Android\Sdk\platform-tools\adb.exe -s R58R22XSTRM shell "am start -n com.companyname.app/crc64a27fdd34899c7945.MainActivity"
```

### Quick UI Test on Windows
```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0 -p:TargetFrameworks=net10.0-windows10.0.19041.0
```

---

## 3. Architecture Standards (Clean Architecture)
The project should be organized into clear layers following Clean Architecture principles:

1. **Domain / Core (`Models/`):**
   - Domain models, entities, enums, and core abstractions.
   - Kept decoupled from UI concerns.

2. **Application / Services (`Services/`):**
   - Business logic, service contracts, and data access abstractions.
   - Interfaces registered via Dependency Injection (DI) in `MauiProgram.cs`.

3. **UI (`Components/`):**
   - Razor components (`Components/Pages`, `Components/Layout`, `Components/PixelWidgets`).
   - UI components should delegate business logic to injected services.
   - Styles are managed via scoped CSS or `wwwroot/css/pixel-theme.css` and `wwwroot/app.css`.

4. **Platform Specifics (`Platforms/Android`):**
   - Android-specific permissions, hardware, or platform services are isolated via MAUI DI or partial classes.

---

## 4. Development Rules
- **Verify Build After Every Feature:**
  - Every added or modified feature, page, or service must compile with zero errors.
- **Naming & Namespace Convention:**
  - The root namespace is `App`; reference `global::App` where needed in Razor directives.
- **Code Quality & Standards:**
  - Use modern C# features (nullable reference types, pattern matching, file-scoped namespaces).
  - Strictly follow asynchronous programming (`async/await`) best practices.
