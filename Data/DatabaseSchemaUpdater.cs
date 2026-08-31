using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Data
{
    /// <summary>
    /// Actualiza de forma idempotente los cambios pequeños de esquema que necesita
    /// el proyecto integrador sin borrar ni recrear la base de datos existente.
    /// </summary>
    public static class DatabaseSchemaUpdater
    {
        public static async Task ActualizarAsync(ApplicationDbContext context)
        {
            const string sql = @"
IF COL_LENGTH('dbo.Usuarios', 'IntentosFallidos') IS NULL
    ALTER TABLE dbo.Usuarios ADD IntentosFallidos int NOT NULL CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT(0);

IF COL_LENGTH('dbo.Usuarios', 'BloqueadoHasta') IS NULL
    ALTER TABLE dbo.Usuarios ADD BloqueadoHasta datetime NULL;

IF COL_LENGTH('dbo.Usuarios', 'UltimoAcceso') IS NULL
    ALTER TABLE dbo.Usuarios ADD UltimoAcceso datetime NULL;

IF COL_LENGTH('dbo.Usuarios', 'DebeCambiarClave') IS NULL
    ALTER TABLE dbo.Usuarios ADD DebeCambiarClave bit NOT NULL CONSTRAINT DF_Usuarios_DebeCambiarClave DEFAULT(0);

IF OBJECT_ID('dbo.Feriados', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Feriados
    (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Feriados PRIMARY KEY,
        Fecha date NOT NULL,
        Descripcion nvarchar(200) NOT NULL,
        Activo bit NOT NULL CONSTRAINT DF_Feriados_Activo DEFAULT(1),
        FechaCreacion datetime NOT NULL CONSTRAINT DF_Feriados_FechaCreacion DEFAULT(GETDATE())
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Feriados_Fecha'
      AND object_id = OBJECT_ID('dbo.Feriados')
)
    CREATE UNIQUE INDEX IX_Feriados_Fecha ON dbo.Feriados(Fecha);

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_RegistrosAlmuerzo_Fecha_Tipo_Estado'
      AND object_id = OBJECT_ID('dbo.RegistrosAlmuerzo')
)
    CREATE INDEX IX_RegistrosAlmuerzo_Fecha_Tipo_Estado
        ON dbo.RegistrosAlmuerzo(FechaRegistro, TipoAlmuerzo, Estado);
";

            await context.Database.ExecuteSqlRawAsync(sql);
        }
    }
}
