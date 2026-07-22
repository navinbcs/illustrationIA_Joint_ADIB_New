/*
  Diagnose product master tables for FAB relaunch.
  Paste all result sets back if grants still fail.
*/

SET NOCOUNT ON;

SELECT 'Hyat_product_master columns' AS info, COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Hyat_product_master'
ORDER BY ORDINAL_POSITION;

SELECT 'Hyat_product_master rows' AS info, * FROM Hyat_product_master ORDER BY 1;

SELECT 'Hyat grants sample' AS info, u.Username, u.Product_Id, h.name, h.Status
FROM Hyat_Product_user_master u
LEFT JOIN Hyat_product_master h ON h.id = u.Product_Id
ORDER BY u.Username, u.Product_Id;

SELECT 'Term_product_master columns' AS info, COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'Term_product_master'
ORDER BY ORDINAL_POSITION;

SELECT 'Term_product_master rows' AS info, * FROM Term_product_master ORDER BY 1;

SELECT 'Term grants sample' AS info, u.Username, u.Product_Id, t.name
FROM Term_Product_user_master u
LEFT JOIN Term_product_master t ON t.id = u.Product_Id
ORDER BY u.Username, u.Product_Id;

SELECT 'Wealth products' AS info, tblproduct_id, tblproduct_code, tblproduct_desc
FROM tbl_product
WHERE UPPER(ISNULL(tblproduct_code,'')) LIKE '%WPT%'
   OR UPPER(ISNULL(tblproduct_desc,'')) LIKE '%WEALTH%';

SELECT 'FAB projects' AS info, bank, Project_Id
FROM Bank_Project_Master
WHERE LOWER(bank) = 'fab'
ORDER BY Project_Id;
