/*
  Seed HEMAYA PLUS into Term_product_master + grant to FAB
  --------------------------------------------------------
  Your SELECT returned 0 rows — Term_product_master is empty on UAT.
  That is why Plan Name dropdown is blank.

  App expects plan name text = 'HEMAYA PLUS' (exact).
  Calc uses internal code LTP+; report codes HEM3/HEM4/etc. are runtime.
*/

SET NOCOUNT ON;

PRINT 'Current DB = ' + DB_NAME();

-- 1) Schema
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Term_product_master'
ORDER BY ORDINAL_POSITION;

SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Term_Product_user_master'
ORDER BY ORDINAL_POSITION;

-- 2) Seed HEMAYA PLUS if missing
-- Try common column sets (adjust if schema print shows extras)

IF NOT EXISTS (SELECT 1 FROM Term_product_master WHERE UPPER(name) = N'HEMAYA PLUS')
BEGIN
    BEGIN TRY
        -- Pattern A: id, name (and maybe Code/Status like Hyat)
        IF COL_LENGTH('dbo.Term_product_master', 'Code') IS NOT NULL
           AND COL_LENGTH('dbo.Term_product_master', 'Status') IS NOT NULL
        BEGIN
            INSERT INTO Term_product_master (id, name, Code, Status)
            VALUES (1, N'HEMAYA PLUS', N'LTP+', 1);
            PRINT 'Inserted Term_product_master id=1 HEMAYA PLUS / LTP+ / Status=1';
        END
        ELSE IF COL_LENGTH('dbo.Term_product_master', 'Status') IS NOT NULL
        BEGIN
            INSERT INTO Term_product_master (id, name, Status)
            VALUES (1, N'HEMAYA PLUS', 1);
            PRINT 'Inserted Term_product_master id=1 HEMAYA PLUS / Status=1';
        END
        ELSE
        BEGIN
            INSERT INTO Term_product_master (id, name)
            VALUES (1, N'HEMAYA PLUS');
            PRINT 'Inserted Term_product_master id=1 HEMAYA PLUS';
        END
    END TRY
    BEGIN CATCH
        PRINT 'Insert failed: ' + ERROR_MESSAGE();
        PRINT 'Use the column list above and insert manually, e.g.:';
        PRINT 'INSERT INTO Term_product_master (id, name) VALUES (1, ''HEMAYA PLUS'');';
        RETURN;
    END CATCH
END
ELSE
    PRINT 'HEMAYA PLUS already exists';

SELECT id, name FROM Term_product_master ORDER BY id;

DECLARE @HemayaId INT =
    (SELECT TOP 1 id FROM Term_product_master WHERE UPPER(name) = N'HEMAYA PLUS');

DECLARE @BankAuth NVARCHAR(50) =
    (SELECT TOP 1 tblauth_bank_name FROM tbl_illust_auth WHERE UPPER(tblauth_bank_name) = N'FAB');
IF @BankAuth IS NULL SET @BankAuth = N'fab';

PRINT 'Granting Product_Id=' + CAST(@HemayaId AS VARCHAR(10)) + ' to Username=' + @BankAuth;

-- 3) Grant to FAB (Username must match Session disb_uid exactly)
IF COL_LENGTH('dbo.Term_Product_user_master', 'ID') IS NOT NULL
BEGIN
    -- table may require explicit ID (like Hyat user master)
    DECLARE @Uid INT = ISNULL((SELECT MAX(ID) FROM Term_Product_user_master), 0) + 1;

    IF NOT EXISTS (
        SELECT 1 FROM Term_Product_user_master
        WHERE Username = @BankAuth AND Product_Id = @HemayaId
    )
    BEGIN
        BEGIN TRY
            INSERT INTO Term_Product_user_master (ID, Username, Product_Id)
            VALUES (@Uid, @BankAuth, @HemayaId);
        END TRY
        BEGIN CATCH
            INSERT INTO Term_Product_user_master (Username, Product_Id)
            VALUES (@BankAuth, @HemayaId);
        END CATCH
    END
END
ELSE
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM Term_Product_user_master
        WHERE Username = @BankAuth AND Product_Id = @HemayaId
    )
        INSERT INTO Term_Product_user_master (Username, Product_Id)
        VALUES (@BankAuth, @HemayaId);
END

IF @BankAuth <> N'fab'
   AND NOT EXISTS (
        SELECT 1 FROM Term_Product_user_master
        WHERE Username = N'fab' AND Product_Id = @HemayaId
   )
BEGIN
    BEGIN TRY
        DECLARE @Uid2 INT = ISNULL((SELECT MAX(ID) FROM Term_Product_user_master), 0) + 1;
        INSERT INTO Term_Product_user_master (ID, Username, Product_Id)
        VALUES (@Uid2, N'fab', @HemayaId);
    END TRY
    BEGIN CATCH
        INSERT INTO Term_Product_user_master (Username, Product_Id)
        VALUES (N'fab', @HemayaId);
    END CATCH
END

-- 4) Ensure Term module on Main
IF NOT EXISTS (SELECT 1 FROM Bank_Project_Master WHERE LOWER(bank)=N'fab' AND Project_Id=3)
    INSERT INTO Bank_Project_Master (bank, Project_Id) VALUES (N'fab', 3);

-- 5) Verify (same join the portal uses)
SELECT u.Username, u.Product_Id, t.name
FROM Term_Product_user_master u
INNER JOIN Term_product_master t ON t.id = u.Product_Id
WHERE UPPER(u.Username) = N'FAB' OR LOWER(u.Username) = N'fab';

PRINT 'Done. Logout/login FAB and reopen Term Plans — Plan Name should show HEMAYA PLUS.';
