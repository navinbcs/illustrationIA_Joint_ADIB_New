/*
  Hyat entitlement diagnosis – run on IllustrationUAT
*/

SET NOCOUNT ON;

SELECT DB_NAME() AS CurrentDatabase;

-- 1) Does the table exist / how many rows?
SELECT
    OBJECT_SCHEMA_NAME(OBJECT_ID('Hyat_Product_user_master')) AS SchemaName,
    COUNT(*) AS UserMasterRowCount
FROM Hyat_Product_user_master;

SELECT
    OBJECT_SCHEMA_NAME(OBJECT_ID('Hyat_product_master')) AS SchemaName,
    COUNT(*) AS ProductMasterRowCount
FROM Hyat_product_master;

-- 2) Exact column names
SELECT TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (N'Hyat_Product_user_master', N'Hyat_product_master')
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- 3) Raw sample (no filters / no join)
SELECT TOP 50 * FROM Hyat_Product_user_master;
SELECT TOP 50 * FROM Hyat_product_master;

-- 4) Distinct usernames already granted (any casing)
SELECT Username, COUNT(*) AS Products
FROM Hyat_Product_user_master
GROUP BY Username
ORDER BY Username;

-- 5) Who has Whole-of-Life module? (Project_Id = 2)
SELECT bank, Project_Id
FROM Bank_Project_Master
WHERE Project_Id = 2
ORDER BY bank;

-- 6) Banks that look like ADIB / FAB
SELECT username, bank
FROM Bank_Master
WHERE LOWER(username) IN ('adib','fab')
   OR LOWER(bank) LIKE '%adib%'
   OR LOWER(bank) LIKE '%fab%';
