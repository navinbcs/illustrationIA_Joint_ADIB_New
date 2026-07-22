/*
  Seed Hyat Lifelong Superior + grant to FAB
  -----------------------------------------
  Schema:
    Hyat_product_master      : ID, Name, Code, Status   (ID NOT identity)
    Hyat_Product_user_master : ID, Username, Product_Id (ID NOT identity, NOT NULL)

  App mapping: Product ID 3 → LULPS = Lifelong Superior
*/

SET NOCOUNT ON;

PRINT 'Current DB = ' + DB_NAME();

DECLARE @UserMasterId INT;

-- 1) Lifelong Superior = ID 3 / Code LULPS / Status 1
IF NOT EXISTS (SELECT 1 FROM Hyat_product_master WHERE ID = 3)
BEGIN
    INSERT INTO Hyat_product_master (ID, Name, Code, Status)
    VALUES (3, N'LIFELONG SUPERIOR', N'LULPS', 1);
    PRINT 'Inserted Hyat_product_master ID=3 LIFELONG SUPERIOR / LULPS';
END
ELSE
BEGIN
    UPDATE Hyat_product_master
    SET Name = COALESCE(NULLIF(LTRIM(RTRIM(Name)), N''), N'LIFELONG SUPERIOR'),
        Code = COALESCE(NULLIF(LTRIM(RTRIM(Code)), N''), N'LULPS'),
        Status = 1
    WHERE ID = 3;
    PRINT 'Updated existing Hyat_product_master ID=3';
END

-- Optional: seed other common Hyat plans if missing
IF NOT EXISTS (SELECT 1 FROM Hyat_product_master WHERE ID = 1)
    INSERT INTO Hyat_product_master (ID, Name, Code, Status)
    VALUES (1, N'HYAT SUPERIOR', N'ULPS', 1);

IF NOT EXISTS (SELECT 1 FROM Hyat_product_master WHERE ID = 2)
    INSERT INTO Hyat_product_master (ID, Name, Code, Status)
    VALUES (2, N'HYAT SUPERIOR PLUS', N'ULP+', 1);

IF NOT EXISTS (SELECT 1 FROM Hyat_product_master WHERE ID = 4)
    INSERT INTO Hyat_product_master (ID, Name, Code, Status)
    VALUES (4, N'LIFELONG SUPERIOR PLUS', N'LULP+', 1);

-- 2) Grant Product_Id=3 to fab (must supply ID — column is NOT NULL / not identity)
IF NOT EXISTS (
    SELECT 1 FROM Hyat_Product_user_master
    WHERE LOWER(Username) = N'fab' AND Product_Id = 3
)
BEGIN
    SELECT @UserMasterId = ISNULL(MAX(ID), 0) + 1
    FROM Hyat_Product_user_master;

    INSERT INTO Hyat_Product_user_master (ID, Username, Product_Id)
    VALUES (@UserMasterId, N'fab', 3);

    PRINT 'Granted Product_Id=3 to fab with user-master ID=' + CAST(@UserMasterId AS VARCHAR(10));
END
ELSE
    PRINT 'fab already has Product_Id=3';

-- 3) FAB modules 1–5
INSERT INTO Bank_Project_Master (bank, Project_Id)
SELECT N'fab', v.Project_Id
FROM (VALUES (1),(2),(3),(4),(5)) AS v(Project_Id)
WHERE NOT EXISTS (
    SELECT 1 FROM Bank_Project_Master b
    WHERE LOWER(b.bank) = N'fab' AND b.Project_Id = v.Project_Id
);

-- Verify
SELECT 'Hyat_product_master' AS step, ID, Name, Code, Status
FROM Hyat_product_master
ORDER BY ID;

SELECT 'Hyat_Product_user_master FAB' AS step, ID, Username, Product_Id
FROM Hyat_Product_user_master
WHERE LOWER(Username) = N'fab';

SELECT 'Bank_Project_Master FAB' AS step, bank, Project_Id
FROM Bank_Project_Master
WHERE LOWER(bank) = N'fab'
ORDER BY Project_Id;
