# HOD Status Report — FAB Illustration Portal Relaunch

| Field | Value |
|---|---|
| **Project** | Salama Illustration Portal — FAB Agreement Relaunch |
| **Repository** | `illustrationIA_Joint_ADIB_New` |
| **Period covered** | 21 Jul 2026 – 31 Jul 2026 (engagement to date) |
| **Reporting week** | 28 Jul 2026 – 31 Jul 2026 |
| **Prepared for** | Head of Department |
| **Prepared by** | Development / Portal Team |
| **Report date** | 31 Jul 2026 |
| **Overall status** | **Amber** — Core FAB development largely complete; formal UAT & business sign-off pending |

> **Hours note:** Planned/actual hours below are engineering estimates derived from delivered work and session history. Replace with timesheet figures before formal submission if required.

---

## 1. Executive summary

The FAB bancassurance relaunch requires the illustration portal to enable five products for FAB users, enforce product-specific business rules (Idikhar Plus / Idikhar Plus Secure), and present correct marketing plan codes on reports.

**To date:** project analysis, local/dev environment readiness, requirements & test-case packs, and most FAB functional development are complete. Formal UAT execution and business sign-off remain open. One report enhancement (IP2 encashment note) and residual DB entitlement/seed work are in progress.

| Metric | Value |
|---|---|
| Total planned hours (to date) | **118** |
| Total actual hours (to date) | **112** |
| Variance | **−6 h** (under plan) |
| Tasks completed | **10** |
| Tasks in progress | **4** |
| Awaiting business sign-off | **1 major package** (FAB UAT / relaunch acceptance) |
| Issues reported (to date) | **8** |
| Issues resolved (to date) | **6** |
| Issues open | **2** |
| Support days utilized (reporting week) | **2.0** |

---

## 2. Development

### 2.1 Planned vs. actual hours (all tasks to date)

| # | Workstream / task | Category | Planned (h) | Actual (h) | Variance | Status |
|---|---|---|---:|---:|---:|---|
| 1 | Project analysis & architecture documentation (`PROJECT_ANALYSIS.md`) | Analysis | 8 | 8 | 0 | Completed |
| 2 | Dev environment setup (VS solution, connections, Access MDB, IIS Express / local run) | Environment | 16 | 12 | −4 | Completed |
| 3 | FAB relaunch requirements analysis & scope mapping | Analysis | 12 | 14 | +2 | Completed |
| 4 | UAT / test setup — requirements pack + test cases (TC-01–TC-15) | Testing setup | 8 | 8 | 0 | Completed (pack ready; execution open) |
| 5 | FAB auth / Bank_Master / product entitlement SQL seeding | Development | 10 | 12 | +2 | In progress / verify per env |
| 6 | Idikhar Plus (IP2) — Plan Term = Premium Payment Term (FAB) | Development | 8 | 6 | −2 | Dev complete — UAT pending |
| 7 | Idikhar Plus Secure (IPS2) — PPT = term + fixed SA (5,000 AED / 1,362 USD) | Development | 12 | 10 | −2 | Dev complete — UAT pending |
| 8 | IPS2-S single premium path for FAB | Development | 8 | 8 | 0 | Dev complete — UAT pending |
| 9 | Idikhar Plus report plan code **IP2** | Development | 4 | 3 | −1 | Dev complete — UAT pending |
| 10 | Wealth Plus & Hemaya Plus FAB grants / plan-name seed scripts | Development | 8 | 10 | +2 | In progress |
| 11 | Wealth Plus DOB year range fix (ages 18–70, default month Jan) | Development / Fix | 4 | 4 | 0 | Completed |
| 12 | Git branching workflow (feature → `dev`) & repo hygiene | Process | 2 | 2 | 0 | Completed |
| 13 | IP2 encashment / year-1 footnote note on illustration report | Development | 6 | 4 | −2 | In progress |
| 14 | FAB plan-code scope / residual report alignment | Development | 8 | 6 | −2 | In progress |
| 15 | Deployment package identification (server deploy file list) | Environment / Release | 4 | 5 | +1 | Completed |
| | **TOTAL** | | **118** | **112** | **−6** | |

### 2.2 Hours by category

| Category | Planned (h) | Actual (h) | % of actual |
|---|---:|---:|---:|
| Project analysis | 20 | 22 | 20% |
| Dev environment & release prep | 20 | 17 | 15% |
| Testing setup (docs / cases) | 8 | 8 | 7% |
| Feature development & fixes | 70 | 65 | 58% |
| **Total** | **118** | **112** | **100%** |

