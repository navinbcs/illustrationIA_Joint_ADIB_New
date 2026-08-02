# Live branch — Pre-push change list

**Date:** 02 Aug 2026  
**Source (UAT workspace):** `C:\data\coderlab\salama\illustrationIA_Joint_ADIB_New`  
**Target (Live folder):** `C:\data\coderlab\salama\live_code\illustrationIA_Joint_ADIB_New`  
**Git branch to push:** `live`  
**Remote:** `origin` (`https://github.com/navinbcs/illustrationIA_Joint_ADIB_New.git`)

---

## Intent

Port UAT functional changes into Live **except** the temporary master-password login bypass (not for production).

---

## Files to apply (from UAT → Live)

| # | File | Change summary |
|---|------|----------------|
| 1 | `Idikhar/Default.aspx.cs` | FAB: lock contribution term = plan term |
| 2 | `IdikharSecure/IdikharSecure.aspx.cs` | FAB IPS2 PPT lock; IPS2-S single premium term = 1 |
| 3 | `Idikhar/Idikhar_webillustrate.aspx.cs` | `EncashmentNote` (FAB/ADIB); plan code param `Percent=IP2` |
| 4 | `Idikhar/IdikharReport/IdikharPlusIA.rdlc` | Year-1 encashment `*`; `EncashmentNote` parameter / footnotes |
| 5 | `Idikhar/result.aspx.cs` | Jet OLEDB connection from `Web.config` |
| 6 | `Savings/Default.aspx.cs` | Clear error when no savings plans for user |
| 7 | `Hyat/Hyat_webillustrate.aspx.cs` | Jet OLEDB connection from `Web.config` |
| 8 | `packages.config` | ReportViewer runtime NuGet packages |

---

## Explicitly excluded (not for Live)

| File | Reason |
|------|--------|
| `login.aspx.cs` | Temp master-password bypass — **keep Live version (no bypass)** |
| `login.aspx` | Tied to UAT login auth wiring — leave Live as-is |
| `Web.config` | Environment-specific (SMTP, DB, `TempMasterPassword`) — **do not overwrite Live** |
| `App_Code/Hyatcalc.cs` | Live has newer 24-Mar-26 charge update; UAT would regress |
| `Hyat/Reports/HyatSuperiorIA.rdlc` | Keep Live charge wording / layout |
| `.vs/**` | IDE local config |

---

## Known follow-ups (not in this push)

1. Bonus recapture still needs Declaration EN/AR (pages 5–6) wording; encashment page footnote under table may still need completion.
2. Surrender charge `%` scale issue is **DB / data** (`SurrenderCharge.rate`), not fixed by this code port — verify Live vs UAT DB separately.

---

## Pre-push checklist

- [ ] Copy listed files into Live folder
- [ ] Create / update git branch `live` without login bypass
- [ ] Commit production-ready changes
- [ ] Push `origin live`
- [ ] Write post-push confirmation MD

---

*Status: prepared — apply & push next.*
