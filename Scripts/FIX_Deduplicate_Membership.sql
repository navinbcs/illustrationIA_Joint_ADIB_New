/*
  FIX: Deduplicate aspnet_Applications + aspnet_Membership on admin_illus
  ---------------------------------------------------------------------
  Cause: SQLQuery2 data-only load re-inserted membership/application rows.
  aspnet_Membership had no PK, so duplicates landed and broke Membership.ValidateUser.

  Safe: duplicate pairs had identical Password + PasswordSalt.
*/

SET NOCOUNT ON;
PRINT 'DB=' + DB_NAME();

BEGIN TRAN;

;WITH AppDup AS (
    SELECT ApplicationId,
           ROW_NUMBER() OVER (PARTITION BY ApplicationId ORDER BY ApplicationName) AS rn
    FROM aspnet_Applications
)
DELETE FROM AppDup WHERE rn > 1;
PRINT 'aspnet_Applications duplicates removed = ' + CAST(@@ROWCOUNT AS varchar(20));

;WITH MemDup AS (
    SELECT UserId,
           ROW_NUMBER() OVER (
               PARTITION BY UserId
               ORDER BY LastPasswordChangedDate DESC, CreateDate DESC
           ) AS rn
    FROM aspnet_Membership
)
DELETE FROM MemDup WHERE rn > 1;
PRINT 'aspnet_Membership duplicates removed = ' + CAST(@@ROWCOUNT AS varchar(20));

SELECT 'aspnet_Applications' AS t, COUNT(*) AS c FROM aspnet_Applications
UNION ALL SELECT 'aspnet_Membership', COUNT(*) FROM aspnet_Membership
UNION ALL SELECT 'aspnet_Users', COUNT(*) FROM aspnet_Users
UNION ALL SELECT 'dup membership', COUNT(*) FROM (
    SELECT UserId FROM aspnet_Membership GROUP BY UserId HAVING COUNT(*) > 1
) x;

COMMIT TRAN;
PRINT 'Done. Retry portal login.';
