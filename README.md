# Sistema de Gestión de Pescadería – Grupo 2

ASP.NET Core MVC + SQL Server con **Arquitectura Limpia**. Backlog SCRUM de 28 historias (130 pts, sin HU-17; con reservas HU-21 y cancelación HU-22) en [`docs/Historias-de-Usuario.md`](docs/Historias-de-Usuario.md).

## Requisitos
- .NET SDK 8.0+ · Visual Studio 2022 (o `dotnet` CLI) · SQL Server / LocalDB

## Empezar
```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Pescaderia.Web
```
Abre `https://localhost:7080`. La cadena de conexión está en `src/Pescaderia.Web/appsettings.json`.

## Estructura
```
src/Pescaderia.Domain          reglas de negocio
src/Pescaderia.Application     casos de uso y contratos
src/Pescaderia.Infrastructure  EF Core / SQL Server
src/Pescaderia.Web             MVC
src/Pescaderia.Api             API REST con JWT y Swagger (docs/API.md)
tests/Pescaderia.Tests         xUnit + pruebas de arquitectura
docs/                          backlog, historias.json, arquitectura, equipo
scripts/github_setup.py        crea repo, etiquetas, issues y tablero SCRUM
```

## Publicar en GitHub y cargar el backlog (HU-00)
```bash
gh auth login
gh auth refresh -s project
python scripts/github_setup.py --dry-run                         # vista previa
python scripts/github_setup.py --colaboradores usuarioA,usuarioB,usuarioC
```
Crea el repo **privado**, 12 etiquetas, 7 épicas + 27 historias como issues y el GitHub Project
(campos Estimate, Priority y Estado con las 9 columnas). Agrega también a `profesorKelvis`.

**Pasos manuales:** la API de GitHub solo acepta *usuarios*, no correos. Invita a los correos de
[`docs/EQUIPO.md`](docs/EQUIPO.md) desde *Settings → Collaborators → Add people*, y agrega a todos
(y a profesorKelvis) al Project desde *Project → Settings → Manage access*.

## Flujo de trabajo
Ramas `feature/<n>-descripcion` → Pull Request a `main` → CI + revisión de un compañero (ver DoD en el backlog).

## Cómo ejecutar (Visual Studio 2022 + SQL Server)

1. Abrir la solución `.sln` en Visual Studio 2022 (carga de trabajo *ASP.NET y desarrollo web*, .NET 8).
2. Cadena de conexión: `src/Pescaderia.Web/appsettings.json` (por defecto **LocalDB**: `(localdb)\MSSQLLocalDB`). Para SQL Server Express use `Server=.\SQLEXPRESS;Database=PescaderiaDb;Trusted_Connection=True;TrustServerCertificate=True`.
3. Establecer **Pescaderia.Web** como proyecto de inicio y pulsar F5. Al arrancar se crea la base `PescaderiaDb`, los usuarios iniciales y, en Desarrollo, 4 productos de ejemplo.
4. Usuarios iniciales (se crean la primera vez, solo si la tabla `Usuarios` está vacía; cambiar en producción con `Seed:AdminPassword` / `Seed:CajeroPassword` en *user-secrets*):

   | Usuario | Contraseña | Rol |
   |---------|-----------|-----|
   | `admin` | `Admin123!` | Administrador |
   | `cajero` | `Cajero123!` | Cajero |

   **¿No puede entrar?** (clave olvidada, cuenta bloqueada o base con usuarios anteriores): en `appsettings.Development.json` agregue
   `"Seed": { "RestablecerPasswords": true }`, ejecute una vez y quítelo. Solo actúa en Desarrollo y deja `admin` y `cajero` con las claves de la tabla.
5. Pruebas: menú *Prueba → Ejecutar todas las pruebas* (o `dotnet test`).

### Migraciones (recomendado para entregar)
Sin migraciones el esquema se crea con `EnsureCreated`. Para usar migraciones: eliminar la base, y en *Consola del Administrador de paquetes* (proyecto predeterminado `Pescaderia.Infrastructure`):

```
Add-Migration Inicial -StartupProject Pescaderia.Web
Update-Database -StartupProject Pescaderia.Web
```
Ver trazabilidad del sprint en `docs/Sprint-1.md`.

## Mejoras recientes
- **Lote 1:** interfaz con Bootstrap 5.3 (barra lateral, tablero de inicio), búsqueda y paginación en los listados y
  edición de productos y suplidores.
- **Lote 2:** permisos por módulo (`Modulo.Accion`) con pantalla *Roles y permisos*, bitácora de auditoría automática,
  gestión de usuarios con bloqueo de cuenta, estado activo/inactivo y páginas de error amigables.

- **Lote 4:** ventas físicas y por delivery (solo el delivery se devuelve), ventas sin importes negativos, reservas y su
  cancelación con motivo (HU-21/HU-22), eliminar y actualizar suplidores, y `Actualizar`/`Eliminar` en los repositorios.
  Agrega columnas en `Ventas` y la tabla `Reservas` (se actualiza sola al iniciar o con `database/Lote4_reservas_delivery.sql`).
- **Lote 5:** inventario visible en la web (`/Inventario`) con alertas de stock bajo o agotado (HU-04, HU-11), salida de
  inventario por FIFO que nunca deja el stock en negativo (HU-19), nombre del cliente en la factura, descripción en el catálogo,
  página `/Arquitectura` y diseño renovado. Agrega columnas y la tabla `SalidasLote` (se actualiza sola al iniciar o con
  `database/Lote5_inventario_fifo.sql`).

Detalle en [`docs/MEJORAS.md`](docs/MEJORAS.md). **El Lote 2 agrega tablas y columnas:** una base existente se actualiza sola
al iniciar la aplicación (o con `database/Lote2_actualizar_esquema.sql`); no hace falta recrearla.

### Seguridad en una frase
Cada acción exige un permiso (`[Authorize(Policy = Permisos.ProductosEditar)]`). El **Administrador** siempre los tiene todos; el
resto de roles recibe los que el administrador marque en *Roles y permisos*. Cinco intentos fallidos de inicio de sesión bloquean
la cuenta 15 minutos, y todo queda en la *Bitácora*.

## API REST (Lote 3)
`dotnet run --project src/Pescaderia.Api` → Swagger en `https://localhost:7090/swagger`. Ver [`docs/API.md`](docs/API.md) y el estado de las
historias en [`docs/Historias-de-Usuario.md`](docs/Historias-de-Usuario.md).
