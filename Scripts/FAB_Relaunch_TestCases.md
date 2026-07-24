# FAB Relaunch – Illustration Portal Test Cases

**Application:** Illustration Portal (Joint ADIB / FAB)  
**Bank under test:** FAB (`disb_uid` / `tblauth_bank_name` = `fab`)  
**Environment:** IllustrationUAT  
**Test user example:** `ziad.boumerhy@fgb.ae` (must be Approved + not Locked)

---

## Preconditions (all cases)

| # | Precondition |
|---|---|
| P1 | FAB user can log in (Membership `IsApproved=1`, `IsLockedOut=0`) |
| P2 | `tbl_illust_auth.tblauth_bank_name` = `fab` for test user |
| P3 | `Bank_Master` has `username=fab` |
| P4 | `Bank_Project_Master` has Project_Ids **1–5** for `fab` |
| P5 | Hyat: `Hyat_product_master` ID=3 LIFELONG SUPERIOR / LULPS / Status=1; granted in `Hyat_Product_user_master` to `fab` |
| P6 | Code deploy includes FAB Idikhar PPT=term and Secure fixed SA rules |

---

## TC-01 – FAB Login

| Field | Detail |
|---|---|
| **ID** | TC-01 |
| **Title** | FAB user can log in successfully |
| **Priority** | High |
| **Type** | Functional |
| **Steps** | 1. Open portal login page<br>2. Enter FAB user email + password<br>3. Complete captcha if shown<br>4. Click Login |
| **Expected** | User lands on Main page; session bank is FAB; no invalid credentials / lockout message |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-02 – Main page product visibility

| Field | Detail |
|---|---|
| **ID** | TC-02 |
| **Title** | FAB Main page shows required product modules |
| **Priority** | High |
| **Type** | Functional |
| **Steps** | 1. Login as FAB<br>2. Observe Main page product links/images |
| **Expected** | All of the following are visible/clickable:<br>1. Single Contribution / **Wealth Plus**<br>2. Whole of Life / **Lifelong Superior**<br>3. Term / **Hemaya Plus**<br>4. Savings / **Idikhar Plus**<br>5. **Idikhar Plus Secure** |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-03 – Lifelong Superior plan available

| Field | Detail |
|---|---|
| **ID** | TC-03 |
| **Title** | Lifelong Superior appears in Whole of Life plan list |
| **Priority** | High |
| **Type** | Functional |
| **Steps** | 1. Login as FAB<br>2. Open Whole of Life module<br>3. Open Plan Type dropdown |
| **Expected** | **LIFELONG SUPERIOR** is listed and selectable |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-04 – Lifelong Superior illustration generation

| Field | Detail |
|---|---|
| **ID** | TC-04 |
| **Title** | Generate Lifelong Superior illustration PDF |
| **Priority** | High |
| **Type** | End-to-end |
| **Steps** | 1. Select LIFELONG SUPERIOR<br>2. Enter valid Name, DOB/Age, Gender, Nationality<br>3. Enter valid Contribution / Frequency / Sum Cover<br>4. Save / Generate illustration |
| **Expected** | Illustration generates without error; report/product name reflects Lifelong Superior (LULPS / LS2) |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-05 – Idikhar Plus: Contribution Term equals Plan Term (FAB)

| Field | Detail |
|---|---|
| **ID** | TC-05 |
| **Title** | Idikhar Plus – PPT locked to Plan Term for FAB |
| **Priority** | High |
| **Type** | Business rule |
| **Steps** | 1. Open Idikhar Plus<br>2. Note Plan Term (e.g. 10)<br>3. Check Contribution Term value and whether editable<br>4. Change Plan Term to 15<br>5. Check Contribution Term again |
| **Expected** | Contribution Term always equals Plan Term; control is disabled/locked; no shorter PPT options |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-06 – Idikhar Plus: generate with equal terms

| Field | Detail |
|---|---|
| **ID** | TC-06 |
| **Title** | Idikhar Plus illustration with Plan Term = PPT |
| **Priority** | High |
| **Type** | End-to-end |
| **Steps** | 1. Open Idikhar Plus as FAB<br>2. Set Plan Term = 12 (Contribution Term must become 12)<br>3. Enter valid contribution, SA, customer details<br>4. Generate illustration |
| **Expected** | Illustration succeeds; stored/report Contribution Term = Plan Term |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-07 – Idikhar Plus Secure: fixed Sum Cover AED

| Field | Detail |
|---|---|
| **ID** | TC-07 |
| **Title** | Idikhar Plus Secure – SA fixed at 5,000 AED for FAB |
| **Priority** | High |
| **Type** | Business rule |
| **Steps** | 1. Open Idikhar Plus Secure<br>2. Set currency = AED<br>3. Observe Sum Cover<br>4. Try to change Sum Cover (if field allows typing) |
| **Expected** | Sum Cover = **5,000** AED; field disabled or value forced back to 5,000; riders unavailable at this SA |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-08 – Idikhar Plus Secure: fixed Sum Cover USD

| Field | Detail |
|---|---|
| **ID** | TC-08 |
| **Title** | Idikhar Plus Secure – SA fixed at 1,362 USD for FAB |
| **Priority** | High |
| **Type** | Business rule |
| **Steps** | 1. Open Idikhar Plus Secure<br>2. Switch currency to USD<br>3. Observe Sum Cover |
| **Expected** | Sum Cover = **1,362** USD; not editable to higher/lower custom values |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-09 – Idikhar Plus Secure: Contribution Term equals Plan Term

