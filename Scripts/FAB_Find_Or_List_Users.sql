/*
  Find or prepare a FAB login for portal testing
  ----------------------------------------------
  Login flow:
    1) aspnet_Membership validates email + password
    2) tbl_illust_auth.email → tblauth_bank_name becomes Session["disb_uid"]
*/

SET NOCOUNT ON;

PRINT 'Current DB = ' + DB_NAME();

-- 1) Existing FAB users (use these emails to log in if you know the password)
SELECT
    a.email,
    a.tblauth_bank_name,
    a.uname,
    a.phone,
    m.IsApproved,
    m.IsLockedOut,
    m.LastLoginDate
FROM tbl_illust_auth a
LEFT JOIN aspnet_Membership m ON LOWER(m.Email) = LOWER(a.email)
WHERE UPPER(a.tblauth_bank_name) = N'FAB'
ORDER BY a.email;

-- 2) If empty, show sample of auth table columns so we can insert correctly
SELECT TOP 5 *
FROM tbl_illust_auth;

SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = N'tbl_illust_auth'
ORDER BY ORDINAL_POSITION;

-- 3) Bank_Master must have fab
SELECT username, bank FROM Bank_Master WHERE LOWER(username) = N'fab';
