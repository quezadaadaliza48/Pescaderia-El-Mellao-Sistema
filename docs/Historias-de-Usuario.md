# Historias de usuario – Sistema de Gestión de Pescadería (Grupo 2)

Las 28 historias del Product Backlog con su estado real en el código y los endpoints de la API (`src/Pescaderia.Api`). Fuente original de las historias: `docs/historias.json` (allí HU-21 y HU-22 siguen siendo Trazabilidad y Márgenes, que en este documento pasan a HU-27 y HU-28).

## Resumen

| Estado | Historias | Puntos |
|---|--:|--:|
| Implementada | 14 | 65 |
| Parcial | 2 | 8 |
| Pendiente | 12 | 57 |
| **Total** | **28** | **130** |

## Tabla consolidada

| ID | Título | Épica | Pts | MoSCoW | Estado | Endpoints |
|---|---|---|--:|---|---|---|
| HU-00 | Creación del repositorio y definición de la solución en Visual Studio con Arquitectura Limpia | E0 | 8 | Must have | Implementada | 1 |
| HU-02 | Cálculo automático del precio por peso | E2 | 3 | Must have | Implementada | 2 |
| HU-03 | Actualización centralizada de precios de venta | E4 | 5 | Must have | Implementada | 5 |
| HU-13 | Reporte de ventas por periodos (diario, semanal, mensual) | E5 | 8 | Must have | Implementada | 1 |
| HU-16 | Registro de faenas y líneas de captura | E6 | 8 | Must have | Pendiente | 0 |
| HU-19 | Salida de inventario por FIFO (PEPS) en cada venta | E1 | 8 | Must have | Implementada | 1 |
| HU-05 | Registro diario de ingresos y cierres de caja | E2 | 5 | Must have | Implementada | 1 |
| HU-08 | Emisión de ticket o factura simplificada para el cliente | E2 | 5 | Must have | Implementada | 2 |
| HU-21 | Reservas de productos para clientes | E2 | 5 | Should have | Implementada | 4 |
| HU-22 | Cancelación de reservas con motivo | E2 | 3 | Should have | Implementada | 1 |
| HU-27 | Trazabilidad de lotes (hacia atrás y hacia adelante) | E5 | 8 | Must have | Pendiente | 0 |
| HU-01 | Registro de entrada de mercancía por peso | E1 | 5 | Must have | Implementada | 2 |
| HU-10 | Control de roles de usuario (Administrador y Cajero) | E4 | 5 | Must have | Implementada | 13 |
| HU-15 | Respaldo y recuperación de datos del sistema | E4 | 5 | Should have | Pendiente | 0 |
| HU-04 | Consulta rápida de inventario disponible | E1 | 3 | Should have | Implementada | 3 |
| HU-28 | Reporte de márgenes de ganancia | E5 | 5 | Should have | Pendiente | 0 |
| HU-09 | Catálogo digital de productos y descripciones | E2 | 3 | Should have | Parcial | 1 |
| HU-18 | Gestión de clientes y lista de precios por tipo de cliente | E2 | 5 | Should have | Pendiente | 0 |
| HU-25 | Alertas de lotes próximos a vencer y bloqueo de lotes vencidos | E1 | 5 | Should have | Pendiente | 0 |
| HU-23 | Bitácora de auditoría de operaciones sensibles | E4 | 5 | Should have | Parcial | 1 |
| HU-06 | Gestión de productos dañados o mermas | E1 | 3 | Should have | Pendiente | 0 |
| HU-20 | Anulación de ventas con motivo | E2 | 3 | Should have | Pendiente | 0 |
| HU-11 | Alerta de stock mínimo o productos agotados | E1 | 3 | Could have | Implementada | 1 |
| HU-12 | Registro de observaciones en el servicio al cliente | E2 | 2 | Could have | Pendiente | 0 |
| HU-24 | Registro de temperatura de cámaras y alerta fuera de rango | E1 | 3 | Could have | Pendiente | 0 |
| HU-26 | Cuentas por cobrar y por pagar | E5 | 5 | Could have | Pendiente | 0 |
| HU-07 | Consulta de historial de precios y compras a suplidores | E3 | 2 | Could have | Pendiente | 0 |
| HU-14 | Registro y gestión de datos de suplidores frecuentes | E3 | 2 | Won't have | Implementada | 6 |

## Detalle


### E0 · Fundación técnica y gestión del proyecto

#### HU-00 · Creación del repositorio y definición de la solución en Visual Studio con Arquitectura Limpia

**Como** equipo de desarrollo del Grupo 2, **quiero** crear el repositorio en GitHub y definir la solución en Visual Studio aplicando Arquitectura Limpia, **para** contar con una base técnica ordenada y mantenible, con las dependencias entre capas bien definidas, sobre la cual construir el resto de las historias.

