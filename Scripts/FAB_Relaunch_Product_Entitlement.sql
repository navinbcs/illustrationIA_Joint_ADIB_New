/*
  FAB relaunch – product entitlement (no outer transaction)
  ---------------------------------------------------------
  Avoids doomed-transaction failures when a master insert fails.

  Enables:
    1 WEALTH PLUS
    2 LIFELONG SUPERIOR (Hyat id 3 / LULPS)
    3 HEMAYA PLUS
    4 IDIKHAR PLUS          (module only)
    5 IDIKHAR PLUS SECURE   (module only)

  Run against IllustrationUAT.
*/

SET NOCOUNT ON;
-- Do NOT use XACT_ABORT / outer TRAN: a failed INSERT must not block later grants.

DECLARE @BankLower NVARCHAR(50) = N'fab';
DECLARE @BankAuth  NVARCHAR(50);
DECLARE @HyatLifelongId INT;
DECLARE @HemayaId INT;
DECLARE @WealthId INT;
DECLARE @Sql NVARCHAR(MAX);

/* ---------- 0) Resolve FAB bank identity ---------- */
SELECT TOP 1 @BankAuth = username
FROM Bank_Master
WHERE LOWER(username) = @BankLower;

IF @BankAuth IS NULL
BEGIN
    SELECT TOP 1 @BankAuth = tblauth_bank_name
    FROM tbl_illust_auth
    WHERE UPPER(tblauth_bank_name) = N'FAB';
END

IF @BankAuth IS NULL
BEGIN
    RAISERROR('FAB not found in Bank_Master or tbl_illust_auth. Create bank/user mapping first.', 16, 1);
    RETURN;
END

PRINT 'Bank_Master / auth bank code = ' + @BankAuth;
PRINT 'Lowercased bank code used for Bank_Project / Hyat = ' + @BankLower;

SELECT email, tblauth_bank_name
FROM tbl_illust_auth
WHERE UPPER(tblauth_bank_name) = N'FAB';

SELECT username, bank
FROM Bank_Master
WHERE LOWER(username) = @BankLower;

/* ---------- 1) Bank_Project_Master : modules 1–5 ---------- */
INSERT INTO Bank_Project_Master (bank, Project_Id)
SELECT @BankLower, v.Project_Id
FROM (VALUES (1),(2),(3),(4),(5)) AS v(Project_Id)
WHERE NOT EXISTS (
    SELECT 1
    FROM Bank_Project_Master bpm
    WHERE LOWER(bpm.bank) = @BankLower
      AND bpm.Project_Id = v.Project_Id
);

SELECT 'Bank_Project_Master' AS step, bank, Project_Id
FROM Bank_Project_Master
WHERE LOWER(bank) = @BankLower
ORDER BY Project_Id;

/* ---------- 2) Lifelong Superior (Hyat) ---------- */
PRINT '--- Hyat_product_master schema ---';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Hyat_product_master'
ORDER BY ORDINAL_POSITION;

SELECT 'Hyat_product_master ALL' AS step, *
FROM Hyat_product_master
ORDER BY 1;

-- Name match
SELECT TOP 1 @HyatLifelongId = id
FROM Hyat_product_master
WHERE REPLACE(UPPER(ISNULL(name, N'')), ' ', '') LIKE N'%LIFELONG%SUPERIOR%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%LULPS%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%LS2%'
ORDER BY CASE WHEN Status = 1 THEN 0 ELSE 1 END, id;

IF @HyatLifelongId IS NULL AND EXISTS (SELECT 1 FROM Hyat_product_master WHERE id = 3)
    SET @HyatLifelongId = 3;

-- Copy from another bank that already has Lifelong (id 3 or name match)
IF @HyatLifelongId IS NULL
BEGIN
    SELECT TOP 1 @HyatLifelongId = u.Product_Id
    FROM Hyat_Product_user_master u
    INNER JOIN Hyat_product_master h ON h.id = u.Product_Id
    WHERE h.Status = 1
      AND (
            REPLACE(UPPER(ISNULL(h.name, N'')), ' ', '') LIKE N'%LIFELONG%SUPERIOR%'
         OR UPPER(ISNULL(h.name, N'')) LIKE N'%LULPS%'
         OR u.Product_Id = 3
          )
    ORDER BY CASE WHEN u.Product_Id = 3 THEN 0 ELSE 1 END;
END

