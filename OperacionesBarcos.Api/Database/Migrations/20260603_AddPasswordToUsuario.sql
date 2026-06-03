IF COL_LENGTH('usuario', 'password') IS NULL
BEGIN
    ALTER TABLE [usuario]
    ADD [password] NVARCHAR(255) NULL;
END;
