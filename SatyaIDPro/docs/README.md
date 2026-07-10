# SATYA ID PRO – Developer Guide

## Overview
SATYA ID PRO is a professional Windows desktop application for printing Indian government identity cards (Aadhaar, PAN, Voter ID, Driving Licence, Passport, and more) on PVC cards and A4 sheets.

---

## Architecture
```
Clean Architecture  +  MVVM
┌──────────────────────────────────────────────────────┐
│  SatyaIDPro.UI          WPF / MVVM (CommunityToolkit) │
├──────────────────────────────────────────────────────┤
│  SatyaIDPro.Application  Use-cases, Interfaces, DTOs  │
├──────────────────────────────────────────────────────┤
│  SatyaIDPro.Domain       Entities, Enums, Contracts   │
├──────────────────────────────────────────────────────┤
│  SatyaIDPro.Infrastructure  EF Core, Repositories     │
├──────────────────────────────────────────────────────┤
│  SatyaIDPro.Services     OCR, QR, PDF, Detection      │
│  SatyaIDPro.Imaging      ImageSharp, OpenCV            │
│  SatyaIDPro.Printing     System.Drawing.Printing       │
│  SatyaIDPro.Scanner      NTwain TWAIN/WIA              │
│  SatyaIDPro.Database     EF Core SQLite DbContext      │
│  SatyaIDPro.Reporting    QuestPDF reports              │
└──────────────────────────────────────────────────────┘
```

---

## Prerequisites
| Tool | Version |
|------|---------|
| Visual Studio 2022 | 17.8+ |
| .NET SDK | 8.0 |
| Windows | 10/11 x64 |
| Tesseract data files | `tessdata/` folder with `eng.traineddata` + `hin.traineddata` |

---

## Getting Started

### 1. Restore NuGet packages
Open `SatyaIDPro.sln` in Visual Studio → Restore.

### 2. Run EF Core migrations
```bash
cd src/SatyaIDPro.Database
dotnet ef migrations add InitialCreate --startup-project ../SatyaIDPro.Infrastructure
dotnet ef database update --startup-project ../SatyaIDPro.Infrastructure
```

### 3. Add Tesseract data
Download `eng.traineddata` and `hin.traineddata` from https://github.com/tesseract-ocr/tessdata
and place them in:
```
src/SatyaIDPro.UI/tessdata/
```

### 4. Build & Run
Set **SatyaIDPro.UI** as startup project and press F5.

Default login: `admin` / `admin123`

---

## Project Structure
```
SatyaIDPro/
├── src/
│   ├── SatyaIDPro.UI/              WPF Application
│   │   ├── Views/                  XAML pages and windows
│   │   ├── ViewModels/             MVVM view-models
│   │   ├── Themes/                 XAML resource dictionaries
│   │   └── Converters/             IValueConverter implementations
│   ├── SatyaIDPro.Application/     Business logic interfaces & services
│   ├── SatyaIDPro.Domain/          Entities, enums, domain contracts
│   ├── SatyaIDPro.Infrastructure/  EF Core repositories, DI registration
│   ├── SatyaIDPro.Database/        DbContext, migrations
│   ├── SatyaIDPro.Services/        OCR, QR, PDF, Document detection
│   ├── SatyaIDPro.Imaging/         ImageSharp photo editor
│   ├── SatyaIDPro.Printing/        Print service (layouts, crop marks)
│   ├── SatyaIDPro.Scanner/         TWAIN scanner service
│   ├── SatyaIDPro.Reporting/       Report generation
│   └── SatyaIDPro.Tests/           xUnit unit tests
├── assets/                         Icons, fonts, templates
└── docs/                           This file, installer script
```

---

## Key NuGet Packages
| Package | Purpose |
|---------|---------|
| CommunityToolkit.Mvvm | MVVM source generators |
| MaterialDesignThemes | Modern WPF UI theme |
| Microsoft.EntityFrameworkCore.Sqlite | SQLite ORM |
| SixLabors.ImageSharp | Image processing |
| OpenCvSharp4.Windows | Computer vision |
| ZXing.Net | QR/Barcode read & write |
| Tesseract | OCR engine wrapper |
| PdfiumViewer | PDF rendering |
| NTwain | TWAIN scanner support |
| QuestPDF | PDF report generation |
| Serilog | Structured logging |

---

## Card Dimensions
| Type | Width | Height |
|------|-------|--------|
| CR80 (default PVC) | 85.725 mm | 53.975 mm |
| ISO 7810 ID-1 | 85.6 mm | 54.0 mm |

Print at 300 DPI = 1013 × 638 pixels.

---

## Supported Document Types
- Aadhaar Card (PDF / JPG / PNG – front + back)
- PAN Card
- Voter ID / EPIC Card
- Driving Licence
- Passport
- Health Card, Ayushman, ABHA, E-Shram
- Ration Card, Pension Card
- Employee ID, School ID, College ID
- Custom PVC Card (free design)

---

## Deployment
1. Publish: `dotnet publish -c Release -r win-x64 --self-contained false`
2. Build installer: Open `docs/SatyaIDPro_Setup.iss` in Inno Setup 6 and compile.

---

## License
Commercial — All rights reserved. Satya Digital Services © 2024.
