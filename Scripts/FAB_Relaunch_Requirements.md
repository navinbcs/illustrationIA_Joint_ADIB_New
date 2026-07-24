# FAB Illustration Portal Relaunch – Requirements Document

| Field | Value |
|---|---|
| **Document title** | FAB Agreement Relaunch – Illustration Portal Configuration |
| **Product / system** | Salama Illustration Portal (Joint ADIB / FAB) |
| **Version** | 1.1 |
| **Date** | 24 July 2026 |
| **Status** | Draft for implementation / UAT |
| **Distributor** | FAB (`disb_uid` / `tblauth_bank_name` = `fab`) |

---

## 1. Purpose

Relaunch the FAB bancassurance agreement by configuring the illustration portal so FAB users can quote the agreed products, with product-specific business restrictions for Idikhar Plus and Idikhar Plus Secure.

---

## 2. Scope

### 2.1 In scope
- Enable listed products for FAB distributor users
- Enforce plan-term / premium-payment-term and sum-cover rules as specified
- Support applicable plan codes for FAB illustrations and reports
- UAT verification on IllustrationUAT

### 2.2 Out of scope (unless later agreed)
- New actuarial rate tables / calc engine redesign
- New product development beyond existing modules
- Non-FAB bank behaviour changes (rules are FAB-specific unless stated otherwise)

---

## 3. Actors / users

| Actor | Description |
|---|---|
| FAB advisor / user | Logs in with Membership account mapped to bank `fab` |
| Portal admin / DBA | Maintains bank, product entitlements, and user auth |
| UAT tester | Executes test cases against configured environment |

---

## 4. Functional requirements

### 4.1 Product enablement

| Req ID | Requirement | Priority |
|---|---|---|
| **FR-01** | The portal shall allow FAB users to access and generate illustrations for **LIFELONG SUPERIOR**. | Must |
| **FR-02** | The portal shall allow FAB users to access and generate illustrations for **IDIKHAR PLUS**. | Must |
| **FR-03** | The portal shall allow FAB users to access and generate illustrations for **IDIKHAR PLUS SECURE**. | Must |
| **FR-04** | The portal shall allow FAB users to access and generate illustrations for **WEALTH PLUS**. | Must |
| **FR-05** | The portal shall allow FAB users to access and generate illustrations for **HEMAYA PLUS**. | Must |
| **FR-06** | FAB Main page shall expose the corresponding modules for the five products above (Projects / modules 1–5 as applicable). | Must |

### 4.2 Applicable plan codes for FAB

New FAB distributor shall support the following plan codes:

| Plan Code | Plan Name | Module / notes |
|---|---|---|
| **LS2** | Lifelong Superior | Whole of Life / Hyat |
| **IP2** | Idikhar Plus | Idikhar |
| **IPS2** | Idikhar Plus Secure | Idikhar Secure (regular premium) |
| **IPS2-S** | Idikhar Plus Secure – Single Premium | Idikhar Secure (single contribution) |
| **WP2** | Wealth Plus | Savings (age-based report variant) |
| **WP2+** | Wealth Plus (variant) | Savings (age-based report variant) |
| **HEM3** | Hemaya Plus | Term |
| **HEM3-S** | Hemaya Plus – Single | Term |
| **HEM3-JR** | Hemaya Plus – Joint Life | Term |
| **HEM4** | Hemaya Plus (PPT ≠ plan term variant) | Term |

| Req ID | Requirement | Priority |
|---|---|---|
| **FR-07** | Illustrations generated for FAB shall use / display the applicable plan codes listed above according to product and case options (frequency, age, joint life, etc.). | Must |
| **FR-08** | Where the portal uses internal calc codes (e.g. `LULPS`, `SP+`, `WPT`, `LTP+`), report output for FAB shall still present the marketing plan codes (**LS2**, **IP2**, **IPS2**, **IPS2-S**, **WP2**, **WP2+**, **HEM3**, **HEM3-S**, **HEM3-JR**, **HEM4**) as applicable. | Must |

### 4.3 Business restrictions

| Plan Code | Plan Name | Restriction |
|---|---|---|
| **IP2** | Idikhar Plus | Plan term must equal premium payment term (contribution term) |
| **IPS2** | Idikhar Plus Secure | Plan term must equal premium payment term **and** sum cover fixed at **5,000 AED** or **1,362 USD** |
| **IPS2-S** | Idikhar Plus Secure – Single Premium | Sum cover fixed at **5,000 AED** or **1,362 USD** |

