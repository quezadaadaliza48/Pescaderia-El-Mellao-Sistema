/* =====================================================================
   Sistema de Gestión de Pescadería - Lote 2: seguridad y trazabilidad
   Actualización de esquema para una base de datos EXISTENTE (PescaderiaDb)

   La aplicación ejecuta estas mismas instrucciones sola al iniciar, así que
   este script es OPCIONAL (por ejemplo, para aplicarlo desde SSMS antes de
   desplegar). Es idempotente: se puede ejecutar varias veces.

   Agrega:  Productos.Activo, Suplidores.Activo, Usuarios.IntentosFallidos,
            Usuarios.BloqueadoHastaUtc y las tablas Permisos, RolPermisos y AuditLogs.
   ===================================================================== */
USE [PescaderiaDb];
GO

IF COL_LENGTH(N'dbo.Productos', N'Activo') IS NULL
    ALTER TABLE dbo.Productos ADD Activo bit NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT (1);
GO

IF COL_LENGTH(N'dbo.Suplidores', N'Activo') IS NULL
    ALTER TABLE dbo.Suplidores ADD Activo bit NOT NULL CONSTRAINT DF_Suplidores_Activo DEFAULT (1);
GO

IF COL_LENGTH(N'dbo.Usuarios', N'IntentosFallidos') IS NULL
    ALTER TABLE dbo.Usuarios ADD IntentosFallidos int NOT NULL CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT (0);
GO

IF COL_LENGTH(N'dbo.Usuarios', N'BloqueadoHastaUtc') IS NULL
    ALTER TABLE dbo.Usuarios ADD BloqueadoHastaUtc datetime2 NULL;
GO

IF OBJECT_ID(N'dbo.Permisos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permisos (
        Id int NOT NULL IDENTITY(1,1),
        CreadoUtc datetime2 NOT NULL,
        Nombre nvarchar(100) NOT NULL,
        Modulo nvarchar(100) NOT NULL,
        Descripcion nvarchar(200) NULL,
        CONSTRAINT PK_Permisos PRIMARY KEY (Id)
    );
    CREATE UNIQUE INDEX IX_Permisos_Nombre ON dbo.Permisos (Nombre);
END
GO

IF OBJECT_ID(N'dbo.RolPermisos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RolPermisos (
        Id int NOT NULL IDENTITY(1,1),
        CreadoUtc datetime2 NOT NULL,
        Rol nvarchar(20) NOT NULL,
        PermisoId int NOT NULL,
        CONSTRAINT PK_RolPermisos PRIMARY KEY (Id),
        CONSTRAINT FK_RolPermisos_Permisos_PermisoId FOREIGN KEY (PermisoId) REFERENCES dbo.Permisos (Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_RolPermisos_PermisoId ON dbo.RolPermisos (PermisoId);
    CREATE UNIQUE INDEX IX_RolPermisos_Rol_PermisoId ON dbo.RolPermisos (Rol, PermisoId);
END
GO

IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs (
        Id int NOT NULL IDENTITY(1,1),
        CreadoUtc datetime2 NOT NULL,
        FechaUtc datetime2 NOT NULL,
        UsuarioId int NULL,
        UsuarioNombre nvarchar(120) NOT NULL,
        Accion nvarchar(40) NOT NULL,
        Entidad nvarchar(60) NOT NULL,
        EntidadId nvarchar(40) NULL,
        Campo nvarchar(80) NULL,
        ValorAnterior nvarchar(2000) NULL,
        ValorNuevo nvarchar(2000) NULL,
        CONSTRAINT PK_AuditLogs PRIMARY KEY (Id)
    );
    CREATE INDEX IX_AuditLogs_FechaUtc ON dbo.AuditLogs (FechaUtc);
    CREATE INDEX IX_AuditLogs_Entidad ON dbo.AuditLogs (Entidad);
END
GO
