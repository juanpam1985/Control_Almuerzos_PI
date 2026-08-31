using System;
using System.Linq;
using Control_Almuerzos.Models;
using Control_Almuerzos.Helpers;

namespace Control_Almuerzos.Data
{
    public static class DbInitializer
    {
        public static void Inicializar(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Areas.Any())
            {
                context.Areas.AddRange(
                    new Area { Nombre = "Producción", Activo = true, FechaCreacion = DateTime.Now },
                    new Area { Nombre = "Administración", Activo = true, FechaCreacion = DateTime.Now },
                    new Area { Nombre = "Diseño", Activo = true, FechaCreacion = DateTime.Now },
                    new Area { Nombre = "Acabados", Activo = true, FechaCreacion = DateTime.Now },
                    new Area { Nombre = "Bodega", Activo = true, FechaCreacion = DateTime.Now },
                    new Area { Nombre = "Despacho", Activo = true, FechaCreacion = DateTime.Now }
                );

                context.SaveChanges();
            }

            if (!context.Configuraciones.Any())
            {
                context.Configuraciones.Add(new Configuracion
                {
                    NombreEmpresa = "Grafitext",
                    LogoRuta = "/images/logo.png",
                    NombreImpresora = "IMPRESORA-ALMUERZOS",
                    PermitirDuplicadoDiario = false,
                    TextoEncabezadoTicket = "Grafitext - Ticket de Almuerzo",
                    TextoPieTicket = "Gracias. Presentar este ticket.",
                    ImpresionAutomatica = true,
                    CopiasTicket = 1,
                    Activo = true,
                    FechaActualizacion = DateTime.Now
                });

                context.SaveChanges();
            }

            if (!context.Usuarios.Any())
            {
                context.Usuarios.Add(new Usuario
                {
                    Nombre = "Administrador General",
                    UsuarioLogin = "admin",
                    ClaveHash = HashHelper.GenerarHash("Admin123*"),
                    Rol = "Administrador",
                    Activo = true,
                    IntentosFallidos = 0,
                    BloqueadoHasta = null,
                    DebeCambiarClave = false,
                    FechaCreacion = DateTime.Now
                });

                context.SaveChanges();
            }
        }
    }
}