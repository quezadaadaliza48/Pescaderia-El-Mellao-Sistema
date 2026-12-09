# Mejoras

## Lote 1: experiencia de uso y listados

Objetivo: acercar el sistema al nivel de interfaz y usabilidad de VETCLINIC (Bootstrap 5.3, barra lateral,
listados con búsqueda y paginación, CRUD completo), **sin cambiar la arquitectura ni las interfaces existentes**
(las pruebas actuales siguen compilando sin cambios).

## Qué cambió

| Área | Cambio |
|------|--------|
| Interfaz | Bootstrap 5.3 y Bootstrap Icons **locales** (`wwwroot/lib`, funciona sin internet). Layout con barra lateral responsive (menú desplegable en móvil), menú por rol con enlace activo, alertas descartables y menú de usuario. |
| Inicio | Tablero con KPIs del día. Administrador: ventas, ingresos, libras, inventario, productos sin existencias y más vendidos. Cajero: solo sus ventas del día. |
| Listados | Búsqueda y paginación en Productos, Suplidores, Entradas e Historial de ventas. Control `_Paginacion` reutilizable que conserva los filtros. Parámetros fuera de rango se corrigen (página 0, tamaño 500, ítems nulos). |
| Ventas | Historial por rango de fechas, búsqueda por cajero o número de ticket, y totales del período (no solo de la página). |
| Productos | Pantalla **Editar** (nombre, categoría, costo y %); sugerencias de categoría; nombre único sin distinguir mayúsculas. Reemplaza a la pantalla `Precio`. |
| Suplidores | Pantalla **Editar**; nombre único al crear y al editar. |
| Calidad | `ListadosService` + `IListadosRepositorio` (lecturas en SQL con `AsNoTracking`, filtro y paginación en el servidor). 19 pruebas nuevas en `MejorasTests`. |

## Sin cambios de esquema
No se agregaron columnas ni tablas: **no hace falta recrear la base ni crear migraciones** para este lote.

## Archivos nuevos
`Application/Listados/*`, `Application/Abstractions/IListadosRepositorio.cs`,
`Infrastructure/Repositorios/ListadosRepositorio.cs`, `Web/Views/Shared/_Paginacion.cshtml`,
`Web/Views/{Productos,Suplidores}/{Editar,_Form}.cshtml`, `Web/wwwroot/lib/*`, `tests/.../MejorasTests.cs`.

## Archivo eliminado
`Web/Views/Productos/Precio.cshtml` (la acción `Precio` pasó a `Editar`).

---

## Lote 2: seguridad y trazabilidad (al estilo VETCLINIC)

Se portaron de VETCLINIC las ideas de seguridad y auditoría, adaptadas a la Arquitectura Limpia del proyecto
(sin ASP.NET Identity: se mantiene la autenticación propia con contraseñas PBKDF2).

| Área | Cambio |
|------|--------|
| Permisos | Catálogo `Modulo.Accion` (`Productos.Editar`, `Ventas.Crear`...) en `Application/Seguridad/Permisos.cs`. Las políticas se crean al vuelo (`PermisoPolicyProvider`) y se evalúan con `PermisoAuthorizationHandler` (permisos por rol en caché 5 min). Todos los controladores usan `[Authorize(Policy = ...)]` en lugar de roles fijos. |
| Roles y permisos | Pantalla `/Roles`: el administrador marca qué permisos tiene cada rol. El rol **Administrador** siempre tiene todos y no se puede restringir. Lo que se quite a propósito **no se vuelve a agregar** al reiniciar (el sembrado solo asigna los permisos nuevos). |
| Menú y botones | El menú lateral y los botones de crear/editar aparecen solo si el usuario tiene el permiso. |
| Auditoría | Cada cambio de **productos, suplidores, usuarios y lotes** se registra solo (campo por campo, con valor anterior y nuevo) mediante un interceptor de EF Core; las contraseñas se muestran como `***`. Los eventos de negocio (inicio/cierre de sesión, intentos fallidos, cambios de permisos) se registran con `AuditoriaService`. Pantalla `/Auditoria` con filtros y paginación. |
| Usuarios | Pantalla `/Usuarios`: crear, editar nombre y rol, activar/desactivar, restablecer contraseña y desbloquear. Reglas: no se puede desactivar la propia cuenta y siempre debe quedar un administrador activo. |
| Bloqueo de cuenta | 5 intentos fallidos consecutivos bloquean la cuenta 15 minutos (`Usuario.RegistrarIntentoFallido`). El mensaje de credenciales incorrectas es genérico. |
| Activo/inactivo | Productos y suplidores se pueden desactivar: no se venden ni se reciben, y no aparecen en la venta ni en la entrada de mercancía (se conserva su historial). |
| Errores | `GlobalExceptionMiddleware` registra la excepción con ruta y usuario y muestra una página amigable (500); las rutas inexistentes muestran una página 404. |

