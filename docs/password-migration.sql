-- Run once before using PBKDF2 password hashes.
-- Keep the existing nullable/not-null choice if your schema differs.
ALTER TABLE dbo.TAI_KHOAN
ALTER COLUMN MatKhau NVARCHAR(256) NOT NULL;