| Field | Detail |
|---|---|
| **ID** | TC-09 |
| **Title** | Idikhar Plus Secure – PPT locked to Plan Term for FAB |
| **Priority** | High |
| **Type** | Business rule |
| **Steps** | 1. Open Idikhar Plus Secure<br>2. Change Plan Term (e.g. 8 → 20)<br>3. Observe Contribution Term |
| **Expected** | Contribution Term always equals selected Plan Term; locked/disabled |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-10 – Idikhar Plus Secure: full illustration

| Field | Detail |
|---|---|
| **ID** | TC-10 |
| **Title** | Generate Idikhar Plus Secure illustration (FAB rules) |
| **Priority** | High |
| **Type** | End-to-end |
| **Steps** | 1. Currency AED, SA=5000 (fixed)<br>2. Plan Term = Contribution Term (e.g. 10)<br>3. Enter valid contribution + customer data<br>4. Generate |
| **Expected** | Illustration generates successfully with fixed SA and equal terms |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-11 – Wealth Plus available and generates

| Field | Detail |
|---|---|
| **ID** | TC-11 |
| **Title** | Wealth Plus plan available for FAB |
| **Priority** | Medium |
| **Type** | Functional / E2E |
| **Steps** | 1. Open Single Contribution / Savings module<br>2. Confirm Wealth Plus in plan list<br>3. Enter valid data and generate |
| **Expected** | Wealth Plus selectable; illustration generates |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | *Blocked if `tbl_usr_prod` grant missing* |

---

## TC-12 – Hemaya Plus available and generates

| Field | Detail |
|---|---|
| **ID** | TC-12 |
| **Title** | Hemaya Plus plan available for FAB |
| **Priority** | Medium |
| **Type** | Functional / E2E |
| **Steps** | 1. Open Term Plans module<br>2. Confirm HEMAYA PLUS in plan list<br>3. Enter valid data and generate |
| **Expected** | Hemaya Plus selectable; illustration generates |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | *Blocked if `Term_Product_user_master` grant missing* |

---

## TC-13 – Non-FAB regression (Idikhar PPT flexibility)

| Field | Detail |
|---|---|
| **ID** | TC-13 |
| **Title** | Non-FAB bank still allows PPT ≠ Plan Term on Idikhar (if applicable) |
| **Priority** | Medium |
| **Type** | Regression |
| **Steps** | 1. Login as non-FAB bank (e.g. ADIB) that has Idikhar<br>2. Open Idikhar Plus<br>3. Set Plan Term = 20<br>4. Check Contribution Term options |
| **Expected** | Non-FAB still gets normal PPT range (shorter options allowed); FAB-only lock not applied |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked ☐ N/A |
| **Actual / Notes** | |

---

## TC-14 – Non-FAB regression (Secure SA not forced)

| Field | Detail |
|---|---|
| **ID** | TC-14 |
| **Title** | Non-FAB Idikhar Secure can use higher SA (if previously allowed) |
| **Priority** | Medium |
| **Type** | Regression |
| **Steps** | 1. Login as non-FAB with Idikhar Secure access<br>2. Open Idikhar Plus Secure<br>3. Attempt SA above 5,000 AED / 1,362 USD per existing rules |
| **Expected** | Existing non-FAB SA rules still apply (not forced fixed-only like FAB) |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked ☐ N/A |
| **Actual / Notes** | |

---

## TC-16 – Wealth Plus DOB year list covers ages 18–70

| Field | Detail |
|---|---|
| **ID** | TC-16 |
| **Title** | Wealth Plus DOB year list covers ages 18–70 |
| **Priority** | High |
| **Type** | Functional |
| **Steps** | 1. Open Savings / Wealth Plus<br>2. Open Year dropdown<br>3. Confirm min year = current year − 71 and max year = current year − 18<br>4. Select a DOB that yields age 18<br>5. Select a DOB that yields age 70 |
| **Expected** | Year list is dynamic (not hardcoded 1946–2004); ages 18 and 70 are selectable; Age shows Last Birthday age |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## TC-17 – Wealth Plus DOB month default and age validation

| Field | Detail |
|---|---|
| **ID** | TC-17 |
| **Title** | Wealth Plus DOB month default and age validation |
| **Priority** | Medium |
| **Type** | Functional |
| **Steps** | 1. Open Savings / Wealth Plus on first load<br>2. Confirm Month default is Jan<br>3. Select a DOB with age under 18 or over 70 |
| **Expected** | Month defaults to Jan; error *"Age cannot be more than 70 or less than 18"*; Day resets to 1 and Year to 1980; Generate disabled until age is 18–70 |
| **Status** | ☐ Pass ☐ Fail ☐ Blocked |
| **Actual / Notes** | |

---

## Execution summary

| ID | Title | Priority | Result | Tester | Date |
|---|---|---|---|---|---|
| TC-01 | FAB Login | High | | | |
| TC-02 | Main product visibility | High | | | |
| TC-03 | Lifelong Superior listed | High | | | |
| TC-04 | Lifelong Superior generate | High | | | |
| TC-05 | Idikhar PPT = term | High | | | |
| TC-06 | Idikhar generate | High | | | |
| TC-07 | Secure SA AED 5000 | High | | | |
| TC-08 | Secure SA USD 1362 | High | | | |
| TC-09 | Secure PPT = term | High | | | |
| TC-10 | Secure generate | High | | | |
| TC-11 | Wealth Plus | Medium | | | |
| TC-12 | Hemaya Plus | Medium | | | |
| TC-13 | Non-FAB Idikhar regression | Medium | | | |
| TC-14 | Non-FAB Secure regression | Medium | | | |
| TC-15 | IPS2-S Single for FAB | High | | | |
| TC-16 | Wealth Plus DOB year 18–70 | High | | | |
| TC-17 | Wealth Plus DOB month/age | Medium | | | |

**Overall result:** ☐ Pass ☐ Fail  
**Sign-off:** __________________  **Date:** __________
