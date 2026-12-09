# Sprint 1 – Trazabilidad HU → código → pruebas

Objetivo: base técnica (Arquitectura Limpia) y flujo central de venta con SQL Server.

| HU | Qué hace | Código principal | Pruebas |
|----|----------|------------------|---------|
| HU-00 | Repo, solución por capas, CI | `*.sln`, `.github/workflows`, 4 proyectos `src/` | `ArquitecturaTests` |
| HU-10 | Login y roles Administrador / Cajero | `Seguridad/AuthService`, `AccountController`, `Pbkdf2PasswordHasher`, `[Authorize(Roles=…)]` | `ServiciosSprintTests` (Auth_*), `HasherTests` |
| HU-03 | Precio = costo × (1 + %) | `Producto.ActualizarPrecioPorCosto`, `ProductosController` | `DominioSprintTests`, `Productos_ActualizarPrecios_*` |
| HU-02 | Total por peso, en vivo | `Producto.CalcularPrecio`, `VentasController.Calcular`, `Ventas/Nueva.cshtml` | `Venta_*` |
| HU-08 | Ticket con peso, precio/lb y total | `Venta`, `VentaDetalle`, `Ventas/Ticket.cshtml` | `Venta_Registrar_*` |
| HU-05 | Cierre de caja diario | `CierreCajaService`, `CierreCajaController` | `CierreCaja_*` |
| HU-14 | Directorio de suplidores | `Suplidor`, `SuplidorService`, `SuplidoresController` | `Suplidores_*` |
| HU-01 | Entrada por peso → lote → inventario | `EntradaMercanciaService`, `EntradasController` | `Entrada_*` |

Fuera del sprint: descuento de stock al vender (HU-19, FIFO), mermas (HU-06), reportes por periodo (HU-13).
