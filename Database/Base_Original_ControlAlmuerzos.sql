USE [master]
GO
/****** Objeto: Database [ControlAlmuerzos] Fecha de script: 27/8/2026 8:35:55 ******/
CREATE DATABASE [ControlAlmuerzos]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ControlAlmuerzos', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\ControlAlmuerzos.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ControlAlmuerzos_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\DATA\ControlAlmuerzos_log.ldf' , SIZE = 335872KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [ControlAlmuerzos] SET COMPATIBILITY_LEVEL = 170
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ControlAlmuerzos].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ControlAlmuerzos] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ARITHABORT OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ControlAlmuerzos] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ControlAlmuerzos] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET  DISABLE_BROKER 
GO
ALTER DATABASE [ControlAlmuerzos] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ControlAlmuerzos] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET RECOVERY FULL 
GO
ALTER DATABASE [ControlAlmuerzos] SET  MULTI_USER 
GO
ALTER DATABASE [ControlAlmuerzos] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ControlAlmuerzos] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ControlAlmuerzos] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ControlAlmuerzos] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ControlAlmuerzos] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [ControlAlmuerzos] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'ControlAlmuerzos', N'ON'
GO
ALTER DATABASE [ControlAlmuerzos] SET QUERY_STORE = ON
GO
ALTER DATABASE [ControlAlmuerzos] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [ControlAlmuerzos]
GO
/****** Objeto: Table [dbo].[Areas] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Areas](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](150) NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaCreacion] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[AuditoriaRegistros] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AuditoriaRegistros](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RegistroAlmuerzoId] [int] NOT NULL,
	[Accion] [nvarchar](100) NOT NULL,
	[Usuario] [nvarchar](100) NOT NULL,
	[FechaHora] [datetime] NOT NULL,
	[Observacion] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Configuraciones] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Configuraciones](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[NombreEmpresa] [nvarchar](200) NOT NULL,
	[LogoRuta] [nvarchar](300) NULL,
	[NombreImpresora] [nvarchar](200) NULL,
	[PermitirDuplicadoDiario] [bit] NOT NULL,
	[TextoEncabezadoTicket] [nvarchar](300) NULL,
	[TextoPieTicket] [nvarchar](300) NULL,
	[ImpresionAutomatica] [bit] NOT NULL,
	[CopiasTicket] [int] NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaActualizacion] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Empleados] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Empleados](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Codigo] [nvarchar](50) NOT NULL,
	[Nombres] [nvarchar](150) NOT NULL,
	[Apellidos] [nvarchar](150) NOT NULL,
	[Cedula] [nvarchar](20) NULL,
	[AreaId] [int] NOT NULL,
	[Cargo] [nvarchar](150) NULL,
	[FotoRuta] [nvarchar](300) NULL,
	[Activo] [bit] NOT NULL,
	[FechaCreacion] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[RegistrosAlmuerzo] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RegistrosAlmuerzo](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EmpleadoId] [int] NOT NULL,
	[TipoAlmuerzo] [nvarchar](50) NOT NULL,
	[FechaRegistro] [date] NOT NULL,
	[HoraRegistro] [time](0) NOT NULL,
	[FechaHoraRegistro] [datetime] NOT NULL,
	[OrigenRegistro] [nvarchar](50) NOT NULL,
	[UsuarioRegistro] [nvarchar](100) NOT NULL,
	[Impreso] [bit] NOT NULL,
	[Observacion] [nvarchar](300) NULL,
	[Estado] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Usuarios] Fecha de script: 27/8/2026 8:35:56 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](150) NOT NULL,
	[UsuarioLogin] [nvarchar](80) NOT NULL,
	[ClaveHash] [nvarchar](300) NOT NULL,
	[Rol] [nvarchar](50) NOT NULL,
	[Activo] [bit] NOT NULL,
	[FechaCreacion] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [IX_Areas_Nombre] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Areas_Nombre] ON [dbo].[Areas]
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_AuditoriaRegistros_RegistroAlmuerzoId] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE NONCLUSTERED INDEX [IX_AuditoriaRegistros_RegistroAlmuerzoId] ON [dbo].[AuditoriaRegistros]
(
	[RegistroAlmuerzoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [IX_Empleados_Codigo] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Empleados_Codigo] ON [dbo].[Empleados]
(
	[Codigo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_RegistrosAlmuerzo_EmpleadoId] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE NONCLUSTERED INDEX [IX_RegistrosAlmuerzo_EmpleadoId] ON [dbo].[RegistrosAlmuerzo]
(
	[EmpleadoId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_RegistrosAlmuerzo_FechaRegistro] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE NONCLUSTERED INDEX [IX_RegistrosAlmuerzo_FechaRegistro] ON [dbo].[RegistrosAlmuerzo]
(
	[FechaRegistro] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [IX_RegistrosAlmuerzo_TipoAlmuerzo] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE NONCLUSTERED INDEX [IX_RegistrosAlmuerzo_TipoAlmuerzo] ON [dbo].[RegistrosAlmuerzo]
(
	[TipoAlmuerzo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto: Index [IX_Usuarios_UsuarioLogin] Fecha de script: 27/8/2026 8:35:56 ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Usuarios_UsuarioLogin] ON [dbo].[Usuarios]
(
	[UsuarioLogin] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Areas] ADD  CONSTRAINT [DF_Areas_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Areas] ADD  CONSTRAINT [DF_Areas_FechaCreacion]  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[AuditoriaRegistros] ADD  CONSTRAINT [DF_AuditoriaRegistros_FechaHora]  DEFAULT (getdate()) FOR [FechaHora]
GO
ALTER TABLE [dbo].[Configuraciones] ADD  CONSTRAINT [DF_Configuraciones_PermitirDuplicadoDiario]  DEFAULT ((0)) FOR [PermitirDuplicadoDiario]
GO
ALTER TABLE [dbo].[Configuraciones] ADD  CONSTRAINT [DF_Configuraciones_ImpresionAutomatica]  DEFAULT ((1)) FOR [ImpresionAutomatica]
GO
ALTER TABLE [dbo].[Configuraciones] ADD  CONSTRAINT [DF_Configuraciones_CopiasTicket]  DEFAULT ((1)) FOR [CopiasTicket]
GO
ALTER TABLE [dbo].[Configuraciones] ADD  CONSTRAINT [DF_Configuraciones_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Configuraciones] ADD  CONSTRAINT [DF_Configuraciones_FechaActualizacion]  DEFAULT (getdate()) FOR [FechaActualizacion]
GO
ALTER TABLE [dbo].[Empleados] ADD  CONSTRAINT [DF_Empleados_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Empleados] ADD  CONSTRAINT [DF_Empleados_FechaCreacion]  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo] ADD  CONSTRAINT [DF_RegistrosAlmuerzo_Impreso]  DEFAULT ((0)) FOR [Impreso]
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo] ADD  CONSTRAINT [DF_RegistrosAlmuerzo_Estado]  DEFAULT ('ACTIVO') FOR [Estado]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_Activo]  DEFAULT ((1)) FOR [Activo]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_FechaCreacion]  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[AuditoriaRegistros]  WITH CHECK ADD  CONSTRAINT [FK_AuditoriaRegistros_RegistrosAlmuerzo] FOREIGN KEY([RegistroAlmuerzoId])
REFERENCES [dbo].[RegistrosAlmuerzo] ([Id])
GO
ALTER TABLE [dbo].[AuditoriaRegistros] CHECK CONSTRAINT [FK_AuditoriaRegistros_RegistrosAlmuerzo]
GO
ALTER TABLE [dbo].[Empleados]  WITH CHECK ADD  CONSTRAINT [FK_Empleados_Areas] FOREIGN KEY([AreaId])
REFERENCES [dbo].[Areas] ([Id])
GO
ALTER TABLE [dbo].[Empleados] CHECK CONSTRAINT [FK_Empleados_Areas]
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo]  WITH CHECK ADD  CONSTRAINT [FK_RegistrosAlmuerzo_Empleados] FOREIGN KEY([EmpleadoId])
REFERENCES [dbo].[Empleados] ([Id])
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo] CHECK CONSTRAINT [FK_RegistrosAlmuerzo_Empleados]
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo]  WITH CHECK ADD  CONSTRAINT [CK_RegistrosAlmuerzo_TipoAlmuerzo] CHECK  (([TipoAlmuerzo]='Solo segundo' OR [TipoAlmuerzo]='Almuerzo completo'))
GO
ALTER TABLE [dbo].[RegistrosAlmuerzo] CHECK CONSTRAINT [CK_RegistrosAlmuerzo_TipoAlmuerzo]
GO
USE [master]
GO
ALTER DATABASE [ControlAlmuerzos] SET  READ_WRITE 
GO