### 2.3 In progress vs. business sign-off status

| Deliverable | Dev status | Business sign-off | Notes |
|---|---|---|---|
| Project analysis document | Completed | N/A (internal) | `PROJECT_ANALYSIS.md` |
| Dev / local environment ready | Completed | N/A (internal) | IllustrationUAT-oriented config |
| FAB requirements document | Completed | Pending formal approval | `Scripts/FAB_Relaunch_Requirements.md` |
| UAT test pack (TC-01–TC-15) | Completed (authored) | Pending execution & sign-off | `.md` + `.csv` |
| FAB product enablement (5 products) | Mostly complete | Pending UAT | LS2, IP2, IPS2, IPS2-S, WP2/WP2+, HEM* |
| Idikhar FAB business rules (code) | Completed | Pending UAT | FAB-scoped only |
| Wealth / Hemaya DB grants | In progress | Pending UAT | Seed/grant scripts prepared |
| IP2 report encashment note | In progress | Pending business confirmation | Matches sample PDF note |
| Formal FAB relaunch acceptance | — | **Not signed off** | Blocked on UAT completion |

**Sign-off summary**

| Stage | Status |
|---|---|
| Internal technical completion (core rules) | ~85% |
| UAT execution | Not started / incomplete |
| Business sign-off | **Pending** |
| Production promotion | Not started (after UAT sign-off) |

### 2.4 Anticipated delays / issues

| # | Risk / issue | Impact | Likelihood | Mitigation / action |
|---|---|---|---|---|
| 1 | Formal UAT not yet executed against TC-01–TC-15 | Delays business sign-off and go-live | High | Schedule UAT slot; assign FAB test user; execute pack on IllustrationUAT |
| 2 | DB entitlements must match the DB the portal actually uses | Product links missing / wrong plans in UAT | Medium | Re-verify `Bank_Project_Master`, Hyat/Term/`tbl_usr_prod` grants on live UAT DB |
| 3 | Membership / product master duplicate rows observed | Login or product list anomalies | Medium | Dedup scripts prepared (`FIX_Deduplicate_*.sql`); apply carefully with backup |
| 4 | IP2 encashment footnote still in progress | Incomplete PDF vs. business sample | Medium | Finish on `feature/idikhar-ip2-encashment-note`; confirm wording with business |
| 5 | Residual plan-code / Hemaya seed alignment | Incorrect plan name or code on some paths | Medium | Complete seed scripts + smoke test HEM3 / HEM3-S / HEM3-JR / HEM4 |
| 6 | Business confirmation of open assumptions (Hemaya variants, WP2 vs WP2+) | Rework if assumptions wrong | Low–Medium | Confirm in UAT kickoff; capture in requirements approvals table |

**No critical schedule slip declared yet**, provided UAT starts within the next working week. Main dependency is **business / UAT availability**, not remaining development volume.

---

## 3. Maintenance & support

### 3.1 Issues reported vs. resolved (to date)

| # | Issue / request | Type | Reported | Resolved | Status |
|---|---|---|---|---|---|
| 1 | Wealth Plus DOB year range incorrect / unclear for ages 18–70 | Defect | Yes | Yes | Closed — fixed (default month Jan) |
| 2 | FAB IPS2 rules verification (PPT = term + fixed SA) | Support / clarification | Yes | Yes | Closed — behaviour documented & test guidance given |
| 3 | Login logic clarification | Support | Yes | Yes | Closed — flow explained |
| 4 | Deployable file list for server | Support / release | Yes | Yes | Closed — deploy list provided |
| 5 | `Term_Product_User_Master` seed for Hemaya Plus users | Data / config | Yes | Partial | Open — scripts prepared; apply/verify on UAT |
| 6 | User existence check (`zuha.jafar@salama.ae`) | Support | Yes | Yes | Closed — query provided |
| 7 | Membership / product duplicate cleanup | Data hygiene | Yes | Partial | Open — fix scripts ready; not yet confirmed applied |
| 8 | IP2 PDF encashment note / year-1 asterisk (per sample) | Change request | Yes | No | Open — in development |

| Metric | Count |
|---|---:|
| Issues reported | **8** |
| Issues resolved / closed | **6** |
| Issues open | **2** |
| Resolution rate | **75%** |

### 3.2 Support days utilized (reporting week: 28–31 Jul 2026)