IF @HyatLifelongId IS NULL
BEGIN
    PRINT 'Lifelong Superior missing — attempting insert id=3 (own short transaction).';

    BEGIN TRY
        BEGIN TRAN hyat_ins;

        BEGIN TRY
            SET IDENTITY_INSERT Hyat_product_master ON;
        END TRY
        BEGIN CATCH
        END CATCH;

        INSERT INTO Hyat_product_master (id, name, Status)
        VALUES (3, N'LIFELONG SUPERIOR', 1);

        BEGIN TRY
            SET IDENTITY_INSERT Hyat_product_master OFF;
        END TRY
        BEGIN CATCH
        END CATCH;

        COMMIT TRAN hyat_ins;
        SET @HyatLifelongId = 3;
        PRINT 'Inserted Hyat_product_master id=3.';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRAN hyat_ins;
        PRINT 'Hyat insert (id,name,Status) failed: ' + ERROR_MESSAGE();

        -- Retry with only name + Status (identity assigns id)
        BEGIN TRY
            BEGIN TRAN hyat_ins2;
            INSERT INTO Hyat_product_master (name, Status)
            VALUES (N'LIFELONG SUPERIOR', 1);
            COMMIT TRAN hyat_ins2;

            SELECT TOP 1 @HyatLifelongId = id
            FROM Hyat_product_master
            WHERE UPPER(name) = N'LIFELONG SUPERIOR'
            ORDER BY id DESC;

            PRINT 'Inserted Lifelong Superior as id=' + CAST(@HyatLifelongId AS VARCHAR(10))
                + CASE WHEN @HyatLifelongId = 3 THEN N'' ELSE N' (WARNING: Hyat code maps LULPS only for SelectedValue=3)' END;
        END TRY
        BEGIN CATCH
            IF XACT_STATE() <> 0 ROLLBACK TRAN hyat_ins2;
            PRINT 'Hyat insert (name,Status) also failed: ' + ERROR_MESSAGE();
            PRINT 'ACTION: Insert Lifelong Superior manually, then grant Product_Id to fab.';
            PRINT 'Reference from other banks:';
            SELECT TOP 20 u.Username, u.Product_Id, h.name, h.Status
            FROM Hyat_Product_user_master u
            LEFT JOIN Hyat_product_master h ON h.id = u.Product_Id
            ORDER BY u.Username, u.Product_Id;
        END CATCH
    END CATCH
END

IF @HyatLifelongId IS NOT NULL
BEGIN
    UPDATE Hyat_product_master
    SET Status = 1
    WHERE id = @HyatLifelongId AND ISNULL(Status, 0) <> 1;

    IF NOT EXISTS (
        SELECT 1 FROM Hyat_Product_user_master
        WHERE LOWER(Username) = @BankLower AND Product_Id = @HyatLifelongId
    )
        INSERT INTO Hyat_Product_user_master (Username, Product_Id)
        VALUES (@BankLower, @HyatLifelongId);

    PRINT 'Granted Hyat Product_Id=' + CAST(@HyatLifelongId AS VARCHAR(10)) + ' to fab';
END
ELSE
    PRINT 'SKIPPED Hyat Lifelong Superior grant.';

SELECT 'Hyat grants' AS step, u.Username, u.Product_Id, h.name, h.Status
FROM Hyat_Product_user_master u
LEFT JOIN Hyat_product_master h ON h.id = u.Product_Id
WHERE LOWER(u.Username) = @BankLower;

/* ---------- 3) Hemaya Plus (Term) ---------- */
PRINT '--- Term_product_master ---';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Term_product_master'
ORDER BY ORDINAL_POSITION;

SELECT 'Term_product_master ALL' AS step, *
FROM Term_product_master
ORDER BY 1;

SELECT TOP 1 @HemayaId = id
FROM Term_product_master
WHERE REPLACE(UPPER(ISNULL(name, N'')), ' ', '') LIKE N'%HEMAYA%PLUS%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%HEMAYA%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%HEM3%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%HEM4%'
   OR UPPER(ISNULL(name, N'')) LIKE N'%LTP+%'
ORDER BY
    CASE WHEN REPLACE(UPPER(ISNULL(name, N'')), ' ', '') LIKE N'%HEMAYA%PLUS%' THEN 0 ELSE 1 END,
    id;

-- Copy Product_Id from another bank that already has Hemaya
IF @HemayaId IS NULL
BEGIN
    SELECT TOP 1 @HemayaId = u.Product_Id
    FROM Term_Product_user_master u
    INNER JOIN Term_product_master t ON t.id = u.Product_Id
    WHERE REPLACE(UPPER(ISNULL(t.name, N'')), ' ', '') LIKE N'%HEMAYA%'
    ORDER BY u.Product_Id;
END

