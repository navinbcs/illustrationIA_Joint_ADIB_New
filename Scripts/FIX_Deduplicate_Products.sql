/*
  FIX: Deduplicate product masters after SQLQuery2 data load
  ----------------------------------------------------------
  Symptom: Savings Plan Name dropdown showed duplicate Wealth Plus rows.
  Cause: tbl_product (and related masters) had every id inserted twice.
*/

SET NOCOUNT ON;
PRINT 'DB=' + DB_NAME();
BEGIN TRAN;

;WITH P AS (
    SELECT tblproduct_id,
           ROW_NUMBER() OVER (PARTITION BY tblproduct_id ORDER BY (SELECT NULL)) AS rn
    FROM tbl_product
)
DELETE FROM P WHERE rn > 1;
PRINT 'tbl_product removed = ' + CAST(@@ROWCOUNT AS varchar(20));

;WITH H AS (
    SELECT id,
           ROW_NUMBER() OVER (PARTITION BY id ORDER BY (SELECT NULL)) AS rn
    FROM Hyat_product_master
)
DELETE FROM H WHERE rn > 1;
PRINT 'Hyat_product_master removed = ' + CAST(@@ROWCOUNT AS varchar(20));

;WITH HU AS (
    SELECT Username, Product_Id,
           ROW_NUMBER() OVER (PARTITION BY Username, Product_Id ORDER BY (SELECT NULL)) AS rn
    FROM Hyat_Product_user_master
)
DELETE FROM HU WHERE rn > 1;
PRINT 'Hyat_Product_user_master removed = ' + CAST(@@ROWCOUNT AS varchar(20));

;WITH BP AS (
    SELECT bank, Project_Id,
           ROW_NUMBER() OVER (PARTITION BY bank, Project_Id ORDER BY (SELECT NULL)) AS rn
    FROM Bank_Project_Master
)
DELETE FROM BP WHERE rn > 1;
PRINT 'Bank_Project_Master removed = ' + CAST(@@ROWCOUNT AS varchar(20));

SELECT a.tblusr_usrid, a.tblprod_id, b.tblproduct_code, b.tblproduct_desc
FROM tbl_usr_prod a
INNER JOIN tbl_product b ON b.tblproduct_id = a.tblprod_id
WHERE LOWER(a.tblusr_usrid) = 'fab'
ORDER BY a.tblprod_id;

COMMIT TRAN;
PRINT 'Done. Refresh Savings page.';