| Day | Support activity | Days utilized |
|---|---|---:|
| Mon 28 Jul | (Carry-over / planning) | 0.0 |
| Tue 29 Jul | — | 0.0 |
| Wed 30 Jul | User lookup support; WIP plan-code / stash hygiene; deploy & data script support | 1.0 |
| Thu 31 Jul | IP2 encashment note; HOD status packaging; residual seed/support | 1.0 |
| **Week total** | | **2.0 support days** |

*Support days = time spent on clarifications, data/user checks, deploy guidance, and defect triage (distinct from net-new feature build).*

### 3.3 Cumulative support (engagement to date)

| Period | Support days (est.) | Focus |
|---|---:|---|
| 21–25 Jul | 1.5 | Onboarding Q&A, login, requirements clarification |
| 28–31 Jul | 2.0 | User/data checks, deploy list, DOB/report follow-ups |
| **Total to date** | **3.5** | |

---

## 4. Workstream detail (for HOD walkthrough)

### 4.1 Project analysis
- Full stack and module map documented (ASP.NET Web Forms, SQL Server + Access MDB, RDLC).
- Product modules, ADIB customizations, risks/tech debt captured in `PROJECT_ANALYSIS.md`.
- Used as baseline for FAB relaunch impact assessment.

### 4.2 Dev environment
- Solution opened and run path established (`login.aspx` → Main → product modules).
- Connection model understood: IllustrationUAT + Access actuarial DBs.
- Feature-branch workflow into `dev` adopted (Cursor rule + team practice).
- Deployable vs. script-only artefacts identified for server promotion.

### 4.3 Testing setup
- Requirements: `Scripts/FAB_Relaunch_Requirements.md` (FR/NFR/DR/AC).
- Test cases: `Scripts/FAB_Relaunch_TestCases.md` + `.csv` (**TC-01 to TC-15**).
- Traceability matrix from requirements → test cases prepared.
- **Remaining:** execute UAT, fill Pass/Fail, obtain business sign-off.

### 4.4 Development highlights (FAB)
| Product | Plan codes | Rule / outcome |
|---|---|---|
| Lifelong Superior | LS2 | Entitlement / grant path |
| Idikhar Plus | IP2 | PPT locked to plan term (FAB); report code IP2 |
| Idikhar Plus Secure | IPS2 / IPS2-S | PPT = term; SA fixed; single premium path for FAB |
| Wealth Plus | WP2 / WP2+ | Grant + DOB fix |
| Hemaya Plus | HEM3 / HEM3-S / HEM3-JR / HEM4 | Grant / seed in progress |

---

## 5. Next actions (proposed)

| Priority | Action | Owner | Target |
|---|---|---|---|
| P1 | Complete IP2 encashment note & merge to `dev` | Dev | Next 1–2 days |
| P1 | Apply/verify FAB Wealth & Hemaya grants on IllustrationUAT | Dev / DBA | Next 1–2 days |
| P1 | Execute UAT pack TC-01–TC-15 | UAT / Business | Next week |
| P2 | Clear open data issues (duplicates, Term seed) | Dev / DBA | Parallel with UAT |
| P2 | Business sign-off on requirements + UAT results | Business owner | After UAT |
| P3 | Production promotion checklist | Dev / Ops | Post sign-off |

---

## 6. Approvals / acknowledgment

| Role | Name | Signature | Date |
|---|---|---|---|
| Prepared by (Developer) | | | |
| Reviewed by (Team Lead) | | | |
| Acknowledged by (HOD) | | | |

---

## Appendix A — Related artefacts

| Artefact | Location |
|---|---|
| Project analysis | `PROJECT_ANALYSIS.md` |
| FAB requirements | `Scripts/FAB_Relaunch_Requirements.md` |
| FAB test cases | `Scripts/FAB_Relaunch_TestCases.md` / `.csv` |
| Grant / seed SQL | `Scripts/FAB_*.sql`, `Scripts/Seed_*.sql`, `Scripts/FIX_*.sql` |

## Appendix B — Git delivery snapshot (as of 31 Jul 2026)

| Item | Detail |
|---|---|
| Integration branch | `dev` |
| Notable merged work | FAB pending relaunch tasks (IPS2-S, IP2 report code, Wealth/Hemaya grants commit) |
| Active feature work | `feature/idikhar-ip2-encashment-note` |
| Other branches | `feature/fab-plan-code-scope`, `fix/savings-dob-year-range`, `fix/hyat-secure-optional-heads` (as applicable) |

---

*End of HOD status report*
