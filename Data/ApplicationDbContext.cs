using Control_Almuerzos.Models;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Area> Areas { get; set; } = null!;
        public DbSet<Empleado> Empleados { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<RegistroAlmuerzo> RegistrosAlmuerzo { get; set; } = null!;
        public DbSet<Configuracion> Configuraciones { get; set; } = null!;
        public DbSet<AuditoriaRegistro> AuditoriaRegistros { get; set; } = null!;
        public DbSet<Feriado> Feriados { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Area>(entity =>
            {
                entity.ToTable("Areas");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.Nombre)
                    .IsUnique();
            });

            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.ToTable("Empleados");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Codigo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Nombres)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Apellidos)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Cedula)
                    .HasMaxLength(20);

                entity.Property(e => e.Cargo)
                    .HasMaxLength(150);

                entity.Property(e => e.FotoRuta)
                    .HasMaxLength(300);

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.Codigo)
                    .IsUnique();

                entity.HasOne(e => e.Area)
                    .WithMany(a => a.Empleados)
                    .HasForeignKey(e => e.AreaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.UsuarioLogin)
                    .IsRequired()
                    .HasMaxLength(80);

                entity.Property(e => e.ClaveHash)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.Rol)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.Property(e => e.IntentosFallidos)
                    .HasDefaultValue(0);

                entity.Property(e => e.BloqueadoHasta)
                    .IsRequired(false);

                entity.Property(e => e.UltimoAcceso)
                    .IsRequired(false);

                entity.Property(e => e.DebeCambiarClave)
                    .HasDefaultValue(false);

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.UsuarioLogin)
                    .IsUnique();
            });

            modelBuilder.Entity<Configuracion>(entity =>
            {
                entity.ToTable("Configuraciones");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.NombreEmpresa)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.LogoRuta)
                    .HasMaxLength(300);

                entity.Property(e => e.NombreImpresora)
                    .HasMaxLength(200);

                entity.Property(e => e.TextoEncabezadoTicket)
                    .HasMaxLength(300);

                entity.Property(e => e.TextoPieTicket)
                    .HasMaxLength(300);

                entity.Property(e => e.PermitirDuplicadoDiario)
                    .HasDefaultValue(false);

                entity.Property(e => e.ImpresionAutomatica)
                    .HasDefaultValue(true);

                entity.Property(e => e.CopiasTicket)
                    .HasDefaultValue(1);

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.Property(e => e.FechaActualizacion)
                    .HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Feriado>(entity =>
            {
                entity.ToTable("Feriados");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Fecha)
                    .HasColumnType("date")
                    .IsRequired();

                entity.Property(e => e.Descripcion)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasIndex(e => e.Fecha)
                    .IsUnique();
            });

            modelBuilder.Entity<RegistroAlmuerzo>(entity =>
            {
                entity.ToTable("RegistrosAlmuerzo");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.TipoAlmuerzo)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.OrigenRegistro)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.UsuarioRegistro)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Observacion)
                    .HasMaxLength(300);

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("ACTIVO");

                entity.Property(e => e.Impreso)
                    .HasDefaultValue(false);

                entity.HasOne(e => e.Empleado)
                    .WithMany(emp => emp.RegistrosAlmuerzo)
                    .HasForeignKey(e => e.EmpleadoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasCheckConstraint(
                    "CK_RegistrosAlmuerzo_TipoAlmuerzo",
                    "[TipoAlmuerzo] IN ('Almuerzo completo', 'Solo segundo')"
                );

                entity.HasIndex(e => e.EmpleadoId);
                entity.HasIndex(e => e.FechaRegistro);
                entity.HasIndex(e => e.TipoAlmuerzo);
            });

            modelBuilder.Entity<AuditoriaRegistro>(entity =>
            {
                entity.ToTable("AuditoriaRegistros");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Accion)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Usuario)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Observacion)
                    .HasMaxLength(500);

                entity.Property(e => e.FechaHora)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(e => e.RegistroAlmuerzo)
                    .WithMany()
                    .HasForeignKey(e => e.RegistroAlmuerzoId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.RegistroAlmuerzoId);
            });
        }
    }
}