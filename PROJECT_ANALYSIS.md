# Project Analysis: illustrationIA_Joint_ADIB_New

## Overview

This is **SALAMA's Web Illustration Application** — an internal/distributor-facing tool for generating **Takaful (Shari'ah-compliant insurance) policy illustrations**. Bank agents and distributors log in, enter customer and plan details, run actuarial calculations, and generate printable illustration reports (PDF via RDLC).

The **"Joint"** and **"ADIB"** in the project name reflect:

- **Joint-life** products (two insured lives on one policy)
- **ADIB** (Abu Dhabi Islamic Bank) as a distributor partner with customized flows and reports

---

## Technology Stack

| Layer | Technology |
|--------|------------|
| Framework | ASP.NET Web Forms, **.NET Framework 4.5** |
| Language | Primarily **C#**; some legacy **VB.NET** (`Default.aspx.vb`, `forgotpwd.aspx.vb`) |
| Authentication | Forms auth + **ASP.NET SQL Membership** |
| Primary Database | **SQL Server** (`IllustrationUAT` on `192.168.108.66`) |
| Actuarial Data | **Microsoft Access `.mdb`** files via OLE DB (`App_Data\DB\`, etc.) |
| Reporting | **Microsoft Report Viewer** (RDLC), **iTextSharp** for PDF |
| Frontend | Bootstrap 3, jQuery 1.10.2, table-based layouts |
| Email | SMTP via Office 365 |

**Project type:** Visual Studio **Web Site** project (folder-based, no `.csproj`) — opened via `illustrationIA_Joint_ADIB_New.sln`.

---

## High-Level Architecture

```
login.aspx
    │
    ▼ (Session: disb_uid, UEmail)
Main.aspx
    │
    ▼ (Bank_Project_Master permissions)
Product Modules (Savings / Hyat / TermPlans / IdikharSecure / HyatSecure)
    │
    ▼
Default.aspx (data entry)
    │
    ▼
App_Code calculation engines (Hyatcalc, Termcalc, etc.)
    │
    ├── SQL Server (auth, config, history)
    └── Access MDB (actuarial rate tables)
    │
    ▼
*_webillustrate.aspx (report generation)
    │
    ▼
RDLC Reports → PDF → Email / Download
```

---

## Product Modules

| Project ID | Product | Folder | Illustration Page |
|------------|---------|--------|-------------------|
| 1 | Single Contribution Plans | `Savings/` | `Savings_webillustrate.aspx` |
| 2 | Whole of Life Plans | `Hyat/` | `Hyat_webillustrate.aspx` |
| 3 | Term Plans (Hemaya Plus) | `TermPlans/` | Built into `Default.aspx` |
| 4 | Savings Plans | `Savings/` | `Savings_webillustrate.aspx` |
| 5 | Idikhar Plus Secure | `IdikharSecure/` | `IdikharSecure_webillustrate_ADIB.aspx` |
| 6 | Hyat & Lifelong Secure | `HyatSecure/` | `HyatSecure_webillustrate_ADIB.aspx`, `HyatSecurePlus_webillustrate_ADIB.aspx` |

Access is controlled per distributor in the `Bank_Project_Master` table. ADIB users see **"HYAT & LIFELONG SECURE PLUS"** instead of the standard Secure plan label.

---

## Directory Structure

```
illustrationIA_Joint_ADIB_New/
├── App_Code/              # Shared business logic & calculation engines
│   ├── Hyatcalc.cs        # Whole-of-life calculations (~14,000+ lines)
│   ├── Termcalc.cs        # Term plan calculations
│   ├── Idikharcalc.cs     # Idikhar product calculations
│   ├── Savingscalc.cs     # Savings plan calculations
│   ├── DBaccess.cs        # Data access layer
│   ├── AesCryptoService.cs
│   └── *.Designer.cs      # Typed DataSets for report binding
├── Hyat/                  # Whole of Life product
├── HyatSecure/            # Hyat & Lifelong Secure (+ ADIB variants)
├── Idikhar/               # Idikhar product
├── IdikharSecure/         # Idikhar Plus Secure (+ ADIB variants)
├── TermPlans/             # Term plans (Hemaya Plus)
├── Savings/               # Savings & single contribution plans
├── App_Data/              # Access MDB files (deployed separately)
├── Scripts/               # jQuery, Bootstrap, WebForms JS
├── images/                # UI assets
├── login.aspx             # Entry point (default document)
├── Main.aspx              # Product selection dashboard
├── Web.config             # App configuration
└── illustrationIA_Joint_ADIB_New.sln
```

---

## Core Business Logic (`App_Code/`)

| File | Role |
|------|------|
| `DBaccess.cs` | Data access — SQL Server + multiple Access DBs, transactions |
| `Hyatcalc.cs` | Whole-of-life / Hyat premium & fund calculations |
| `Termcalc.cs` | Term plan (Hemaya Plus) calculations |
| `Idikharcalc.cs` | Idikhar product calculations |
| `Savingscalc.cs` | Savings plan calculations |
| `AesCryptoService.cs` | AES encryption for sensitive data |
| `Letter.cs`, `Capital.cs` | Supporting utilities |
| `*.Designer.cs` | Typed `DataSet` classes for RDLC report binding |

Calculation engines inherit from `DBaccess` and pull mortality tables, premium rates, and fund growth data from Access databases.

---

## User Flow

1. **Login** (`login.aspx`)
   - CAPTCHA validation
   - ASP.NET Membership check (locked/deactivated users)
   - Loads `disb_uid` and `UEmail` from `tbl_illust_auth`

2. **Dashboard** (`Main.aspx`)
   - Validates session
   - Queries `Bank_Master` and `Bank_Project_Master` to show allowed products
   - ADIB-specific product label for project ID 6

3. **Data Entry** (`*/Default.aspx`)
   - Customer details: age, gender, smoker status, nationality
   - Plan options: sum assured, term, frequency, currency
   - Riders: CI, PTD, HCB, ADB, ATPD, FIB, WOC, etc.
   - Joint-life fields for second insured

4. **Calculation**
   - `Hyatcalc`, `Termcalc`, `Idikharcalc`, or `Savingscalc` compute premiums, charges, fund values

5. **Report Generation** (`*_webillustrate*.aspx`)
   - Binds calculated `DataSet`s to RDLC templates
   - Renders PDF via Report Viewer and/or iTextSharp

6. **Email / Download**
   - SMTP settings in `Web.config` send illustrations to customers

---

## ADIB-Specific Customization

Dedicated pages and reports for ADIB (Abu Dhabi Islamic Bank):

| Page | Report Template |
|------|-----------------|
| `HyatSecure_webillustrate_ADIB.aspx` | `HyatSecureIA_ADIB.rdlc` |
| `HyatSecurePlus_webillustrate_ADIB.aspx` | `HyatSecurePlusIA_ADIB.rdlc` |
| `IdikharSecure_webillustrate_ADIB.aspx` | `IdikharPlusSecureIA_ADIB.rdlc` |

These use ADIB-branded RDLC templates and joint-life illustration logic.

---

## Data Sources

### SQL Server (`IllustrationUAT`)

- User authentication (`aspnet_Membership`)
- Distributor/bank mapping (`tbl_illust_auth`, `Bank_Master`)
- Product permissions (`Bank_Project_Master`)
- Illustration history and application data

### Access Databases (`.mdb` in `App_Data/`)

Expected files (deployed separately, not in source control):

- `App_Data\DB\hyat.mdb`
- `App_Data\DB\dbhemaya.mdb`
- `App_Data\DB\newMedical.mdb`
- `App_Data\illusthyat.mdb`
- `App_Data\dbhyat2.mdb`
- `App_Data\Penta Illustration MDB.mdb`

These contain actuarial rate tables, mortality data, and fund growth assumptions.

---

## Key Configuration (`Web.config`)

| Setting | Purpose |
|---------|---------|
| `web_illustrateConnectionString` | SQL Server connection for auth & app data |
| `SqlDBCon` | OLE DB connection for SQL Server queries |
| `Microsoft_Jet_OLEDB` | OLE DB provider for Access MDB files |
| `SMTP_*` | Email delivery (Office 365) |
| `FROM_EMAIL` / `EMAIL_BCC` | Illustration email addresses |
| `DOMAIN_LINK` | Public illustration link |
| `HemayaPlus_Commission_Persentage` | Commission rate for Hemaya Plus |

---

## Dependencies (`packages.config`)

- `Microsoft.ReportViewer.Runtime.Common` 12.0.2402.15
- `Microsoft.ReportViewer.Runtime.WebForms` 12.0.2402.15
- `Microsoft.SqlServer.Types` 14.0.314.76
- `ReportViewerCommon` 11.0.0.0
- `ReportViewerWebForms` 11.0.0.0

Frontend libraries (via NuGet / LibMan): Bootstrap 3, jQuery 1.10.2, Modernizr, Respond.js.

---

## Strengths

- Mature, production-oriented insurance illustration system
- Role-based product access per distributor/bank
- Rich product coverage: single-life, joint-life, multiple riders
- ADIB white-label support via separate report templates
- PDF report generation with email delivery

---

## Technical Debt & Risks

| Area | Issue |
|------|-------|
| **Code size** | Monolithic code-behind files (e.g. `Hyatcalc.cs` ~14k lines, `Hyat/Default.aspx.cs` ~7k lines) |
| **SQL injection** | Queries built with string concatenation instead of parameterized commands |
| **Secrets in config** | Database passwords, SMTP credentials, encryption keys in `Web.config` |
| **Legacy stack** | .NET 4.5, Web Forms, Access databases, jQuery 1.10 |
| **Backup clutter** | Many `*.rdlc` backup files, `*.cs.exclude`, and `Backup/` folders in repo |
| **Security settings** | `validateRequest="false"`, `customErrors mode="Off"`, `debug="true"` |
| **Mixed languages** | C# and VB.NET coexist |
| **No tests** | No automated test project found |
| **No documentation** | No README or onboarding guide (prior to this file) |

---

## How to Run

1. Open `illustrationIA_Joint_ADIB_New.sln` in Visual Studio 2019+
2. Restore NuGet packages
3. Configure connection strings in `Web.config` for your SQL Server instance
4. Deploy Access `.mdb` files to `App_Data/` (and `App_Data\DB\`)
5. Run via IIS Express or local IIS
6. Navigate to `login.aspx` (configured as default document)

---

## Glossary

| Term | Meaning |
|------|---------|
| **Takaful** | Shari'ah-compliant cooperative insurance |
| **Illustration** | Projected policy values document shown to prospective customers |
| **Joint-life** | Policy covering two lives (e.g. husband and wife) |
| **ADIB** | Abu Dhabi Islamic Bank — distributor partner |
| **RDLC** | Report Definition Language Client-side — local report format |
| **Riders** | Optional add-on benefits (CI, PTD, ADB, etc.) |
| **WOC** | Waiver of Contribution |
| **CI** | Critical Illness |
| **PTD** | Permanent Total Disability |
| **ADB** | Accidental Death Benefit |
| **ATPD** | Accidental Total Permanent Disability |
| **FIB** | Family Income Benefit |
| **HCB** | Hospital Cash Benefit |

---

*Generated: July 2026*