- Módulo: Arquitectura · Valor de negocio: 100 · Estimación: 8 pts · Prioridad: Must have · Origen: Mandato del proyecto (tarea SCRUM + Arquitectura Limpia)
- Dependencias: ninguna
- **Estado:** Implementada. Solución por capas (Domain, Application, Infrastructure, Web, Api, Tests) y CI. Los pasos de GitHub (repositorio, colaboradores, tablero) siguen siendo manuales o con `scripts/github_setup.py`.
- **Endpoints:** `GET /health`

**Criterios de aceptación**

1. *Repositorio y accesos del equipo* — **Dado que** que el repositorio fue creado en GitHub y el proyecto SCRUM fue configurado, **cuando** se revisan los colaboradores del repositorio y los miembros del proyecto, **entonces** todos los integrantes del grupo y la cuenta profesorKelvis tienen acceso al repositorio y al proyecto SCRUM.
2. *Estructura de Arquitectura Limpia* — **Dado que** que la solución se abre en Visual Studio, **cuando** se revisan las referencias entre proyectos, **entonces** Domain no depende de ninguna capa, Application depende solo de Domain, Infrastructure depende de Application y Web depende de Application e Infrastructure.
3. *Compilación y arranque* — **Dado que** que la solución fue clonada desde la rama main, **cuando** se ejecuta dotnet build y se inicia la aplicación Web, **entonces** la solución compila sin errores y la aplicación MVC muestra la página de inicio.

**Reglas de negocio**

- Dependencias entre capas: Domain no depende de nadie; Application depende solo de Domain; Infrastructure depende de Application; Web (MVC) depende de Application e Infrastructure.

**Tareas**

- [ ] Crear el repositorio privado en GitHub con README y .gitignore de Visual Studio
- [ ] Confirmar que cada integrante tiene cuenta de GitHub y agregarlo al repositorio
- [ ] Agregar a profesorKelvis al repositorio
- [ ] Crear el GitHub Project (tablero SCRUM) con columnas, Estimate y Priority
- [ ] Agregar a todos los integrantes y a profesorKelvis al proyecto SCRUM
- [ ] Crear la solución en Visual Studio: Domain, Application, Infrastructure, Web (MVC) y proyecto de pruebas
- [ ] Configurar las referencias entre proyectos según Arquitectura Limpia y la cadena de conexión
- [ ] Hacer el primer commit y publicar la rama (convención: feature/<n>-descripcion)
- [ ] Cargar el Product Backlog (HU-01 en adelante)


### E2 · Ventas y Facturación

#### HU-02 · Cálculo automático del precio por peso

**Como** cajero, **quiero** ingresar el peso en libras del producto seleccionado y que el sistema calcule automáticamente el total a pagar multiplicándolo por su precio, **para** evitar usar calculadoras manuales y reducir errores de cobro.

- Módulo: Ventas · Valor de negocio: 95 · Estimación: 3 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-00, HU-03
- **Estado:** Implementada. Total = precio/lb × peso, redondeado a 2 decimales; peso debe ser > 0.
- **Endpoints:** `GET /api/ventas/calcular?productoId=&pesoLb=`, `POST /api/ventas`

**Criterios de aceptación**

1. *Cálculo correcto* — **Dado que** que se selecciona un tipo de pescado con precio fijo por libra, **cuando** el cajero introduce el peso exacto (ej. 3.5 libras), **entonces** el sistema calcula y muestra de forma inmediata el monto total exacto a pagar.

**Reglas de negocio**

- [Parcial RN-01] Ningún producto se puede vender si no tiene un precio fijado por el Administrador en la lista de precios activa.
- [Parcial RN-02] El peso ingresado para la venta debe ser mayor que 0.00 lbs/kg.
- [Parcial RNF-01] El total se calcula y presenta en menos de 500 ms en el 99% de las transacciones.


### E4 · Administración, Seguridad y Mantenimiento

#### HU-03 · Actualización centralizada de precios de venta

**Como** administrador, **quiero** actualizar los precios de venta aplicando un porcentaje sobre el costo pagado al proveedor, **para** garantizar precios fijos y evitar desactualizaciones que confundan al cliente.

- Módulo: Administración · Valor de negocio: 90 · Estimación: 5 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-00, HU-10
- **Estado:** Implementada. Precio = costo × (1 + %/100). Las ventas siguientes usan el precio nuevo.
- **Endpoints:** `GET /api/productos`, `GET /api/productos/{id}`, `POST /api/productos`, `PUT /api/productos/{id}`, `PATCH /api/productos/{id}/estado`

**Criterios de aceptación**

1. *Actualización de lista* — **Dado que** que el administrador modifica el costo de un producto o el porcentaje de ganancia, **cuando** guarda los cambios, **entonces** todos los registros de ventas subsecuentes aplican el nuevo precio fijo de manera automática.

**Reglas de negocio**

- [Parcial RN-01] Ningún producto se puede vender si no tiene un precio fijado por el Administrador.
- [Parcial RNF-02] El 100% de las peticiones administrativas se valida con autenticación y autorización (Token/Claims).


