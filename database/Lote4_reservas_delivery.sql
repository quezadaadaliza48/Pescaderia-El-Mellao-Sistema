/* =====================================================================
   Sistema de Gestión de Pescadería - Lote 4: delivery, devoluciones y reservas
   Actualización de esquema para una base de datos EXISTENTE (PescaderiaDb)

   La aplicación ejecuta estas mismas instrucciones sola al iniciar, así que
   este script es OPCIONAL. Es idempotente: se puede ejecutar varias veces.

   Agrega:  Ventas.Tipo (1 = Física, 2 = Delivery), Ventas.DireccionEntrega,
            Ventas.Estado (1 = Completada, 2 = Devuelta), Ventas.MotivoDevolucion,
            Ventas.DevueltaUtc y la tabla Reservas (HU-21, HU-22).
   Las ventas existentes quedan como "Física / Completada".
   ===================================================================== */
USE [PescaderiaDb];
GO

IF COL_LENGTH(N'dbo.Ventas', N'Tipo') IS NULL
    ALTER TABLE dbo.Ventas ADD Tipo int NOT NULL CONSTRAINT DF_Ventas_Tipo DEFAULT (1);
GO

IF COL_LENGTH(N'dbo.Ventas', N'DireccionEntrega') IS NULL
    ALTER TABLE dbo.Ventas ADD DireccionEntrega nvarchar(200) NULL;
GO

IF COL_LENGTH(N'dbo.Ventas', N'Estado') IS NULL
    ALTER TABLE dbo.Ventas ADD Estado int NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT (1);
GO

IF COL_LENGTH(N'dbo.Ventas', N'MotivoDevolucion') IS NULL
    ALTER TABLE dbo.Ventas ADD MotivoDevolucion nvarchar(300) NULL;
GO

IF COL_LENGTH(N'dbo.Ventas', N'DevueltaUtc') IS NULL
    ALTER TABLE dbo.Ventas ADD DevueltaUtc datetime2 NULL;
GO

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
GO
