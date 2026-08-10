/*
  Seed Term_Product_User_Master (Hemaya / Product_Id = 1)
  --------------------------------------------------------
  Source: SQLQuery2.sql export → admin_illus.
  Safe to re-run: inserts only when Username + Product_Id is missing.
*/

SET NOCOUNT ON;

PRINT 'Current DB = ' + DB_NAME();

-- Product master (HEMAYA PLUS / BAITY PLUS)
IF NOT EXISTS (SELECT 1 FROM Term_Product_master WHERE ID = 1)
    INSERT INTO Term_Product_master ([ID], [Name], [Code]) VALUES (1, N'HEMAYA PLUS', N'LTP+');
IF NOT EXISTS (SELECT 1 FROM Term_Product_master WHERE ID = 2)
    INSERT INTO Term_Product_master ([ID], [Name], [Code]) VALUES (2, N'BAITY PLUS', N'DTP+');

DECLARE @ProductId INT = 1;

;WITH Users AS (
    SELECT v.ID, v.Username
    FROM (VALUES
        (85,  N'newage'),
        (87,  N'vita'),
        (89,  N'omega'),
        (91,  N'ajmn'),
        (93,  N'enbd'),
        (95,  N'mashreq'),
        (97,  N'gateway'),
        (99,  N'wehbe'),
        (105, N'fgb'),
        (112, N'holborn'),
        (114, N'eib'),
        (120, N'seguro'),
        (124, N'capstone'),
        (135, N'cib'),
        (141, N'lph'),
        (143, N'adib'),
        (144, N'fab'),
        (146, N'reem'),
        (149, N'samba'),
        (151, N'eibref'),
        (153, N'prosperity'),
        (155, N'alainfinance'),
        (157, N'pws'),
        (159, N'rak'),
        (160, N'salama'),
        (161, N'gargash'),
        (163, N'millennium'),
        (164, N'tech'),
        (165, N'pmt'),
        (166, N'arlo'),
        (167, N'future'),
        (169, N'sayegh'),
        (170, N'alfariq'),
        (171, N'enbdref'),
        (172, N'mashreqref'),
        (173, N'gtdsf'),
        (174, N'islamic arab'),
        (175, N'Mazaya'),
        (176, N'fidelity'),
        (177, N'afia'),
        (178, N'howden'),
        (1,   N'salamaftp'),
        (9,   N'compass'),
        (17,  N'nexus'),
        (179, N'berns'),
        (180, N'policybazaar')
    ) AS v(ID, Username)
)
INSERT INTO Term_Product_User_Master (ID, Username, Product_Id)
SELECT u.ID, u.Username, @ProductId
FROM Users u
WHERE NOT EXISTS (
    SELECT 1
    FROM Term_Product_User_Master t
    WHERE LOWER(t.Username) = LOWER(u.Username)
      AND t.Product_Id = @ProductId
);

PRINT 'Rows inserted = ' + CAST(@@ROWCOUNT AS VARCHAR(10));

SELECT ID, Username, Product_Id
FROM Term_Product_User_Master
WHERE Product_Id = @ProductId
ORDER BY Username;

PRINT 'Done.';