### E5 · Reportes y Trazabilidad

#### HU-13 · Reporte de ventas por periodos (diario, semanal, mensual)

**Como** administrador, **quiero** generar reportes consolidados de ventas filtrados por día, semana o mes, **para** analizar el rendimiento comercial de la pescadería sin complicaciones.

- Módulo: Reportes · Valor de negocio: 90 · Estimación: 8 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-02, HU-08
- **Estado:** Implementada. Reporte diario, semanal (lunes a domingo) o mensual con ingresos, libras, detalle por día y por producto. Nuevo en este lote.
- **Endpoints:** `GET /api/reportes/ventas?periodo=Diario|Semanal|Mensual&fecha=`

**Criterios de aceptación**

1. *Filtrado de reportes* — **Dado que** que el administrador selecciona un rango de fechas (ej. semanal), **cuando** genera el reporte, **entonces** el sistema muestra el total de ingresos y volumen de productos vendidos en ese periodo.


### E6 · Capturas y Faenas

#### HU-16 · Registro de faenas y líneas de captura

**Como** encargado de captura (capitán), **quiero** registrar una faena con embarcación, fecha y responsable, y sus líneas de captura (especie, cantidad, peso en kg, calidad y zona de pesca), **para** que el sistema calcule los pesos totales y genere los lotes que ingresan a la cámara fría.

- Módulo: Capturas · Valor de negocio: 90 · Estimación: 8 pts · Prioridad: Must have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-00
- **Estado:** Pendiente. Requiere entidades nuevas: Faena, Captura, Embarcación, y generar lotes al confirmar.

**Criterios de aceptación**

1. *Confirmación de faena* — **Dado que** que el encargado registró una faena en estado Borrador con al menos una línea de captura, **cuando** confirma la faena, **entonces** el sistema genera un lote con código único por cada línea y lo ingresa a la cámara asignada.
2. *Peso inválido* — **Dado que** que el encargado agrega una línea de captura con peso en cero o negativo, **cuando** intenta guardar, **entonces** el sistema rechaza la línea y muestra el mensaje de validación.
3. *Faena confirmada* — **Dado que** que la faena ya fue confirmada, **cuando** el encargado intenta editar una captura, **entonces** el sistema solo permite corregirla mediante un ajuste auditado.

**Reglas de negocio**

- [Doc. RN-06] Una faena confirmada no se elimina; solo se anula con motivo.
- [Doc. RF-01] La captura solo se edita mientras la faena esté en estado Borrador; confirmada, solo se corrige con un ajuste auditado.


### E1 · Inventario y Cámaras Frías

#### HU-19 · Salida de inventario por FIFO (PEPS) en cada venta

**Como** vendedor, **quiero** que el sistema asigne automáticamente los lotes más antiguos al despachar una venta, **para** evitar que el producto se dañe en la cámara y garantizar la trazabilidad de cada línea vendida.

- Módulo: Inventario · Valor de negocio: 90 · Estimación: 8 pts · Prioridad: Must have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-01, HU-02
- **Estado:** Implementada. `VentaService` descuenta el peso de los lotes más antiguos primero (índice `(ProductoId, FechaEntradaUtc)`), guarda de qué lote salió cada libra en `SalidaLote` y rechaza la venta completa si falta inventario (el stock nunca queda en negativo). Si la venta es por delivery y se devuelve, el peso regresa a su lote. Pendiente de esta historia: lotes en cuarentena/merma (HU-06) y ofrecer venta parcial.
- **Endpoints:** `POST /api/ventas`

**Criterios de aceptación**

1. *Venta que abarca varios lotes* — **Dado que** que existen dos lotes disponibles de la misma especie, **cuando** se vende un peso mayor al del lote más antiguo, **entonces** el sistema agota primero el lote más antiguo, toma el resto del siguiente y registra un movimiento de salida por cada lote.
2. *Stock insuficiente* — **Dado que** que el peso solicitado supera la disponibilidad total, **cuando** se intenta confirmar la venta, **entonces** el sistema revierte la transacción sin descontar nada y ofrece una venta parcial.
3. *Lote bloqueado* — **Dado que** que un lote está en cuarentena o en merma, **cuando** el sistema busca lotes para despachar, **entonces** el lote queda excluido de la asignación.

**Reglas de negocio**

- [Parcial RN-03] La salida de inventario se descuenta del lote con fecha de ingreso más antigua (PEPS/FIFO).
- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.
- [Doc. RN-03 / RNF-05] No se permite stock negativo; las ventas e inventario se procesan en transacciones atómicas.


### E2 · Ventas y Facturación

#### HU-05 · Registro diario de ingresos y cierres de caja

**Como** administrador, **quiero** generar un resumen diario automático de lo vendido y el dinero recibido, **para** compararlo fácilmente con lo que falta por suplir y evitar diferencias de caja.

