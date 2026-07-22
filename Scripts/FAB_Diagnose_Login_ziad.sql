/*
  Diagnose login for: ziad.boumerhy@fgb.ae
*/

SET NOCOUNT ON;

DECLARE @Email NVARCHAR(256) = N'ziad.boumerhy@fgb.ae';

PRINT 'Current DB = ' + DB_NAME();

-- 1) Auth / bank mapping (required for Session disb_uid)
SELECT
    email,
    tblauth_bank_name,
    uname,
    phone
FROM tbl_illust_auth
WHERE LOWER(email) = LOWER(@Email);

-- 2) Membership account (password / approved / locked)
SELECT
    u.UserName,
    m.Email,
    m.IsApproved,
    m.IsLockedOut,
    m.LastLockoutDate,
    m.FailedPasswordAttemptCount,
    m.LastLoginDate,
    m.CreateDate
FROM aspnet_Users u
INNER JOIN aspnet_Membership m ON m.UserId = u.UserId
WHERE LOWER(m.Email) = LOWER(@Email)
   OR LOWER(u.UserName) = LOWER(@Email);

-- 3) Bank_Master must match tblauth_bank_name (app lowercases it)
SELECT username, bank
FROM Bank_Master
WHERE LOWER(username) IN (
    SELECT LOWER(tblauth_bank_name)
    FROM tbl_illust_auth
    WHERE LOWER(email) = LOWER(@Email)
)
OR LOWER(username) = N'fab';

-- 4) Similar FAB emails (typos / other accounts)
SELECT email, tblauth_bank_name, uname
FROM tbl_illust_auth
WHERE LOWER(email) LIKE N'%boumerhy%'
   OR LOWER(email) LIKE N'%fgb.ae%'
   OR UPPER(tblauth_bank_name) = N'FAB';
