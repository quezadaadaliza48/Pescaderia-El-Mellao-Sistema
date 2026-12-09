/* =====================================================================
   Sistema de Gestión de Pescadería - Lote 5: inventario, alertas y FIFO
   Actualización de esquema para una base de datos EXISTENTE (PescaderiaDb)

   La aplicación ejecuta estas mismas instrucciones sola al iniciar, así que
   este script es OPCIONAL. Es idempotente: se puede ejecutar varias veces.

   Agrega:  Productos.StockMinimoLb (alerta de stock bajo, HU-11), Productos.Descripcion (HU-09),
            Ventas.ClienteNombre (nombre del cliente en la factura), Ventas.Observaciones (HU-12)
            y la tabla SalidasLote (de qué lote salió cada venta: FIFO HU-19 y trazabilidad).
   ===================================================================== */
USE [PescaderiaDb];
GO

IF COL_LENGTH(N'dbo.Productos', N'StockMinimoLb') IS NULL
    ALTER TABLE dbo.Productos ADD StockMinimoLb decimal(18,3) NOT NULL CONSTRAINT DF_Productos_StockMinimoLb DEFAULT (0);
GO

IF COL_LENGTH(N'dbo.Productos', N'Descripcion') IS NULL
    ALTER TABLE dbo.Productos ADD Descripcion nvarchar(300) NULL;
GO

IF COL_LENGTH(N'dbo.Ventas', N'ClienteNombre') IS NULL
    ALTER TABLE dbo.Ventas ADD ClienteNombre nvarchar(120) NOT NULL CONSTRAINT DF_Ventas_ClienteNombre DEFAULT (N'Consumidor final');
GO

IF COL_LENGTH(N'dbo.Ventas', N'Observaciones') IS NULL
    ALTER TABLE dbo.Ventas ADD Observaciones nvarchar(300) NULL;
GO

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
GO