IF @HemayaId IS NULL
BEGIN
    PRINT 'SKIPPED Hemaya Plus — not found in Term_product_master.';
    PRINT 'Other banks Term grants (use as reference):';
    SELECT TOP 50 u.Username, u.Product_Id, t.name
    FROM Term_Product_user_master u
    LEFT JOIN Term_product_master t ON t.id = u.Product_Id
    ORDER BY u.Username, u.Product_Id;
END
ELSE
BEGIN
    PRINT 'Granting Term Product_Id=' + CAST(@HemayaId AS VARCHAR(10)) + ' to ' + @BankAuth;

    IF NOT EXISTS (
        SELECT 1 FROM Term_Product_user_master
        WHERE Username = @BankAuth AND Product_Id = @HemayaId
    )
        INSERT INTO Term_Product_user_master (Username, Product_Id)
        VALUES (@BankAuth, @HemayaId);

    IF @BankAuth <> @BankLower
       AND NOT EXISTS (
            SELECT 1 FROM Term_Product_user_master
            WHERE Username = @BankLower AND Product_Id = @HemayaId
       )
        INSERT INTO Term_Product_user_master (Username, Product_Id)
        VALUES (@BankLower, @HemayaId);
END

SELECT 'Term grants' AS step, u.Username, u.Product_Id, t.name
FROM Term_Product_user_master u
LEFT JOIN Term_product_master t ON t.id = u.Product_Id
WHERE UPPER(u.Username) = N'FAB' OR LOWER(u.Username) = @BankLower;

/* ---------- 4) Wealth Plus (Savings) ---------- */
PRINT '--- tbl_product (Wealth) ---';
SELECT tblproduct_id, tblproduct_code, tblproduct_desc
FROM tbl_product
WHERE UPPER(ISNULL(tblproduct_code, N'')) = N'WPT'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%'
   OR UPPER(ISNULL(tblproduct_code, N'')) LIKE N'%WPT%';

SELECT TOP 1 @WealthId = tblproduct_id
FROM tbl_product
WHERE UPPER(ISNULL(tblproduct_code, N'')) = N'WPT'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%PLUS%'
   OR UPPER(ISNULL(tblproduct_desc, N'')) LIKE N'%WEALTH%'
ORDER BY CASE WHEN UPPER(tblproduct_code) = N'WPT' THEN 0 ELSE 1 END, tblproduct_id;

IF @WealthId IS NULL
BEGIN
    SELECT TOP 1 @WealthId = u.tblprod_id
    FROM tbl_usr_prod u
    INNER JOIN tbl_product p ON p.tblproduct_id = u.tblprod_id
    WHERE UPPER(ISNULL(p.tblproduct_code, N'')) = N'WPT'
       OR UPPER(ISNULL(p.tblproduct_desc, N'')) LIKE N'%WEALTH%'
    ORDER BY u.tblprod_id;
END

IF @WealthId IS NULL
BEGIN
    PRINT 'SKIPPED Wealth Plus — not found in tbl_product.';
    SELECT TOP 50 u.tblusr_usrid, u.tblprod_id, p.tblproduct_code, p.tblproduct_desc
    FROM tbl_usr_prod u
    LEFT JOIN tbl_product p ON p.tblproduct_id = u.tblprod_id
    ORDER BY u.tblusr_usrid, u.tblprod_id;
END
ELSE
BEGIN
    PRINT 'Granting Savings tblprod_id=' + CAST(@WealthId AS VARCHAR(10)) + ' to ' + @BankAuth;

    IF NOT EXISTS (
        SELECT 1 FROM tbl_usr_prod
        WHERE tblusr_usrid = @BankAuth AND tblprod_id = @WealthId
    )
        INSERT INTO tbl_usr_prod (tblusr_usrid, tblprod_id)
        VALUES (@BankAuth, @WealthId);

    IF @BankAuth <> @BankLower
       AND NOT EXISTS (
            SELECT 1 FROM tbl_usr_prod
            WHERE tblusr_usrid = @BankLower AND tblprod_id = @WealthId
       )
        INSERT INTO tbl_usr_prod (tblusr_usrid, tblprod_id)
        VALUES (@BankLower, @WealthId);
END

SELECT 'Savings grants' AS step, u.tblusr_usrid, u.tblprod_id, p.tblproduct_code, p.tblproduct_desc
FROM tbl_usr_prod u
LEFT JOIN tbl_product p ON p.tblproduct_id = u.tblprod_id
WHERE UPPER(u.tblusr_usrid) = N'FAB' OR LOWER(u.tblusr_usrid) = @BankLower;

PRINT 'FAB entitlement script finished (check SKIPPED messages above).';
PRINT 'Idikhar Plus / Secure need only Project_Id 4 and 5 (already granted if step 1 succeeded).';
