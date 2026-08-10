# Production Deploy — FAB Relaunch (One Page)

**Branch:** `live`  
**Date:** 10 Aug 2026  
**Do not overwrite:** `Web.config`, `login.aspx`, `login.aspx.cs`, `App_Code/Hyatcalc.cs`, `Hyat/Reports/HyatSuperiorIA.rdlc`

---

## 1) Backup (mandatory)

- Backup Production SQL database
- Backup current IIS application folder

---

## 2) Application files — copy these only

```
Idikhar\Default.aspx.cs
IdikharSecure\IdikharSecure.aspx.cs
Idikhar\Idikhar_webillustrate.aspx.cs
Idikhar\IdikharReport\IdikharPlusIA.rdlc
App_Code\PdfMerge.cs
IdikharSecure\IdikharSecure_webillustrate_ADIB.aspx.cs
Idikhar\result.aspx.cs
Hyat\Hyat_webillustrate.aspx.cs
Savings\Default.aspx.cs
```

Then recycle IIS / app pool.

---

## 3) Database — run in this order (Production DB)

| Step | Script | Purpose |
|------|--------|---------|
| 1 | `Scripts\FAB_Relaunch_Product_Entitlement.sql` | Enable FAB modules 1–5 + Lifelong / Hemaya / Wealth grants |
| 2 | `Scripts\FAB_Seed_Hyat_LifelongSuperior.sql` | **Only if** Lifelong Superior missing |
|    | or `Scripts\FAB_Fix_LifelongSuperior.sql` | alternate quick fix |
| 3 | `Scripts\FAB_Seed_HemayaPlus.sql` | **Only if** Hemaya / Term master empty |
| 4 | `Scripts\FAB_Fix_TermPlans_PlanName.sql` | **Only if** Term Plan Name dropdown blank |
| 5 | `Scripts\FAB_Grant_Wealth_Hemaya.sql` | **Only if** Wealth / Hemaya still not listed |
| 6 | `Scripts\FIX_Deduplicate_Membership.sql` | **Only if** login broken (duplicate membership) |
| 7 | `Scripts\FIX_Deduplicate_Products.sql` | **Only if** duplicate Wealth rows in dropdown |

**Do not run** `SQLQuery2*.sql` on Production.

---

## 4) Verify after deploy

```sql
-- FAB modules
SELECT bank, Project_Id FROM Bank_Project_Master WHERE LOWER(bank)='fab' ORDER BY Project_Id;

-- Lifelong
SELECT u.Username, u.Product_Id, h.name FROM Hyat_Product_user_master u
LEFT JOIN Hyat_product_master h ON h.id=u.Product_Id
WHERE UPPER(u.Username)='FAB' OR LOWER(u.Username)='fab';

-- Hemaya
SELECT u.Username, u.Product_Id, t.name FROM Term_Product_user_master u
LEFT JOIN Term_product_master t ON t.id=u.Product_Id
WHERE UPPER(u.Username)='FAB' OR LOWER(u.Username)='fab';

-- Wealth
SELECT u.tblusr_usrid, u.tblprod_id, p.tblproduct_code, p.tblproduct_desc
FROM tbl_usr_prod u
LEFT JOIN tbl_product p ON p.tblproduct_id=u.tblprod_id
WHERE UPPER(u.tblusr_usrid)='FAB' OR LOWER(u.tblusr_usrid)='fab';

-- Surrender scale (expect ~0.3190 not 31.90)
SELECT Term, PolicyYear, rate FROM SurrenderCharge ORDER BY Term, PolicyYear;
```

**UI smoke (login as FAB):**

- [ ] Lifelong Superior (LS2)
- [ ] Idikhar Plus — PPT locked to term; PDF plan code **IP2**; year-1 encashment `*` + note
- [ ] Idikhar Plus Secure — fixed SA; Single (IPS2-S) works
- [ ] Wealth Plus listed
- [ ] Hemaya Plus Plan Name listed
- [ ] Login has **no** master-password bypass
- [ ] Surrender % shows e.g. **31.90%** (not 3,190%)

---

## 5) Rollback

- Restore IIS folder from backup
- Restore SQL backup
- Recycle app pool
