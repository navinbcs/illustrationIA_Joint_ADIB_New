/*
  Fix empty Plan Name on TermPlans for FAB
  -----------------------------------------
  Cause: TermPlans loads plans from Term_product_master
         INNER JOIN Term_Product_user_master
         WHERE Username = Session["disb_uid"]  (exact case from login)

  If FAB has no row in Term_Product_user_master → Plan Name dropdown is empty.
*/

SET NOCOUNT ON;

DECLARE @BankAuth NVARCHAR(50);
DECLARE @BankLower NVARCHAR(50) = N'fab';
DECLARE @HemayaId INT;

-- 1) How FAB is stored on this login
SELECT TOP 1 @BankAuth = tblauth_bank_name
FROM tbl_illust_auth
WHERE UPPER(tblauth_bank_name) = N'FAB';

IF @BankAuth IS NULL SET @BankAuth = N'fab';

PRINT 'FAB auth value used for Term grant = [' + @BankAuth + ']';

-- 2) Current grants (likely empty)
SELECT 'Current Term grants for FAB' AS step, u.*
FROM Term_Product_user_master u
WHERE UPPER(u.Username) = N'FAB' OR LOWER(u.Username) = N'fab';

-- 3) Available Term products
SELECT 'Term products' AS step, id, name
FROM Term_product_master
ORDER BY id;

-- Prefer HEMAYA PLUS
SELECT TOP 1 @HemayaId = id
FROM Term_product_master
WHERE REPLACE(UPPER(ISNULL(name,'')),' ','') LIKE '%HEMAYA%PLUS%'
   OR UPPER(ISNULL(name,'')) LIKE '%HEMAYA%'
ORDER BY CASE WHEN REPLACE(UPPER(ISNULL(name,'')),' ','') LIKE '%HEMAYA%PLUS%' THEN 0 ELSE 1 END, id;

IF @HemayaId IS NULL
BEGIN
    RAISERROR('HEMAYA PLUS not found in Term_product_master. Check the product list above and set @HemayaId manually.', 16, 1);
    RETURN;
END

PRINT 'Granting Hemaya Product_Id = ' + CAST(@HemayaId AS VARCHAR(10));

-- 4) Grant using exact auth casing (required by TermPlans query)
IF NOT EXISTS (
    SELECT 1 FROM Term_Product_user_master
    WHERE Username = @BankAuth AND Product_Id = @HemayaId
)
    INSERT INTO Term_Product_user_master (Username, Product_Id)
    VALUES (@BankAuth, @HemayaId);

-- Also grant lowercase if different (defensive)
IF @BankAuth <> @BankLower
   AND NOT EXISTS (
        SELECT 1 FROM Term_Product_user_master
        WHERE Username = @BankLower AND Product_Id = @HemayaId
   )
    INSERT INTO Term_Product_user_master (Username, Product_Id)
    VALUES (@BankLower, @HemayaId);

-- 5) Ensure Term module is visible on Main (Project_Id = 3)
IF NOT EXISTS (
    SELECT 1 FROM Bank_Project_Master
    WHERE LOWER(bank) = N'fab' AND Project_Id = 3
)
    INSERT INTO Bank_Project_Master (bank, Project_Id) VALUES (N'fab', 3);

-- 6) Verify (this is what the portal query needs)
SELECT 'After grant' AS step, u.Username, u.Product_Id, t.name
FROM Term_Product_user_master u
INNER JOIN Term_product_master t ON t.id = u.Product_Id
WHERE UPPER(u.Username) = N'FAB' OR LOWER(u.Username) = N'fab';

PRINT 'Done. Logout/login as FAB and reopen Term Plans — Plan Name should show HEMAYA PLUS.';
