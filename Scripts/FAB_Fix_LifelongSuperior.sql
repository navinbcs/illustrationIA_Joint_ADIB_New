/*
  Quick fix: create Lifelong Superior (id=3 / LULPS) and grant to FAB.
  Run this if the main entitlement script failed on Hyat_product_master.
*/

SET NOCOUNT ON;

SELECT 'BEFORE' AS step, id, name, Status FROM Hyat_product_master ORDER BY id;

IF NOT EXISTS (SELECT 1 FROM Hyat_product_master WHERE id = 3)
BEGIN
    BEGIN TRY
        SET IDENTITY_INSERT Hyat_product_master ON;
    END TRY
    BEGIN CATCH
    END CATCH

    INSERT INTO Hyat_product_master (id, name, Status)
    VALUES (3, N'LIFELONG SUPERIOR', 1);

    BEGIN TRY
        SET IDENTITY_INSERT Hyat_product_master OFF;
    END TRY
    BEGIN CATCH
    END CATCH

    PRINT 'Inserted Hyat_product_master id=3 LIFELONG SUPERIOR Status=1';
END
ELSE
BEGIN
    UPDATE Hyat_product_master
    SET Status = 1,
        name = CASE WHEN NULLIF(LTRIM(RTRIM(name)), N'') IS NULL THEN N'LIFELONG SUPERIOR' ELSE name END
    WHERE id = 3;
    PRINT 'Updated existing Hyat_product_master id=3 to Status=1';
END

IF NOT EXISTS (
    SELECT 1 FROM Hyat_Product_user_master
    WHERE LOWER(Username) = N'fab' AND Product_Id = 3
)
BEGIN
    INSERT INTO Hyat_Product_user_master (Username, Product_Id)
    VALUES (N'fab', 3);
    PRINT 'Granted Product_Id=3 to fab';
END
ELSE
    PRINT 'fab already has Product_Id=3';

SELECT 'AFTER master' AS step, id, name, Status FROM Hyat_product_master ORDER BY id;
SELECT 'AFTER grant' AS step, Username, Product_Id
FROM Hyat_Product_user_master
WHERE LOWER(Username) = N'fab';
