# Live branch — Post-push confirmation

**Date:** 02 Aug 2026  
**Branch:** `live`  
**Remote:** `origin/live`  
**Commit:** `0398d2d` — *Prepare live branch: IP2 encashment note without UAT login bypass.*  
**PR link (optional):** https://github.com/navinbcs/illustrationIA_Joint_ADIB_New/pull/new/live

---

## Push result

| Item | Status |
|------|--------|
| Git branch `live` created from `main` (`1b42369`) | Done |
| Commit `0398d2d` created | Done |
| Pushed to `origin/live` | **Done** |
| Live folder updated | `C:\data\coderlab\salama\live_code\illustrationIA_Joint_ADIB_New` |
| Pre-push folder backup | `_backup_before_uat_port_20260802_090042` under Live folder |

---

## What was included in the push

| File | Change |
|------|--------|
| `Idikhar/Idikhar_webillustrate.aspx.cs` | `EncashmentNote` for FAB/ADIB; `Percent=IP2` |
| `Idikhar/IdikharReport/IdikharPlusIA.rdlc` | Year-1 `*`; `EncashmentNote` parameter / footnotes |
| `login.aspx.cs` | **Removed** temp master-password bypass |
| `Web.config` | **Removed** `TempMasterPassword` appSetting |
| `LIVE_PRE_PUSH_Change_List.md` | Pre-push documentation |

**Already on `main` (hence already on `live` base — no extra commit needed):**
- `Idikhar/Default.aspx.cs` — FAB PPT = term
- `IdikharSecure/IdikharSecure.aspx.cs` — FAB IPS2 / IPS2-S rules
- `Idikhar/result.aspx.cs` — Jet OLEDB from config
- `Savings/Default.aspx.cs` — no-plans error
- `Hyat/Hyat_webillustrate.aspx.cs` — Jet OLEDB from config
- `packages.config` — ReportViewer packages

Those files were also copied into the Live folder so the filesystem deploy copy matches.

---

## Explicitly excluded (as requested)

| Item | Action |
|------|--------|
| Temp master-password login bypass | **Not** promoted — removed from `live` |
| Live `Web.config` connection/SMTP overwrite | Live folder `Web.config` left unchanged |
| `App_Code/Hyatcalc.cs` | Kept Live’s newer 24-Mar-26 charges (not overwritten by UAT) |
| `Hyat/Reports/HyatSuperiorIA.rdlc` | Kept Live version |

---

## Live folder note

Live path is **not** a git repo. Code was:
1. Copied into the Live folder for deploy use  
2. Committed and pushed on git branch `live` for remote tracking  

---

## Remaining open items (not in this push)

1. Declaration EN/AR (pages 5–6) still need full bonus-recapture statements.  
2. Encashment summary (page 9) footnote under the table may still need completion.  
3. Surrender charge `%` scale — verify/fix `SurrenderCharge` **DB data** separately (code same Live/UAT).

---

## Verify after deploy

```text
git fetch origin
git log origin/live -1 --oneline
# Expect: 0398d2d Prepare live branch: IP2 encashment note without UAT login bypass.
```

- Login must **not** accept any TempMasterPassword.  
- FAB/ADIB IP2 PDF: year-1 encashment value shows `*` and note (where wired).  
- FAB Idikhar / Idikhar Secure PPT rules still work.

---

*Post-push record for `origin/live` @ 0398d2d.*