### Cambios en la base de datos
Nuevas tablas `Permisos`, `RolPermisos` y `AuditLogs`; nuevas columnas `Productos.Activo`, `Suplidores.Activo`,
`Usuarios.IntentosFallidos` y `Usuarios.BloqueadoHastaUtc`. Una base **existente** se actualiza sola al iniciar
(`ActualizacionEsquema`, instrucciones idempotentes); también se puede ejecutar `database/Lote2_actualizar_esquema.sql`.
Una base nueva se crea ya con el esquema completo. Si el equipo usa migraciones, debe eliminar la base y crear una migración nueva.

### Archivos nuevos principales
`Domain/Entities/{Permiso,RolPermiso,AuditLog}.cs`, `Application/Seguridad/{Permisos,PermisoService,UsuarioAdminService,AuditoriaService}.cs`,
`Application/Abstractions/{IPermisoRepositorio,IAuditoriaRepositorio,IUsuarioActual}.cs`,
`Infrastructure/Persistence/{AuditoriaInterceptor,ActualizacionEsquema,UsuarioSistema}.cs`, `Infrastructure/Repositorios/{PermisoRepositorio,AuditoriaRepositorio}.cs`,
`Web/Authorization/*`, `Web/Middleware/GlobalExceptionMiddleware.cs`, `Web/Seguridad/UsuarioActualHttp.cs`,
`Web/Controllers/{Usuarios,Roles,Auditoria,Error}Controller.cs`, `Web/Views/{Usuarios,Roles,Auditoria,Error}/*`, `tests/.../Lote2Tests.cs`.

### Cómo probarlo
1. Inicie sesión como `admin` y abra *Seguridad → Roles y permisos → Cajero*: marque `Productos.Ver` y guarde.
2. Cierre sesión y entre como `cajero`: ahora aparece *Productos y precios* (solo lectura: sin botones de crear/editar).
3. Como `admin`, abra la *Bitácora*: verá el inicio de sesión y el cambio de permisos.
4. Escriba 5 veces una contraseña incorrecta para `cajero`: la cuenta se bloquea; el administrador la desbloquea en *Usuarios*.

### Inicio de sesión (igual que VETCLINIC)
- Página de acceso de pantalla completa con panel de marca y formulario: ver/ocultar contraseña, *Recordar mi sesión* (7 días),
  mensajes de error en un recuadro y aviso de cuenta bloqueada con los minutos restantes (`Views/Account/Login.cshtml`, `wwwroot/css/login.css`).
- **Corrección:** la cookie de sesión ya no se marca `Secure` en Desarrollo, así que el login también funciona si se abre por `http://localhost:5080`
  (antes la sesión "entraba" pero volvía al formulario). En producción sigue siendo solo HTTPS.
- **Rescate de credenciales:** `Seed:RestablecerPasswords` (solo Desarrollo) deja `admin` y `cajero` con su clave inicial, activos y desbloqueados.

## Lote 3: API REST

Nuevo proyecto `src/Pescaderia.Api` (ASP.NET Core Web API, JWT, Swagger, CORS) que expone los casos de uso existentes
sin duplicar lógica: usa los servicios de `Application`, la misma base de datos, los mismos permisos `Modulo.Accion` y la
misma auditoría. Detalle de endpoints en [`API.md`](API.md).

| Área | Cambio |
|------|--------|
| API | Controladores de auth, productos, catálogo, suplidores, entradas, inventario, ventas, cierre de caja, reportes, usuarios, roles, auditoría y tablero. Errores en `ProblemDetails`. |
| HU-13 | `ReporteVentasService`: ventas por día, semana (lunes a domingo) o mes, con detalle por día y por producto. |
| HU-04 / HU-09 | Existencias por categoría y catálogo de productos activos (sin costos). |
| Pruebas | `ReporteVentasTests` y una prueba de arquitectura para `Pescaderia.Api`. |
| Esquema | Sin cambios de base de datos. |

## Lote 4: delivery, devoluciones, reservas y suplidores