- Módulo: Ventas / Administración · Valor de negocio: 85 · Estimación: 5 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-02, HU-08
- **Estado:** Implementada. Totales del día por cajero y por producto.
- **Endpoints:** `GET /api/cierre-caja?fecha=`

**Criterios de aceptación**

1. *Cierre de caja diario* — **Dado que** que finaliza la jornada laboral, **cuando** el administrador solicita el reporte de cierre, **entonces** el sistema totaliza los ingresos del día de forma consolidada.

#### HU-08 · Emisión de ticket o factura simplificada para el cliente

**Como** cliente, **quiero** recibir un comprobante o ticket con el detalle del peso, tipo de pescado y precio total, **para** verificar la transparencia del cobro y evitar confusiones o quejas al pagar.

- Módulo: Ventas · Valor de negocio: 85 · Estimación: 5 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-02
- **Estado:** Implementada. Ticket con peso, precio por libra y total de cada línea; el precio queda congelado en la venta. La factura muestra el tipo de venta (compra física o delivery), la dirección de entrega y, si aplica, que fue devuelta con su motivo. Las devoluciones existen solo para delivery (`POST /api/ventas/{id}/devolucion`): la compra física no tiene devolución. Las ventas devueltas no cuentan como ingreso en cierre de caja ni reportes. No se aceptan pesos ni totales negativos o en cero.
- **Endpoints:** `GET /api/ventas`, `GET /api/ventas/{id}`

**Criterios de aceptación**

1. *Generación de ticket* — **Dado que** que la venta ha sido procesada y cobrada, **cuando** se completa la transacción, **entonces** el sistema genera un detalle con el peso exacto, precio por libra y total pagado.


### E5 · Reportes y Trazabilidad

#### HU-27 · Trazabilidad de lotes (hacia atrás y hacia adelante)

**Como** administrador, **quiero** ingresar un código de lote o de factura y ver su recorrido completo (origen, movimientos y clientes), **para** responder rápido ante un problema de calidad y demostrar de dónde viene el producto y a quién se vendió.

- Módulo: Trazabilidad · Valor de negocio: 85 · Estimación: 8 pts · Prioridad: Must have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-16, HU-19
- **Estado:** Pendiente. Depende de HU-16 y HU-19 (enlace venta → lote → origen).

**Criterios de aceptación**

1. *Trazabilidad hacia atrás* — **Dado que** que una línea de venta tiene lote asignado, **cuando** el usuario ingresa el número de factura, **entonces** el sistema muestra el lote, la faena o proveedor de origen, la fecha, la zona y el responsable.
2. *Trazabilidad hacia adelante* — **Dado que** que un lote fue vendido a varios clientes, **cuando** el usuario consulta el código del lote, **entonces** el sistema lista todos los clientes que lo recibieron y las cantidades.

**Reglas de negocio**

- [Doc. RN-01] Todo producto pertenece a un lote; el enlace VentaDetalle → Lote → (Captura/Faena o Compra/Proveedor) habilita la trazabilidad.


### E1 · Inventario y Cámaras Frías

#### HU-01 · Registro de entrada de mercancía por peso

**Como** administrador, **quiero** registrar la entrada de pescado y mariscos de los suplidores indicando su peso en kilogramos/libras, **para** controlar de manera exacta la mercancía que ingresa a los congeladores.

- Módulo: Inventario · Valor de negocio: 80 · Estimación: 5 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-00, HU-14
- **Estado:** Implementada. Cada entrada crea un lote con código único. Solo se maneja libras (no hay selector de kg).
- **Endpoints:** `GET /api/entradas`, `POST /api/entradas`

**Criterios de aceptación**

1. *Registro exitoso* — **Dado que** que el administrador se encuentra en el módulo de compras, **cuando** ingresa los datos del suplidor, el tipo de pescado y su peso en libras, **entonces** el sistema guarda la entrada y actualiza el inventario disponible.
2. *Datos incompletos* — **Dado que** que el administrador omite el peso del producto, **cuando** intenta guardar, **entonces** el sistema muestra una alerta de campo obligatorio y no registra la entrada.

**Reglas de negocio**

- [Doc. RN-01] Todo producto en inventario pertenece a un lote; no existe stock sin lote.


### E4 · Administración, Seguridad y Mantenimiento

#### HU-10 · Control de roles de usuario (Administrador y Cajero)

**Como** administrador, **quiero** restringir el acceso al sistema mediante roles de usuario diferenciados, **para** evitar que los cajeros modifiquen precios o accedan a los reportes financieros sensibles.

- Módulo: Seguridad · Valor de negocio: 80 · Estimación: 5 pts · Prioridad: Must have · Origen: Parcial
- Dependencias: HU-00
- **Estado:** Implementada. Login con JWT, roles Administrador/Cajero y permisos Modulo.Accion editables por rol; bloqueo tras 5 intentos fallidos.
- **Endpoints:** `POST /api/auth/login`, `GET /api/auth/me`, `POST /api/auth/logout`, `GET /api/roles`, `GET /api/roles/{rol}`, `PUT /api/roles/{rol}/permisos`, `GET /api/usuarios`, `GET /api/usuarios/{id}`, `POST /api/usuarios`, `PUT /api/usuarios/{id}`, `PATCH /api/usuarios/{id}/estado`, `POST /api/usuarios/{id}/desbloquear`, `PUT /api/usuarios/{id}/password`

