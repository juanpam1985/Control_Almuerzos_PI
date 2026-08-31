USE [ControlAlmuerzos];
GO

/*
Actualización para proyecto integrador:
- Seguridad de login: control de intentos fallidos, bloqueo temporal y último acceso.
- Las contraseñas se manejan desde la aplicación con BCrypt en la columna ClaveHash.
- El primer inicio correcto con una clave antigua en texto plano migra automáticamente a hash.
*/

IF COL_LENGTH('dbo.Usuarios', 'IntentosFallidos') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD IntentosFallidos INT NOT NULL CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.Usuarios', 'BloqueadoHasta') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD BloqueadoHasta DATETIME NULL;
END
GO

IF COL_LENGTH('dbo.Usuarios', 'UltimoAcceso') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD UltimoAcceso DATETIME NULL;
END
GO

IF COL_LENGTH('dbo.Usuarios', 'DebeCambiarClave') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD DebeCambiarClave BIT NOT NULL CONSTRAINT DF_Usuarios_DebeCambiarClave DEFAULT (0);
END
GO

UPDATE dbo.Usuarios
SET IntentosFallidos = ISNULL(IntentosFallidos, 0),
    DebeCambiarClave = ISNULL(DebeCambiarClave, 0)
WHERE IntentosFallidos IS NULL OR DebeCambiarClave IS NULL;
GO

/* Índices de apoyo para reportes, BI e IA */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RegistrosAlmuerzo_FechaEstado' AND object_id = OBJECT_ID('dbo.RegistrosAlmuerzo'))
BEGIN
    CREATE INDEX IX_RegistrosAlmuerzo_FechaEstado ON dbo.RegistrosAlmuerzo (FechaRegistro, Estado);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RegistrosAlmuerzo_EmpleadoFechaEstado' AND object_id = OBJECT_ID('dbo.RegistrosAlmuerzo'))
BEGIN
    CREATE INDEX IX_RegistrosAlmuerzo_EmpleadoFechaEstado ON dbo.RegistrosAlmuerzo (EmpleadoId, FechaRegistro, Estado);
END
GO
