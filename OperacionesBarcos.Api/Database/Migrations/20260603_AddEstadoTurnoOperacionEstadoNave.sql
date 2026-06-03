IF COL_LENGTH('operacion', 'turno') IS NULL
BEGIN
    ALTER TABLE [operacion]
    ADD [turno] NVARCHAR(50) NOT NULL CONSTRAINT DF_operacion_turno DEFAULT('Sin turno');
END;

IF COL_LENGTH('operacion', 'estado') IS NULL
BEGIN
    ALTER TABLE [operacion]
    ADD [estado] NVARCHAR(50) NOT NULL CONSTRAINT DF_operacion_estado DEFAULT('En Progreso');
END;

IF COL_LENGTH('nave', 'estado') IS NULL
BEGIN
    ALTER TABLE [nave]
    ADD [estado] NVARCHAR(50) NOT NULL CONSTRAINT DF_nave_estado DEFAULT('Activo');
END;

EXEC(N'
UPDATE [nave]
SET [estado] = CASE WHEN [activo] = 1 THEN ''Activo'' ELSE ''Viaje finalizado'' END
WHERE [estado] IS NULL OR LTRIM(RTRIM([estado])) = '''';
');