**Criterios de aceptación**

1. *Acceso restringido de cajero* — **Dado que** que un usuario con rol de cajero intenta modificar la configuración de precios, **cuando** intenta guardar, **entonces** el sistema deniega el permiso y muestra un mensaje de restricción.

**Reglas de negocio**

- [Parcial RNF-02] Cualquier acceso no autorizado a cambio de precios debe ser rechazado e informado.


### E4 · Administración, Seguridad y Mantenimiento

#### HU-15 · Respaldo y recuperación de datos del sistema

**Como** administrador, **quiero** realizar respaldos periódicos de la base de datos de la pescadería, **para** prevenir la pérdida de información ante fallas técnicas imprevistas.

- Módulo: Mantenimiento · Valor de negocio: 85 · Estimación: 5 pts · Prioridad: Should have · Origen: Parcial
- Dependencias: HU-00
- **Estado:** Pendiente. Requiere respaldo y restauración de SQL Server (BACKUP DATABASE o exportación) y un proceso diario.

**Criterios de aceptación**

1. *Exportar respaldo* — **Dado que** que el administrador selecciona la opción de respaldo de base de datos, **cuando** ejecuta el proceso, **entonces** el sistema genera un archivo seguro con la información actual del negocio.

**Reglas de negocio**

- [Doc. RNF-09] Copia de seguridad automática diaria y restauración probada.


### E1 · Inventario y Cámaras Frías

#### HU-04 · Consulta rápida de inventario disponible

**Como** cajero o administrador, **quiero** consultar en tiempo real la cantidad de producto disponible en los congeladores, **para** saber con exactitud qué mercancía hay para la venta sin tener que revisar físicamente de forma constante.

- Módulo: Inventario · Valor de negocio: 75 · Estimación: 3 pts · Prioridad: Should have · Origen: Parcial
- Dependencias: HU-01
- **Estado:** Implementada. Pantalla web `/Inventario` con existencia, reservado, libre (RF-02), nivel de stock, filtros por producto, categoría y estado, y tarjetas de resumen; también `GET /api/inventario`. No existe cuarentena (HU-06).
- **Endpoints:** `GET /api/inventario`, `GET /api/inventario/resumen`, `GET /api/inventario/existencias?categoria=`

**Criterios de aceptación**

1. *Visualización de stock* — **Dado que** que el usuario accede al panel de inventario, **cuando** selecciona una categoría (ej. mariscos), **entonces** el sistema muestra la cantidad exacta de libras disponibles en existencia.

**Reglas de negocio**

- [Doc. RF-02] Disponibilidad para venta = stock físico − reservado − cuarentena.


### E5 · Reportes y Trazabilidad

#### HU-28 · Reporte de márgenes de ganancia

**Como** administrador o contador, **quiero** consultar ingreso, costo, margen y margen % por especie, por lote y por cliente, **para** conocer la rentabilidad real considerando los gastos de la faena.

- Módulo: Reportes · Valor de negocio: 75 · Estimación: 5 pts · Prioridad: Should have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-13, HU-19
- **Estado:** Pendiente. Depende de HU-19 (costo de lo vendido).

**Criterios de aceptación**

1. *Cálculo de margen* — **Dado que** que un lote tiene un costo de RD$ 146.50 por kg y se vendió a RD$ 260 por kg, **cuando** se genera el reporte de márgenes, **entonces** el sistema muestra un margen de RD$ 113.50 por kg (43.7 %).

**Reglas de negocio**

- [Doc. RN-09] Margen = ingreso − costo de lo vendido; Margen % = margen ÷ ingreso × 100.


### E2 · Ventas y Facturación

#### HU-21 · Reservas de productos para clientes

**Como** cajero o administrador, **quiero** reservar libras de un producto para un cliente con una fecha de retiro, **para** garantizarle la mercancía sin venderla a otro cliente mientras tanto.

- Módulo: Ventas · Valor de negocio: 70 · Estimación: 5 pts · Prioridad: Should have · Origen: Solicitud del equipo
- Dependencias: HU-01, HU-04
- **Estado:** Implementada. Entidad `Reserva`, `ReservaService`, pantalla `/Reservas` y API. Disponible para reservar = existencia en lotes − peso ya reservado (RF-02, sin cuarentena todavía).
- **Endpoints:** `GET /api/reservas`, `GET /api/reservas/{id}`, `GET /api/reservas/disponibilidad`, `POST /api/reservas`

**Criterios de aceptación**

