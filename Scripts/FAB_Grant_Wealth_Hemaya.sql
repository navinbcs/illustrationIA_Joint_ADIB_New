/*
  FAB – Wealth Plus (WP2/WP2+) and Hemaya Plus (HEM*) entitlements
  ----------------------------------------------------------------
  Run on IllustrationUAT (same DB the portal uses).
  Username casing:
    - Term / Savings lookups use Session disb_uid as stored in tbl_illust_auth
    - Grant both fab and exact auth value when they differ
*/

SET NOCOUNT ON;

DECLARE @BankLower NVARCHAR(50) = N'fab';
DECLARE @BankAuth  NVARCHAR(50);
DECLARE @HemayaId INT;
DECLARE @WealthId INT;
DECLARE @UserMasterId INT;

SELECT TOP 1 @BankAuth = username FROM Bank_Master WHERE LOWER(username) = @BankLower;
IF @BankAuth IS NULL
    SELECT TOP 1 @BankAuth = tblauth_bank_name FROM tbl_illust_auth WHERE UPPER(tblauth_bank_name) = N'FAB';
IF @BankAuth IS NULL SET @BankAuth = N'fab';

PRINT 'BankAuth=' + @BankAuth + ' / BankLower=' + @BankLower;

/* ---- Modules 1–5 (safe re-run) ---- */
INSERT INTO Bank_Project_Master (bank, Project_Id)
SELECT @BankLower, v.Project_Id
FROM (VALUES (1),(2),(3),(4),(5)) AS v(Project_Id)
WHERE NOT EXISTS (
    SELECT 1 FROM Bank_Project_Master b
    WHERE LOWER(b.bank) = @BankLower AND b.Project_Id = v.Project_Id
);

SELECT 'Bank_Project_Master' AS step, bank, Project_Id
FROM Bank_Project_Master WHERE LOWER(bank) = @BankLower ORDER BY Project_Id;

/* ---- Hemaya Plus → Term_Product_user_master (HEM3/HEM4/JR/S variants) ---- */
SELECT 'Term_product_master' AS step, * FROM Term_product_master ORDER BY 1;

SELECT TOP 1 @HemayaId = id
FROM Term_product_master
WHERE REPLACE(UPPER(ISNULL(name, N'')), ' ', '') LIKE N'%HEMAYA%PLUS%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%HEMAYA%'
ORDER BY CASE WHEN REPLACE(UPPER(ISNULL(name, N'')), ' ', '') LIKE N'%HEMAYA%PLUS%' THEN 0 ELSE 1 END, id;

IF @HemayaId IS NULL
BEGIN
    PRINT 'ERROR: HEMAYA PLUS not found — paste Term_product_master rows and set @HemayaId manually.';
END
ELSE
BEGIN
    PRINT 'Hemaya Product_Id=' + CAST(@HemayaId AS VARCHAR(10));

    IF NOT EXISTS (SELECT 1 FROM Term_Product_user_master WHERE Username = @BankAuth AND Product_Id = @HemayaId)
        INSERT INTO Term_Product_user_master (Username, Product_Id) VALUES (@BankAuth, @HemayaId);

    IF @BankAuth <> @BankLower
       AND NOT EXISTS (SELECT 1 FROM Term_Product_user_master WHERE Username = @BankLower AND Product_Id = @HemayaId)
        INSERT INTO Term_Product_user_master (Username, Product_Id) VALUES (@BankLower, @HemayaId);
END

SELECT 'Term grants' AS step, u.Username, u.Product_Id, t.name
FROM Term_Product_user_master u
LEFT JOIN Term_product_master t ON t.id = u.Product_Id
WHERE UPPER(u.Username) = N'FAB' OR LOWER(u.Username) = @BankLower;

/* ---- Wealth Plus → tbl_usr_prod (WP2 / WP2+ report variants) ---- */
SELECT 'Wealth products' AS step, tblproduct_id, tblproduct_code, tblproduct_desc
FROM tbl_product
WHERE UPPER(ISNULL(tblproduct_code, N'')) = N'WPT'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%PLUS%'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%';

SELECT TOP 1 @WealthId = tblproduct_id
FROM tbl_product
WHERE UPPER(ISNULL(tblproduct_code, N'')) = N'WPT'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%PLUS%'
ORDER BY CASE WHEN UPPER(tblproduct_code) = N'WPT' THEN 0 ELSE 1 END, tblproduct_id;

IF @WealthId IS NULL
BEGIN
    PRINT 'ERROR: Wealth Plus (WPT) not found — paste tbl_product rows and set @WealthId manually.';
END
ELSE
BEGIN
    PRINT 'Wealth tblprod_id=' + CAST(@WealthId AS VARCHAR(10));

    IF NOT EXISTS (SELECT 1 FROM tbl_usr_prod WHERE tblusr_usrid = @BankAuth AND tblprod_id = @WealthId)
        INSERT INTO tbl_usr_prod (tblusr_usrid, tblprod_id) VALUES (@BankAuth, @WealthId);

    IF @BankAuth <> @BankLower
       AND NOT EXISTS (SELECT 1 FROM tbl_usr_prod WHERE tblusr_usrid = @BankLower AND tblprod_id = @WealthId)
        INSERT INTO tbl_usr_prod (tblusr_usrid, tblprod_id) VALUES (@BankLower, @WealthId);
END

SELECT 'Savings grants' AS step, u.tblusr_usrid, u.tblprod_id, p.tblproduct_code, p.tblproduct_desc
FROM tbl_usr_prod u
LEFT JOIN tbl_product p ON p.tblproduct_id = u.tblprod_id
WHERE UPPER(u.tblusr_usrid) = N'FAB' OR LOWER(u.tblusr_usrid) = @BankLower;

PRINT 'Done. Log in as FAB and verify Wealth Plus + Hemaya Plus on Main / plan lists.';
