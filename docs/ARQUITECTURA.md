# Arquitectura Limpia

```
Web (MVC) ──► Application ──► Domain
   │               ▲
   └► Infrastructure ┘   (Infrastructure implementa los contratos de Application)
```

| Proyecto | Depende de | Contiene |
|---|---|---|
| `Pescaderia.Domain` | — | Entidades, reglas de negocio (`Producto`, `Lote`) |
| `Pescaderia.Application` | Domain | Casos de uso, DTOs y contratos (`IProductoRepositorio`, `IUnitOfWork`) |
| `Pescaderia.Infrastructure` | Application | EF Core + SQL Server, repositorios |
| `Pescaderia.Web` | Application, Infrastructure | MVC, composición de dependencias |
| `Pescaderia.Tests` | Domain, Application | xUnit; `ArquitecturaTests` verifica las referencias entre capas |

## Elementos que conforman cada capa

| Capa | Elementos | Ejemplos |
|---|---|---|
| **Domain** | Entidades con sus reglas, enumeraciones y excepciones de negocio. Sin dependencias. | `Producto`, `Lote`, `SalidaLote`, `Suplidor`, `Venta`/`VentaDetalle`, `Reserva`, `Usuario`, `Rol`, `Permiso`, `AuditLog`; `TipoVenta`, `EstadoVenta`, `EstadoReserva`; `EntidadBase`, `DomainException` |
| **Application** | Casos de uso (servicios), DTOs y contratos (interfaces) que implementan las capas externas. | `VentaService`, `InventarioService`, `ReservaService`, `SuplidorService`, `ProductoService`, `EntradaMercanciaService`, `CierreCajaService`, `ListadosService`; `TicketDto`, `ReservaDto`; `IProductoRepositorio`, `IReservaRepositorio`, `IUnitOfWork`, `IUsuarioActual`; catálogo `Permisos` |
| **Infrastructure** | Acceso a datos y servicios técnicos: `AppDbContext`, configuraciones EF, repositorios, interceptor de auditoría, hasher, actualización de esquema. | `ProductoRepositorio`, `SuplidorRepositorio`, `VentaRepositorio`, `LoteRepositorio`, `ReservaRepositorio`, `ListadosRepositorio`; `VentaConfiguration`, `SalidaLoteConfiguration`, `ReservaConfiguration`; `AuditoriaInterceptor`, `ActualizacionEsquema`, `Pbkdf2PasswordHasher` |
| **Web (MVC)** | Controladores, vistas Razor, ViewModels, autorización por permisos y middleware de errores. | `VentasController`, `InventarioController`, `ReservasController`, `SuplidoresController`, `ArquitecturaController`; `Views/*`; `ViewModels`; `PermisoPolicyProvider`; `GlobalExceptionMiddleware` |
| **Api** | Controladores REST, contratos de petición/respuesta, JWT y errores `ProblemDetails`. | `Api/Controllers/*`, `Contracts/Solicitudes`, `JwtTokenService`, `ApiExceptionMiddleware` |
| **Tests** | Pruebas xUnit del dominio, los servicios (con repositorios en memoria) y las referencias entre capas. | `Lote4Tests`, `ServiciosSprintTests`, `ArquitecturaTests` |

## Métodos CRUD de los repositorios

Cada repositorio vive como interfaz en `Application/Abstractions` y se implementa en `Infrastructure/Repositorios`.
`Actualizar` y `Eliminar` solo marcan el cambio en EF Core; se confirma con `IUnitOfWork.GuardarCambiosAsync`.

| Repositorio | Crear | Leer | Actualizar | Eliminar |
|---|---|---|---|---|
| `IProductoRepositorio` | `AgregarAsync` | `ListarAsync`, `ObtenerAsync` | `Actualizar` | `Eliminar` |
| `ISuplidorRepositorio` | `AgregarAsync` | `ListarAsync`, `ObtenerAsync`, `ExisteNombreAsync`, `TieneLotesAsync` | `Actualizar` | `Eliminar` (el servicio lo bloquea si hay lotes) |
| `IReservaRepositorio` | `AgregarAsync` | `ListarAsync`, `ObtenerAsync`, `SumaReservadaAsync`, `SumasReservadasAsync` | `Actualizar` | `Eliminar` |
| `IVentaRepositorio` | `AgregarAsync` | `ObtenerAsync`, `ObtenerParaActualizarAsync`, `ListarEntreAsync` | `Actualizar` (devoluciones) | — a propósito: una venta es un documento contable y no se borra |
| `ILoteRepositorio` | `AgregarAsync`, `AgregarSalidaAsync` | `ObtenerAsync`, `ListarEntradasRecientesAsync`, `ListarExistenciasAsync`, `ListarDisponiblesFifoAsync`, `ListarSalidasDeVentaAsync` | `Actualizar` (descuento FIFO y reposición por devolución) | `Eliminar` |

## Inventario, FIFO y alertas (Lote 5)
- `VentaService` verifica primero el inventario de cada producto y, si alcanza, descuenta el peso de los lotes más antiguos
  (`ILoteRepositorio.ListarDisponiblesFifoAsync`). Si falta inventario rechaza **toda** la venta: el stock nunca queda en negativo.
- Cada descuento se guarda como `SalidaLote` (venta → lote → peso) en el mismo `SaveChanges`; al devolver una venta por delivery
  el peso vuelve a esos lotes.
- `InventarioService` calcula existencia, reservado, libre y el nivel de cada producto (`Normal`, `Bajo`, `Agotado`) frente a
  `Producto.StockMinimoLb`. Lo usan la pantalla `/Inventario`, la campana del encabezado, el tablero y `GET /api/inventario/alertas`.

## Listados con búsqueda y paginación
`Application` define `IListadosRepositorio` y `ListadosService` (normaliza página, tamaño y texto de la URL).
`Infrastructure/Repositorios/ListadosRepositorio` filtra, cuenta y pagina en SQL Server con `AsNoTracking`.
`Pagina<T>` tolera valores fuera de rango. Las pantallas usan el parcial `_Paginacion`.

## Seguridad: permisos y auditoría
- `Application/Seguridad/Permisos` define el catálogo `Modulo.Accion`; `PermisoService` lee y edita los permisos de cada rol.
- `Web/Authorization`: `PermisoPolicyProvider` crea una política por permiso y `PermisoAuthorizationHandler` la evalúa
  (el Administrador siempre pasa; los demás roles según la tabla `RolPermisos`, con caché de 5 minutos).
- `Infrastructure/Persistence/AuditoriaInterceptor` (interceptor de EF Core, singleton) escribe `AuditLogs` en el mismo
  `SaveChanges`. Obtiene el usuario por `IUsuarioActual` (Application), que la capa Web implementa con el `HttpContext`;
  así `Infrastructure` no depende de ASP.NET.
- `Usuario` controla el bloqueo temporal de cuenta; `AuthService` lo aplica en el inicio de sesión.

## Decisiones de eficiencia
- Versiones de paquetes centralizadas (`Directory.Packages.props`) y propiedades comunes (`Directory.Build.props`).
- `AddDbContextPool` + `EnableRetryOnFailure`; lecturas con `AsNoTracking`.
- Índice `(ProductoId, FechaEntradaUtc)` en `Lotes` para la salida FIFO (HU-19), que ya se aplica en `VentaService`.
- Compresión de respuestas y caché de estáticos.
- CI en GitHub Actions (restore → build → test) en cada PR.

## Cambiar de .NET
Una sola línea: `TargetFramework` en `Directory.Build.props` (y versiones en `Directory.Packages.props`).