| Req ID | Requirement | Priority |
|---|---|---|
| **FR-09** | For FAB **Idikhar Plus (IP2)**, the system shall only allow cases where **Plan Term = Premium Payment Term**. Contribution term shall be locked to plan term (no shorter PPT options). | Must |
| **FR-10** | For FAB **Idikhar Plus Secure (IPS2)**, the system shall only allow cases where **Plan Term = Premium Payment Term**. | Must |
| **FR-11** | For FAB **Idikhar Plus Secure (IPS2)**, Sum Cover shall be fixed at **5,000 AED** when currency is AED, and **1,362 USD** when currency is USD. User shall not be able to select other sum cover amounts. | Must |
| **FR-12** | For FAB **Idikhar Plus Secure – Single Premium (IPS2-S)**, Sum Cover shall be fixed at **5,000 AED** or **1,362 USD** (by currency). | Must |
| **FR-13** | FAB users shall be able to create **IPS2-S** (single premium) illustrations with the fixed sum cover rule applied. | Must |
| **FR-14** | At fixed low sum cover (5,000 AED / 1,362 USD), existing rider-disable behaviour for Idikhar Secure shall remain in effect. | Must |

### 4.4 Authentication / distributor setup

| Req ID | Requirement | Priority |
|---|---|---|
| **FR-15** | FAB users shall authenticate via portal Membership and resolve to distributor code **`fab`** via `tbl_illust_auth.tblauth_bank_name`. | Must |
| **FR-16** | `Bank_Master` shall contain FAB (`username = fab`) so Main page and product entitlements resolve correctly. | Must |
| **FR-17** | Product entitlements for FAB shall be maintained in the relevant master/user tables (`Bank_Project_Master`, `Hyat_Product_user_master`, `Term_Product_user_master`, `tbl_usr_prod`, as applicable). | Must |

### 4.5 Wealth Plus (Savings) – Date of Birth

Wealth Plus (`/Savings/default.aspx`) uses Day / Month / Year dropdowns. Age must be **18–70** (last birthday). Year list must stay aligned with that band every calendar year.

| Req ID | Requirement | Priority |
|---|---|---|
| **FR-18** | On Wealth Plus (Savings), the Date of Birth **Year** dropdown shall be populated dynamically as **(current year − 71) through (current year − 18)** so ages **18–70** remain selectable (including birthday edge years). Hardcoded ranges (e.g. 1946–2004) shall not be used. | Must |
| **FR-19** | On Wealth Plus (Savings), the Date of Birth **Month** dropdown default shall be **`Jan`** (matching `MMM` list values). Using numeric `"1"` is invalid and shall not be used. | Must |
| **FR-20** | Age outside **18–70** shall show *"Age cannot be more than 70 or less than 18"*, reset DOB to a valid default (Day `1`, Year `1980`), and disable Generate until age is valid. | Must |

---

## 5. Non-functional requirements

| Req ID | Requirement | Priority |
|---|---|---|
| **NFR-01** | FAB-specific restrictions (FR-09 to FR-13) shall not change behaviour for other distributors unless explicitly approved. | Must |
| **NFR-02** | Configuration shall be applied on IllustrationUAT first, then promoted to Production after UAT sign-off. | Must |
| **NFR-03** | Existing calculation engines may be reused; no unexplained calc differences versus current product maths for equivalent inputs. | Must |

---

## 6. Data / configuration requirements

| Req ID | Requirement |
|---|---|
| **DR-01** | Grant FAB `Bank_Project_Master` Project_Ids **1–5** (Wealth, Whole of Life, Term, Idikhar Plus, Idikhar Secure). |
| **DR-02** | Grant Lifelong Superior (Hyat product id **3** / `LULPS` / report **LS2**) in `Hyat_Product_user_master` for `fab`. |
| **DR-03** | Grant Hemaya Plus in `Term_Product_user_master` for FAB (supports HEM3 / HEM3-S / HEM3-JR / HEM4 variants as designed). |
| **DR-04** | Grant Wealth Plus (`WPT`) in `tbl_usr_prod` for FAB (supports WP2 / WP2+ report variants). |
| **DR-05** | Idikhar Plus / Idikhar Secure require module access (Project 4 & 5); no separate product-user master rows. |
| **DR-06** | FAB test/production users must be Approved and not Locked in `aspnet_Membership`. |