1. *Reserva con inventario* — **Dado que** hay 10 lb disponibles de un producto, **cuando** el usuario reserva 4 lb para un cliente con fecha de retiro futura, **entonces** la reserva queda Activa y quedan 6 lb disponibles para reservar.
2. *Reserva sin inventario suficiente* — **Dado que** quedan 2 lb disponibles, **cuando** el usuario intenta reservar 3 lb, **entonces** el sistema la rechaza e indica cuánto hay disponible.
3. *Datos inválidos* — **Dado que** el peso es cero o negativo, la fecha de retiro ya pasó o falta el cliente, **cuando** el usuario guarda, **entonces** el sistema rechaza la reserva.

**Reglas de negocio**

- [Doc. RF-02] Disponibilidad = stock físico − reservado − cuarentena.
- No se permiten pesos negativos ni inventario reservado en negativo.

#### HU-22 · Cancelación de reservas con motivo

**Como** cajero o administrador, **quiero** cancelar una reserva indicando el motivo, **para** liberar el producto reservado cuando el cliente ya no lo retira, sin perder el registro.

- Módulo: Ventas · Valor de negocio: 65 · Estimación: 3 pts · Prioridad: Should have · Origen: Solicitud del equipo
- Dependencias: HU-21
- **Estado:** Implementada. `Reserva.Cancelar` y `ReservaService.CancelarAsync`; los cambios quedan en la bitácora (HU-23).
- **Endpoints:** `POST /api/reservas/{id}/cancelar`

**Criterios de aceptación**

1. *Cancelación con motivo* — **Dado que** existe una reserva Activa, **cuando** el usuario la cancela indicando el motivo, **entonces** queda Cancelada, el peso vuelve a estar disponible y el registro se conserva.
2. *Cancelación sin motivo* — **Dado que** el usuario intenta cancelar una reserva, **cuando** deja el motivo vacío, **entonces** el sistema rechaza la cancelación y la reserva sigue Activa.
3. *Reserva ya cancelada* — **Dado que** la reserva ya está Cancelada, **cuando** se intenta cancelar otra vez, **entonces** el sistema lo rechaza.

#### HU-09 · Catálogo digital de productos y descripciones

**Como** cajero, **quiero** visualizar un catálogo digital ordenado de los pescados y mariscos disponibles con sus características, **para** orientar de manera rápida y profesional al cliente sobre el producto que va a adquirir.

- Módulo: Ventas · Valor de negocio: 70 · Estimación: 3 pts · Prioridad: Should have · Origen: Parcial
- Dependencias: HU-03
- **Estado:** Parcial. Catálogo de productos activos con nombre, categoría y precio. Falta el campo descripción.
- **Endpoints:** `GET /api/catalogo?texto=&categoria=`

**Criterios de aceptación**

1. *Búsqueda en catálogo* — **Dado que** que el cliente solicita información de un marisco, **cuando** el cajero busca en el catálogo del sistema, **entonces** visualiza el nombre, descripción y precio actualizado al instante.

#### HU-18 · Gestión de clientes y lista de precios por tipo de cliente

**Como** vendedor, **quiero** registrar clientes (restaurantes, mercados, supermercados y particulares) con su tipo, RNC/cédula, contacto, límite y días de crédito, y aplicar precios según el tipo de cliente, **para** usar el precio mayorista o de detalle correcto en cada venta.

- Módulo: Ventas · Valor de negocio: 70 · Estimación: 5 pts · Prioridad: Should have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-03
- **Estado:** Pendiente. Requiere Cliente, tipo de cliente, listas de precios y crédito.

**Criterios de aceptación**

1. *Registro de cliente* — **Dado que** que el vendedor ingresa los datos de un nuevo cliente con su tipo, **cuando** presiona guardar, **entonces** el sistema almacena el cliente y lo deja disponible para seleccionarlo en una venta.
2. *Precio según tipo de cliente* — **Dado que** que un restaurante tiene asignada la lista de precios mayorista, **cuando** el vendedor lo selecciona en la venta, **entonces** el sistema aplica el precio por kg mayorista a cada producto.

**Reglas de negocio**

- [Doc. RN-10] Un cliente que supera su límite de crédito no puede recibir ventas a crédito sin autorización.


### E1 · Inventario y Cámaras Frías

#### HU-25 · Alertas de lotes próximos a vencer y bloqueo de lotes vencidos

**Como** administrador, **quiero** ser alertado cuando un lote supere el 75 % de su vida útil y que los lotes vencidos se bloqueen automáticamente para la venta, **para** vender primero lo más antiguo y no comercializar producto vencido.

- Módulo: Inventario · Valor de negocio: 70 · Estimación: 5 pts · Prioridad: Should have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-01, HU-11
- **Estado:** Pendiente. Requiere vida útil por especie y estado del lote (cuarentena). `Lote.FechaVencimientoUtc` existe pero no se llena.

**Criterios de aceptación**

