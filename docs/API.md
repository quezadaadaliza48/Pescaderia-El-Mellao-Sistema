# API REST (`src/Pescaderia.Api`)

ASP.NET Core 8 Web API sobre las mismas capas del sistema (Domain → Application → Infrastructure). Reutiliza los
servicios de `Application`, la base de datos y la auditoría; el proyecto MVC (`Pescaderia.Web`) sigue funcionando igual.

## Ejecutar
```bash
dotnet run --project src/Pescaderia.Api        # https://localhost:7090 · http://localhost:5090
```
Swagger (solo Desarrollo): `/swagger`. Al arrancar se crea o actualiza la base `PescaderiaDb` y se cargan los usuarios
`admin / Admin123!` y `cajero / Cajero123!` (igual que la app MVC).

## Autenticación
1. `POST /api/auth/login` con `{ "nombreUsuario": "admin", "password": "Admin123!" }`.
2. Responde `{ token, expiraUtc, usuario, permisos }`. Enviar `Authorization: Bearer <token>` en las demás llamadas.
3. 401 credenciales incorrectas · 423 cuenta bloqueada (5 intentos fallidos = 15 minutos) · 403 sin permiso.

Cada endpoint exige un permiso `Modulo.Accion` (el Administrador siempre los tiene todos). El administrador ajusta los
del Cajero con `PUT /api/roles/Cajero/permisos`.

Configuración (`appsettings.json`): `Jwt:Key` (mínimo 32 caracteres; **cámbiela en producción** con user-secrets o la
variable `Jwt__Key`), `Jwt:ExpiraMinutos` (60), `Cors:Origins` (orígenes del cliente web).

## Errores
Formato `application/problem+json`: regla de negocio incumplida → 400, recurso inexistente → 404, validación de campos →
400 con detalle por campo, error inesperado → 500 (sin detalles internos).

## Endpoints
| Método y ruta | Permiso | Historia |
|---|---|---|
| `POST /api/auth/login` · `GET /api/auth/me` · `POST /api/auth/logout` | público / sesión | HU-10 |
| `GET /api/dashboard` | sesión | — |
| `GET /api/productos?texto=&pagina=&tamano=` · `GET /api/productos/{id}` | Productos.Ver | HU-03 |
| `POST /api/productos` | Productos.Crear | HU-03 |
| `PUT /api/productos/{id}` · `PATCH /api/productos/{id}/estado` | Productos.Editar | HU-03 |
| `GET /api/catalogo?texto=&categoria=` | Ventas.Crear | HU-09 |
| `GET /api/suplidores` · `GET /api/suplidores/{id}` | Suplidores.Ver | HU-14 |
| `POST /api/suplidores` | Suplidores.Crear | HU-14 |
| `PUT /api/suplidores/{id}` · `PATCH /api/suplidores/{id}/estado` | Suplidores.Editar | HU-14 |
| `DELETE /api/suplidores/{id}` (400 si tiene entradas de mercancía: desactívelo) | Suplidores.Eliminar | HU-14 |
| `GET /api/entradas` · `GET /api/inventario/existencias?categoria=` | Entradas.Ver | HU-01, HU-04 |
| `GET /api/inventario?texto=&categoria=&nivel=` · `GET /api/inventario/resumen` | Inventario.Ver | HU-04 |
| `GET /api/inventario/alertas` (agotados y bajo el stock mínimo) | Inventario.Ver | HU-11 |
| `POST /api/entradas` | Entradas.Crear | HU-01 |
| `GET /api/ventas?desde=&hasta=&texto=` · `GET /api/ventas/{id}` | Ventas.Ver | HU-08 |
| `GET /api/ventas/calcular?productoId=&pesoLb=` · `POST /api/ventas` | Ventas.Crear | HU-02, HU-08 |
| `POST /api/ventas/{id}/devolucion` (solo ventas Delivery; la Fisica responde 400) | Ventas.Devolver | HU-08 |
| `GET /api/reservas?estado=Activa\|Cancelada` · `GET /api/reservas/{id}` · `GET /api/reservas/disponibilidad?productoId=` | Reservas.Ver | HU-21 |
| `POST /api/reservas` | Reservas.Crear | HU-21 |
| `POST /api/reservas/{id}/cancelar` | Reservas.Cancelar | HU-22 |
| `GET /api/cierre-caja?fecha=` | Caja.Ver | HU-05 |
| `GET /api/reportes/ventas?periodo=Diario\|Semanal\|Mensual&fecha=` | Caja.Ver | HU-13 |
| `GET /api/usuarios` · `GET /api/usuarios/{id}` | Usuarios.Ver | HU-10 |
| `POST /api/usuarios` | Usuarios.Crear | HU-10 |
| `PUT /api/usuarios/{id}` · `PATCH …/estado` · `POST …/desbloquear` · `PUT …/password` | Usuarios.Editar | HU-10 |
| `GET /api/roles` · `GET /api/roles/{rol}` | Roles.Ver | HU-10 |
| `PUT /api/roles/{rol}/permisos` | Roles.Editar | HU-10 |
| `GET /api/auditoria?desde=&hasta=&texto=` | Auditoria.Ver | HU-23 |
| `GET /health` | público | — |

Listados paginados responden `{ items, paginaActual, tamanoPagina, totalRegistros, totalPaginas, … }` (tamaño máximo 100).
Fechas `yyyy-MM-dd`; pesos con punto decimal. Ejemplo de venta:
```json
POST /api/ventas
{ "tipo": "Delivery", "direccionEntrega": "Calle 1 #5, Naco", "cliente": "María Pérez",
  "lineas": [ { "productoId": 1, "pesoLb": 3.5 }, { "productoId": 3, "pesoLb": 1.25 } ] }
```
`tipo` es `Fisica` (por defecto) o `Delivery` (exige `direccionEntrega`). Pesos y totales negativos o en cero responden 400.
`cliente` sale en la factura (si se omite: "Consumidor final"). Una cantidad mayor que la existencia responde 400 y no se descuenta nada; el peso sale de los lotes más antiguos primero (FIFO).
Solo las ventas `Delivery` se pueden devolver; una compra física no tiene devolución. Al devolver, el peso regresa a sus lotes.

## Límites actuales
- Las ventas validan contra la existencia física (pueden usar lo reservado); las reservas validan contra existencia − reservado. No hay anulaciones (HU-20); la devolución aplica solo a delivery. Las ventas hechas antes del Lote 5 no tienen lotes asociados.
- El token no se revoca en el servidor: si se desactiva un usuario, su token sigue válido hasta expirar.
- Estado de las 28 historias y endpoints por historia: [`Historias-de-Usuario.md`](Historias-de-Usuario.md).
