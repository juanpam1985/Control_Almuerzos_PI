USE [ControlAlmuerzos];
GO

/* ============================================================
   PROYECTO INTEGRADOR V4
   Actualización idempotente: NO borra datos existentes.
   - Seguridad de usuarios
   - Tabla de feriados
   - Índice para reportes
   ============================================================ */

IF COL_LENGTH('dbo.Usuarios', 'IntentosFallidos') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios
    ADD IntentosFallidos int NOT NULL
        CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT(0);
END;
GO

IF COL_LENGTH('dbo.Usuarios', 'BloqueadoHasta') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD BloqueadoHasta datetime NULL;
END;
GO

IF COL_LENGTH('dbo.Usuarios', 'UltimoAcceso') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD UltimoAcceso datetime NULL;
END;
GO

IF COL_LENGTH('dbo.Usuarios', 'DebeCambiarClave') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios
    ADD DebeCambiarClave bit NOT NULL
        CONSTRAINT DF_Usuarios_DebeCambiarClave DEFAULT(0);
END;
GO

IF OBJECT_ID('dbo.Feriados', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Feriados
    (
        Id int IDENTITY(1,1) NOT NULL,
        Fecha date NOT NULL,
        Descripcion nvarchar(200) NOT NULL,
        Activo bit NOT NULL CONSTRAINT DF_Feriados_Activo DEFAULT(1),
        FechaCreacion datetime NOT NULL CONSTRAINT DF_Feriados_FechaCreacion DEFAULT(GETDATE()),
        CONSTRAINT PK_Feriados PRIMARY KEY CLUSTERED (Id ASC)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Feriados_Fecha'
      AND object_id = OBJECT_ID('dbo.Feriados')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_Feriados_Fecha
        ON dbo.Feriados(Fecha ASC);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_RegistrosAlmuerzo_Fecha_Tipo_Estado'
      AND object_id = OBJECT_ID('dbo.RegistrosAlmuerzo')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_RegistrosAlmuerzo_Fecha_Tipo_Estado
        ON dbo.RegistrosAlmuerzo(FechaRegistro, TipoAlmuerzo, Estado);
END;
GO

PRINT 'Actualización V4 aplicada correctamente.';
GO
