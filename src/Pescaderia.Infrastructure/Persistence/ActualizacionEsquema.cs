using Microsoft.EntityFrameworkCore;

namespace Pescaderia.Infrastructure.Persistence;

/// <summary>
/// Actualiza una base de datos creada con una versión anterior (sin migraciones) agregando las columnas y
/// tablas del Lote 2 (estado activo, bloqueo de cuenta, permisos por rol y bitácora de auditoría) del Lote 4
/// (ventas físicas/delivery con devolución, y reservas) y del Lote 5 (stock mínimo, cliente en la factura y salidas FIFO).
/// Cada instrucción es idempotente: en una base nueva (o ya actualizada) no hace nada.
/// El mismo contenido está en database/Lote2_actualizar_esquema.sql y database/Lote4_reservas_delivery.sql y database/Lote5_inventario_fifo.sql
/// para ejecutarlo a mano si se prefiere.
/// </summary>
public static class ActualizacionEsquema
{
    public static readonly string[] Instrucciones =
    {
        """
        IF COL_LENGTH(N'dbo.Productos', N'Activo') IS NULL
            ALTER TABLE dbo.Productos ADD Activo bit NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT (1);
        """,
        """
        IF COL_LENGTH(N'dbo.Suplidores', N'Activo') IS NULL
            ALTER TABLE dbo.Suplidores ADD Activo bit NOT NULL CONSTRAINT DF_Suplidores_Activo DEFAULT (1);
        """,
        """
        IF COL_LENGTH(N'dbo.Usuarios', N'IntentosFallidos') IS NULL
            ALTER TABLE dbo.Usuarios ADD IntentosFallidos int NOT NULL CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT (0);
        """,
        """
        IF COL_LENGTH(N'dbo.Usuarios', N'BloqueadoHastaUtc') IS NULL
            ALTER TABLE dbo.Usuarios ADD BloqueadoHastaUtc datetime2 NULL;
        """,
        """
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
        """,
        """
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
        """,
        """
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
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'Tipo') IS NULL
            ALTER TABLE dbo.Ventas ADD Tipo int NOT NULL CONSTRAINT DF_Ventas_Tipo DEFAULT (1);
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'DireccionEntrega') IS NULL
            ALTER TABLE dbo.Ventas ADD DireccionEntrega nvarchar(200) NULL;
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'Estado') IS NULL
            ALTER TABLE dbo.Ventas ADD Estado int NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT (1);
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'MotivoDevolucion') IS NULL
            ALTER TABLE dbo.Ventas ADD MotivoDevolucion nvarchar(300) NULL;
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'DevueltaUtc') IS NULL
            ALTER TABLE dbo.Ventas ADD DevueltaUtc datetime2 NULL;
        """,
        """
        IF OBJECT_ID(N'dbo.Reservas', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Reservas (
                Id int NOT NULL IDENTITY(1,1),
                CreadoUtc datetime2 NOT NULL,
                ProductoId int NOT NULL,
                ProductoNombre nvarchar(120) NOT NULL,
                ClienteNombre nvarchar(120) NOT NULL,
                ClienteTelefono nvarchar(30) NULL,
                PesoLb decimal(18,3) NOT NULL,
                FechaRetiroUtc datetime2 NOT NULL,
                Estado int NOT NULL,
                MotivoCancelacion nvarchar(300) NULL,
                CanceladaUtc datetime2 NULL,
                CreadaPorId int NOT NULL,
                CreadaPorNombre nvarchar(120) NOT NULL,
                CONSTRAINT PK_Reservas PRIMARY KEY (Id)
            );
            CREATE INDEX IX_Reservas_ProductoId_Estado ON dbo.Reservas (ProductoId, Estado);
        END
        """,
        """
        IF COL_LENGTH(N'dbo.Productos', N'StockMinimoLb') IS NULL
            ALTER TABLE dbo.Productos ADD StockMinimoLb decimal(18,3) NOT NULL CONSTRAINT DF_Productos_StockMinimoLb DEFAULT (0);
        """,
        """
        IF COL_LENGTH(N'dbo.Productos', N'Descripcion') IS NULL
            ALTER TABLE dbo.Productos ADD Descripcion nvarchar(300) NULL;
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'ClienteNombre') IS NULL
            ALTER TABLE dbo.Ventas ADD ClienteNombre nvarchar(120) NOT NULL CONSTRAINT DF_Ventas_ClienteNombre DEFAULT (N'Consumidor final');
        """,
        """
        IF COL_LENGTH(N'dbo.Ventas', N'Observaciones') IS NULL
            ALTER TABLE dbo.Ventas ADD Observaciones nvarchar(300) NULL;
        """,
        """
        IF OBJECT_ID(N'dbo.SalidasLote', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.SalidasLote (
                Id int NOT NULL IDENTITY(1,1),
                CreadoUtc datetime2 NOT NULL,
                VentaId int NOT NULL,
                LoteId int NOT NULL,
                ProductoId int NOT NULL,
                LoteCodigo nvarchar(40) NOT NULL,
                PesoLb decimal(18,3) NOT NULL,
                CONSTRAINT PK_SalidasLote PRIMARY KEY (Id),
                CONSTRAINT FK_SalidasLote_Ventas_VentaId FOREIGN KEY (VentaId) REFERENCES dbo.Ventas (Id) ON DELETE CASCADE,
                CONSTRAINT FK_SalidasLote_Lotes_LoteId FOREIGN KEY (LoteId) REFERENCES dbo.Lotes (Id)
            );
            CREATE INDEX IX_SalidasLote_VentaId ON dbo.SalidasLote (VentaId);
            CREATE INDEX IX_SalidasLote_LoteId ON dbo.SalidasLote (LoteId);
        END
        """
    };

    public static async Task AplicarAsync(AppDbContext db, CancellationToken ct = default)
    {
        foreach (var instruccion in Instrucciones)
            await db.Database.ExecuteSqlRawAsync(instruccion, ct);
    }
}
