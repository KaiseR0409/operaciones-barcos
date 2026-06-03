IF COL_LENGTH('nave', 'n_viaje') IS NULL
   AND COL_LENGTH('nave', 'patente') IS NOT NULL
BEGIN
    EXEC sp_rename 'nave.patente', 'n_viaje', 'COLUMN';
END;
