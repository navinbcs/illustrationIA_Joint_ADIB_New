# Idikhar Plus (IP2) — UAT Defect Analysis & Live vs UAT Code Comparison

**Date:** 31 Jul 2026  
**Product:** Idikhar Plus (IP2)  
**Scope:** Bonus recapture statement (pages 5, 6, 9) and incorrect surrender / encashment charges in UAT  
**Code paths compared:**
- **Live:** `C:\data\coderlab\salama\live_code\illustrationIA_Joint_ADIB_New`
- **UAT / workspace:** `C:\data\coderlab\salama\illustrationIA_Joint_ADIB_New`

---

## 1. Executive summary

| # | UAT finding | Root cause | Live vs UAT code |
|---|-------------|------------|------------------|
| 1 | Bonus recapture statement missing on Declaration (EN/AR) and Encashment summary (pages 5, 6, 9) | Text never present on Declaration; encashment page may show year-1 `*` without footnote | Live also lacks the note. UAT workspace has **partial WIP only** |
| 2 | Surrender / encashment charge % incorrect (e.g. **3,190%** instead of **31.90%**) | Rate scale issue: DB `SurrenderCharge.rate` vs code `rate × 100` display | **Identical** surrender logic in Live and UAT — not a code delta between environments |

---

## 2. Defect A — Missing bonus recapture statement

### 2.1 Business expectation

Pages **5** (Declaration English), **6** (Declaration Arabic), and **9** (Encashment summary) should disclose that year-1 encashment value is net of upfront bonus because the bonus is fully recaptured in the first year.

**Sample English wording (WIP / business sample):**

> \* The actual encashment value will be net of any upfront bonus in the first year as upfront bonus is fully recaptured in the first year

### 2.2 Evidence from UAT PDF / screenshot

- Encashment details table shows year-1 illustrative value with asterisk: **46,516\***
- No corresponding footnote text under the encashment table
- Declaration EN / AR sheets have no bonus-recapture bullet

### 2.3 Code status

| Location | Live | UAT workspace (`feature/idikhar-ip2-encashment-note`) |
|----------|------|--------------------------------------------------------|
| Declaration EN (“I understand that…”) | Missing | Still missing |
| Declaration AR | Missing | Still missing |
| Encashment summary footnote under table | Missing | Year-1 `*` added; **footnote textbox under encashment table still incomplete / not on Declaration** |
| Fund-growth tables | No note | `EncashmentNote` parameter + footnote textboxes added (FAB/ADIB only) |

**Relevant UAT WIP:**
- `Idikhar\Idikhar_webillustrate.aspx.cs` — sets `parameters[21] = EncashmentNote` when `disb_uid` is FAB or ADIB
- `Idikhar\IdikharReport\IdikharPlusIA.rdlc` — year-1 CSV appends `*`; note textboxes on fund-growth sections

### 2.4 Recommended fix

1. Add English bonus-recapture statement to Declaration (page 5).
2. Add Arabic equivalent to Declaration (page 6).
3. Ensure Encashment Details sheet (page 9) shows both year-1 `*` **and** the footnote under the table.
4. Confirm wording with business; deploy UAT then Live.

---

## 3. Defect B — Incorrect surrender / encashment charges

### 3.1 Screenshot schedule (UAT)

| Plan year | Shown (incorrect) | Expected (correct scale) |
|-----------|-------------------|--------------------------|
| 1 | 3,190% | 31.90% |
| 2 | 2,830% | 28.30% |
| 3 | 2,480% | 24.80% |
| 4 | 2,130% | 21.30% |
| 5 | 1,770% | 17.70% |
| 6 | 1,420% | 14.20% |
| 7 | 1,060% | 10.60% |
| 8 | 710% | 7.10% |
| 9 | 350% | 3.50% |
| 10 | 0% | 0% |

Values are consistently **100× too large** (decimal point shifted two places).

Encashment deduction amounts (e.g. year 1 **47,880** including fee) are internally consistent with the same wrong scale applied as a multiplier of annual contribution.

Illustrative encashment values declining sharply (46,516 → 887 by year 8) are a knock-on effect of inflated deductions.

### 3.2 How the application builds these figures

**Calculation** (`App_Code\Idikharcalc.cs`) — same in Live and UAT:

```csharp
surrenderCharge = rate * v_prem * v_freq;
surr_rate = rate * 100;   // for display
```

Code assumes `SurrenderCharge.rate` is a **decimal fraction** (e.g. `0.3190` for 31.90%).

**Display** (`Idikhar\Idikhar_webillustrate.aspx.cs`) — same in Live and UAT:

```csharp
// Declaration / charges schedule
PlanPer = SurrenderRate.ToString("#,##0") + "%";

// Encashment details % column
prem_paid = SurrenderRate.ToString("#,##0") + "%";
fund     = Mortality (surrender charge + fee);
csv      = Encashment value;
```