1. *Lote próximo a vencer* — **Dado que** que un lote lleva en cámara el 75 % o más de la vida útil de su especie, **cuando** el sistema evalúa las alertas, **entonces** se genera una alerta con sugerencia de venta prioritaria.
2. *Lote vencido* — **Dado que** que un lote superó la vida útil de su especie, **cuando** el sistema evalúa las alertas, **entonces** el lote pasa a En cuarentena y se bloquea para la venta.

**Reglas de negocio**

- [Doc. RF-08] Próximo a vencer: lote que supera el 75 % (configurable) de su vida útil.
- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.


### E4 · Administración, Seguridad y Mantenimiento

#### HU-23 · Bitácora de auditoría de operaciones sensibles

**Como** administrador, **quiero** que toda operación sensible (cambio de precios, ajustes, anulaciones, mermas) quede registrada con usuario, fecha y valores anterior y nuevo, **para** detectar alteraciones no autorizadas.

- Módulo: Seguridad · Valor de negocio: 65 · Estimación: 5 pts · Prioridad: Should have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-10
- **Estado:** Parcial. Se auditan automáticamente cambios de productos (incluye precios), suplidores, usuarios y lotes, más sesiones y permisos. Faltan anulaciones, mermas y ajustes porque esas operaciones aún no existen.
- **Endpoints:** `GET /api/auditoria?desde=&hasta=&texto=`

**Criterios de aceptación**

1. *Registro de cambio de precio* — **Dado que** que un administrador modifica el precio de un producto, **cuando** guarda el cambio, **entonces** el sistema registra en la bitácora el usuario, la fecha, la entidad y los valores anterior y nuevo.

**Reglas de negocio**

- [Doc. RNF-08] Toda operación sensible queda registrada con usuario y fecha.


### E1 · Inventario y Cámaras Frías

#### HU-06 · Gestión de productos dañados o mermas

**Como** administrador, **quiero** registrar productos que no se pueden vender por deterioro o mermas y retirarlos del inventario activo, **para** llevar un control real de las pérdidas sin que se mezclen con la mercancía apta para consumo.

- Módulo: Inventario · Valor de negocio: 60 · Estimación: 3 pts · Prioridad: Should have · Origen: Parcial
- Dependencias: HU-01
- **Estado:** Pendiente. Requiere motivo de merma, estado del lote y reporte de pérdidas. `Lote.Descontar` ya existe como base.

**Criterios de aceptación**

1. *Registro de merma* — **Dado que** que se detecta pescado en mal estado, **cuando** el administrador lo registra como producto dañado, **entonces** se descuenta del inventario disponible y se archiva en un reporte de pérdidas.

**Reglas de negocio**

- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.
- [Doc. RN-11] La merma se registra con motivo (descomposición, golpe, error de pesaje, etc.).


### E2 · Ventas y Facturación

#### HU-20 · Anulación de ventas con motivo

**Como** administrador, **quiero** anular una venta indicando el motivo, **para** corregir errores de despacho devolviendo el producto al lote original sin eliminar el registro.

- Módulo: Ventas · Valor de negocio: 60 · Estimación: 3 pts · Prioridad: Should have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-08, HU-19
- **Estado:** Pendiente. HU-19 ya existe (la devolución de delivery ya regresa el peso al lote); falta la anulación de ventas con motivo para cualquier tipo de venta.

**Criterios de aceptación**

1. *Anulación con motivo* — **Dado que** que existe una venta procesada, **cuando** el administrador la anula indicando el motivo, **entonces** la venta queda en estado Anulada, el peso regresa al lote original y el registro se conserva.
2. *Anulación sin motivo* — **Dado que** que el administrador intenta anular una venta, **cuando** deja el motivo vacío, **entonces** el sistema rechaza la anulación y solicita el motivo.

**Reglas de negocio**

- [Doc. RF-05] La anulación exige motivo y devuelve el producto al inventario.


### E1 · Inventario y Cámaras Frías

#### HU-11 · Alerta de stock mínimo o productos agotados

**Como** administrador, **quiero** recibir una alerta visual cuando un tipo de pescado esté por debajo del límite de stock establecido, **para** planificar con tiempo las compras a los suplidores.

- Módulo: Inventario · Valor de negocio: 65 · Estimación: 3 pts · Prioridad: Could have · Origen: Parcial
- Dependencias: HU-04
- **Estado:** Implementada. Cada producto tiene `StockMinimoLb` (se edita en el producto o directo en `/Inventario`). Cuando lo libre es igual o menor al mínimo, o llega a cero, el sistema muestra la alerta en el tablero, en la campana del encabezado, en el menú lateral y en el inventario.
- **Endpoints:** `GET /api/inventario/alertas`

**Criterios de aceptación**

1. *Visualización de alerta* — **Dado que** que el inventario de un producto baja del límite mínimo definido, **cuando** el administrador abre el panel principal, **entonces** se muestra una alerta visual del producto bajo en stock.

**Reglas de negocio**