---

## 7. Acceptance criteria

| AC ID | Criteria |
|---|---|
| **AC-01** | FAB login succeeds and Main shows the five required product modules. |
| **AC-02** | Lifelong Superior illustration generates with plan code **LS2**. |
| **AC-03** | Idikhar Plus (IP2): Contribution Term cannot differ from Plan Term; illustration generates. |
| **AC-04** | Idikhar Plus Secure (IPS2): Contribution Term = Plan Term; SA fixed 5,000 AED / 1,362 USD; illustration generates. |
| **AC-05** | Idikhar Plus Secure Single (IPS2-S): Single premium path available for FAB; SA fixed 5,000 AED / 1,362 USD; illustration generates. |
| **AC-06** | Wealth Plus illustration generates with **WP2** or **WP2+** as applicable. |
| **AC-07** | Hemaya Plus illustration generates with applicable **HEM3 / HEM3-S / HEM3-JR / HEM4** codes. |
| **AC-08** | Non-FAB banks retain previous Idikhar / Secure behaviour (no unintended regression). |
| **AC-09** | Wealth Plus DOB Year list spans (current year − 71)…(current year − 18); ages 18 and 70 are selectable; Month defaults to Jan; invalid age shows error and blocks Generate. |

---

## 8. Traceability – requirements to test cases

| Requirement | Test case(s) |
|---|---|
| FR-01, FR-06, DR-02 | TC-02, TC-03, TC-04 |
| FR-02, FR-09 | TC-05, TC-06 |
| FR-03, FR-10, FR-11, FR-14 | TC-07, TC-08, TC-09, TC-10 |
| FR-04, DR-04 | TC-11 |
| FR-05, DR-03 | TC-12 |
| FR-12, FR-13 (IPS2-S) | TC-15 |
| FR-07, FR-08 (IP2) | TC-06 (verify IP2 on report) |
| FR-15, FR-16 | TC-01 |
| FR-18, FR-19, FR-20 | TC-16, TC-17 |
| NFR-01 | TC-13, TC-14 |

Test case files:
- `Scripts/FAB_Relaunch_TestCases.md`
- `Scripts/FAB_Relaunch_TestCases.csv`

---

## 9. Open decisions / assumptions

| # | Item | Assumption / decision needed |
|---|---|---|
| 1 | **IPS2-S for FAB** | **Resolved** — Single frequency enabled for FAB; SA fixed; contribution term = 1; report uses IPS2-S. |
| 2 | **IP2 on PDF** | **Resolved** — Idikhar Plus report `Percent` parameter set to **IP2**. |
| 3 | **Hemaya variants** | Assumed all of HEM3, HEM3-S, HEM3-JR, HEM4 allowed once Hemaya Plus granted. |
| 4 | **WP2 vs WP2+** | Assumed existing age-based report split; no separate product master rows. |
| 5 | Target DB | App config points to **IllustrationUAT**; entitlements must be applied on the DB the portal actually uses. |

---

## 10. Implementation checklist (summary)

| Area | Status |
|---|---|
| FAB auth / Bank_Master | Configured (verify per environment) |
| Lifelong Superior (LS2) seed + grant | Done (script applied on target DB) |
| Idikhar Plus PPT = term (FAB) | Done in code |
| Idikhar Secure PPT = term + fixed SA (FAB) | Done in code |
| IPS2-S (Single) + fixed SA for FAB | **Done in code** (Single re-enabled; cterm=1; SA fixed) |
| Idikhar Plus report plan code **IP2** | **Done in code** (`Percent=IP2`) |
| Wealth Plus DB grant (WP2 / WP2+) | **Run** `Scripts/FAB_Grant_Wealth_Hemaya.sql` |
| Hemaya Plus DB grant (HEM*) | **Run** `Scripts/FAB_Grant_Wealth_Hemaya.sql` |
| Wealth Plus DOB year range 18–70 + Month default Jan | **Done in code** (`Savings/Default.aspx.cs`) |
| UAT execution & sign-off | **Remaining** (TC-01–17) |

---

## 11. Approvals

| Role | Name | Signature | Date |
|---|---|---|---|
| Business owner | | | |
| IT / Portal owner | | | |
| UAT lead | | | |

---

*End of document*