### 3.3 Root cause

If UAT DB stores rates as **percentage points** (`31.90`) instead of fractions (`0.3190`):

| Step | Result |
|------|--------|
| Display: `31.90 × 100` | `3190` → formatted as **3,190%** |
| Amount: `31.90 × annual contribution + fee` | Matches inflated deduction column |

**Conclusion:** Wrong charges are a **data scale / environment** issue (or double conversion if rates are already percent), **not** a Live-vs-UAT application code difference. `Idikharcalc.cs` is identical in both trees.

### 3.4 Recommended verification

Run on **Live DB** and **UAT DB**:

```sql
SELECT Term, PolicyYear, rate
FROM SurrenderCharge
ORDER BY Term, PolicyYear;
```

| If year-1 `rate` is… | Interpretation |
|----------------------|----------------|
| `0.3190` (approx.) | Data correct for current code — investigate other cause |
| `31.90` (approx.) | **UAT data wrong** for current code — fix rates to decimal fractions |
| Correct in Live, wrong in UAT | Align UAT `SurrenderCharge` to Live |

### 3.5 Recommended fix

1. Confirm expected schedule with actuarial / product (31.90%, 28.30%, …, 0%).
2. Correct UAT `SurrenderCharge.rate` to decimal fractions **or** adjust code if product intentionally stores percentages (do not do both).
3. Re-run IP2 illustration and verify Declaration schedule + Encashment Details % and amounts.
4. Re-check illustrative CSV trend after rates are fixed.

---

## 4. Live vs UAT — full code comparison

**14 source files differ** (excluding backups / bin / obj).

### 4.1 Idikhar Plus — surrender & bonus (critical)

| File | Live | UAT / workspace |
|------|------|-----------------|
| `App_Code\Idikharcalc.cs` | Baseline | **Identical** — no diff |
| Surrender % formula (`rate × 100`, `"#,##0"%`) | Present | Same |
| `EncashmentNote` / bonus recapture | **Absent** | **Added** (WIP) |
| Year-1 `*` on CSV | No | Yes (when note set) |
| Report param `Percent` | `"x"` | `"IP2"` |
| Live RDLC titles | Already hardcode **IP2** on illustration / encashment / charge summary | Same product coding in titles |

### 4.2 Other differing files (UAT ahead or env-specific)

| File | Nature of UAT change vs Live |
|------|------------------------------|
| `Idikhar\Default.aspx.cs` | FAB: lock contribution term = plan term |
| `Idikhar\Idikhar_webillustrate.aspx.cs` | `EncashmentNote` + `Percent=IP2` |
| `Idikhar\IdikharReport\IdikharPlusIA.rdlc` | Encashment note parameter / `*` / footnotes on fund-growth |
| `Idikhar\result.aspx.cs` | Jet OLEDB from `Web.config` connection string |
| `IdikharSecure\IdikharSecure.aspx.cs` | FAB PPT lock; IPS2-S single premium term = 1 |
| `login.aspx` / `login.aspx.cs` | Temp master-password bypass (**UAT only — do not promote to Live**) |
| `Web.config` | Environment / app settings differences |
| `packages.config` | ReportViewer NuGet packages |
| `Savings\Default.aspx.cs` | Error if no savings plans for user |
| `Hyat\Hyat_webillustrate.aspx.cs` | Jet OLEDB from config |
| `App_Code\Hyatcalc.cs` | Hyat charge / allocation parameter differences |
| `Hyat\Reports\HyatSuperiorIA.rdlc` | Charge text differences (e.g. FMC / admin charge wording) |

---

## 5. Actions / next steps

| Priority | Action | Owner |
|----------|--------|--------|
| P1 | Query Live vs UAT `SurrenderCharge` and align UAT rates to decimal fractions if needed | DB / Dev |
| P1 | Complete bonus recapture on Declaration EN + AR (pages 5–6) and Encashment footnote (page 9) | Dev |
| P2 | UAT retest IP2 PDF: schedule %, deduction amounts, year-1 `*` + footnote | QA |
| P3 | Merge completed IP2 note work to `dev`; do **not** promote temp login bypass to Live | Dev |
| P3 | After UAT sign-off, deploy note + any rate fix path to Live | Release |

---

## 6. References

- Report: `Idikhar\IdikharReport\IdikharPlusIA.rdlc`
- Illustration code-behind: `Idikhar\Idikhar_webillustrate.aspx.cs`
- Calc engine: `App_Code\Idikharcalc.cs`
- Active branch (workspace): `feature/idikhar-ip2-encashment-note`
- Related status: `HOD_Status_Report_FAB_Relaunch.md` (item: IP2 encashment / year-1 footnote)

---

*Document generated from code comparison Live vs UAT workspace and UAT screenshot analysis (31 Jul 2026).*