- [Doc. RN-13] Las alertas de stock bajo se calculan por especie usando el mínimo definido en el catálogo.


### E2 · Ventas y Facturación

#### HU-12 · Registro de observaciones en el servicio al cliente

**Como** cajero, **quiero** añadir notas o requerimientos especiales del cliente al momento de despachar (ej. limpieza específica), **para** garantizar una excelente atención personalizada y evitar malentendidos.

- Módulo: Ventas · Valor de negocio: 55 · Estimación: 2 pts · Prioridad: Could have · Origen: Parcial
- Dependencias: HU-08
- **Estado:** Pendiente. Requiere un campo de observaciones en la venta y en el ticket.

**Criterios de aceptación**

1. *Agregar nota* — **Dado que** que el cliente solicita una preparación o corte específico, **cuando** el cajero añade la observación en el sistema de ventas, **entonces** la nota queda reflejada en el ticket de despacho para el área de limpieza.


### E1 · Inventario y Cámaras Frías

#### HU-24 · Registro de temperatura de cámaras y alerta fuera de rango

**Como** encargado de inventario, **quiero** registrar la temperatura de cada cámara por turno y recibir una alerta crítica si está fuera del rango configurado, **para** mantener la cadena de frío y evitar pérdidas de producto.

- Módulo: Inventario · Valor de negocio: 55 · Estimación: 3 pts · Prioridad: Could have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-11
- **Estado:** Pendiente. Requiere cámaras, lecturas de temperatura y rangos configurables.

**Criterios de aceptación**

1. *Temperatura fuera de rango* — **Dado que** que la cámara de congelado tiene como máximo −18 °C, **cuando** el encargado registra una lectura de −10 °C, **entonces** el sistema genera una alerta crítica visible en el panel de alertas.

**Reglas de negocio**

- [Doc. RN-12] La temperatura debe mantenerse entre −2 °C y 2 °C para pescado fresco sobre hielo, y bajo −18 °C para congelado (valores configurables).


### E5 · Reportes y Trazabilidad

#### HU-26 · Cuentas por cobrar y por pagar

**Como** administrador o contador, **quiero** consultar los saldos pendientes de clientes con crédito y de proveedores, con su antigüedad (0-30, 31-60, 61+ días), **para** controlar el flujo de caja y evitar créditos vencidos.

- Módulo: Reportes · Valor de negocio: 55 · Estimación: 5 pts · Prioridad: Could have · Origen: Documentación del Grupo 2 (derivada)
- Dependencias: HU-14, HU-18, HU-19
- **Estado:** Pendiente. Requiere ventas a crédito (HU-18) y compras por pagar.

**Criterios de aceptación**

1. *Cuentas por cobrar* — **Dado que** que un cliente tiene ventas a crédito pendientes, **cuando** se consulta el reporte de cuentas por cobrar, **entonces** el sistema muestra el saldo del cliente y su antigüedad por rango de días.

**Reglas de negocio**

- [Doc. RN-10] Un cliente que supera su límite de crédito no puede recibir ventas a crédito sin autorización.


### E3 · Compras y Suplidores

#### HU-07 · Consulta de historial de precios y compras a suplidores

**Como** administrador, **quiero** consultar el historial de los precios de compra anteriores por suplidor, **para** analizar la fluctuación de costos de los pescados y mariscos.

- Módulo: Compras · Valor de negocio: 50 · Estimación: 2 pts · Prioridad: Could have · Origen: Parcial
- Dependencias: HU-01, HU-14
- **Estado:** Pendiente. Los datos ya se guardan (suplidor, costo y fecha en cada lote); falta la consulta por suplidor.

**Criterios de aceptación**

1. *Consulta de compras pasadas* — **Dado que** que el administrador selecciona un suplidor, **cuando** accede al historial de compras, **entonces** visualiza los precios pagados en fechas anteriores.

#### HU-14 · Registro y gestión de datos de suplidores frecuentes

**Como** administrador, **quiero** mantener un directorio digital con la información de contacto de los suplidores de pescados y mariscos, **para** agilizar los pedidos de reabastecimiento.

- Módulo: Compras · Valor de negocio: 50 · Estimación: 2 pts · Prioridad: Won't have · Origen: Parcial
- Dependencias: HU-00
- **Estado:** Implementada. CRUD completo con nombre único, activar/desactivar y eliminar (solo si no tiene entradas de mercancía; si las tiene se desactiva). Está como Won't have en el backlog pero HU-01 y HU-07 dependen de ella.
- **Endpoints:** `GET /api/suplidores`, `GET /api/suplidores/{id}`, `POST /api/suplidores`, `PUT /api/suplidores/{id}`, `PATCH /api/suplidores/{id}/estado`, `DELETE /api/suplidores/{id}`

**Criterios de aceptación**

1. *Guardar suplidor* — **Dado que** que el administrador ingresa los datos de un nuevo proveedor, **cuando** presiona guardar, **entonces** el sistema almacena la información en el directorio de compras.