| Área | Cambio |
|------|--------|
| Tipo de venta | Cada venta es **Compra física** o **Delivery** (con dirección de entrega). La factura/ticket muestra el tipo, la dirección y si fue devuelta con su motivo. |
| Devoluciones | Solo las ventas por **delivery** se pueden devolver (`Venta.Devolver`, motivo obligatorio, una sola vez). La compra física no tiene devolución: el botón no aparece y el dominio/API lo rechazan. Las ventas devueltas no cuentan en cierre de caja, reportes ni totales. Permiso `Ventas.Devolver` (solo Administrador por defecto). |
| Ventas negativas | Rechazo de pesos, subtotales y totales negativos o en cero en el dominio, el servicio y la pantalla (incluye pesos tan pequeños que el subtotal redondea a 0.00). |
| HU-21 Reservas | Entidad `Reserva`, `ReservaService`, pantalla `/Reservas` y `api/reservas`. Disponible = existencia − reservado; nunca se reserva de más. |
| HU-22 Cancelación | Cancelar con motivo libera el peso y conserva el registro; auditado. |
| Suplidores | Se agrega **Eliminar** (permiso `Suplidores.Eliminar`); se bloquea si el suplidor tiene entradas de mercancía (hay que desactivarlo). Actualizar ya existía y ahora pasa por el repositorio. |
| Repositorios | `Actualizar`/`Eliminar` en producto, suplidor y reserva; `Actualizar` en venta. Ver `ARQUITECTURA.md`. |
| Pruebas | `Lote4Tests` y fakes actualizados. |

**Base de datos:** nuevas columnas en `Ventas` y tabla `Reservas`. Una base existente se actualiza sola al iniciar
(`ActualizacionEsquema`) o con `database/Lote4_reservas_delivery.sql`. Los permisos nuevos se siembran solos.

## Lote 5: inventario visible, alertas, FIFO y cliente en la factura

| Área | Cambio |
|------|--------|
| HU-04 Inventario web | Pantalla `/Inventario` (menú *Inventario y precios*): existencia, reservado, libre, barra de nivel, filtros y tarjetas de resumen. API: `GET /api/inventario` y `/resumen`. Permiso nuevo `Inventario.Ver` (Administrador y Cajero). |
| HU-11 Alertas | `Producto.StockMinimoLb` (se edita al crear/editar el producto o en la propia pantalla). Alerta roja si se agotó y amarilla si está en o bajo el mínimo: banner en el tablero, campana en el encabezado, contador en el menú y `GET /api/inventario/alertas`. |
| HU-19 FIFO | Cada venta descuenta de los lotes más antiguos primero y guarda de qué lote salió (`SalidaLote`). Si falta inventario se rechaza **toda** la venta: nunca hay stock negativo (también con varias líneas del mismo producto). Al devolver una venta por delivery el peso vuelve a su lote. |
| Cliente en la factura | `Venta.ClienteNombre` ("Consumidor final" si se deja vacío) y `Observaciones` (HU-12). El ticket muestra *Factura a nombre de*, el historial muestra y busca por cliente. |
| HU-09 Catálogo | `Producto.Descripcion` se edita en el producto y sale en `GET /api/catalogo`. |
| Nueva venta | Muestra la existencia de cada producto, deshabilita los agotados y avisa si el peso supera el inventario. |
| Arquitectura | Página `/Arquitectura` con las capas y sus elementos, y tabla CRUD de repositorios (`ILoteRepositorio` ahora tiene Obtener, Actualizar y Eliminar). |
| Diseño | Tema nuevo (paleta del login, tipografía DM Sans, tarjetas, chips de estado, animaciones suaves). |
| Pruebas | `Lote5Tests` (33 casos) y fakes actualizados: las ventas de las pruebas anteriores ahora cargan inventario antes de vender. |

**Base de datos:** columnas `Productos.StockMinimoLb/Descripcion`, `Ventas.ClienteNombre/Observaciones` y tabla `SalidasLote`.
Una base existente se actualiza sola al iniciar o con `database/Lote5_inventario_fifo.sql`. Las ventas anteriores quedan como
"Consumidor final" y sin lotes asociados (su devolución no mueve inventario porque nunca lo descontaron).

**Regla a tener en cuenta:** una venta puede usar mercancía reservada (el límite de venta es la existencia física); lo reservado solo
reduce lo *libre* para nuevas reservas y para la alerta.

## Pendiente (siguientes lotes, comparado con VETCLINIC)

1. **Mermas y cuarentena de lotes** (HU-06) y alerta de lotes por vencer (HU-25).
2. **Reportes**: ticket y cierre de caja en PDF (QuestPDF) y exportación a Excel (ClosedXML).
3. **Cambio de contraseña obligatorio** en el primer inicio de sesión y política de contraseñas más estricta.
4. Validar en cada petición que el usuario siga activo (hoy una sesión abierta dura hasta que expira la cookie).
5. Gráficos en el tablero (Chart.js) y notificaciones de stock bajo.
