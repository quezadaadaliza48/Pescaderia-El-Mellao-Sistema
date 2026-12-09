# Product Backlog – Sistema de Gestión de Pescadería (Grupo 2)

Catálogo de historias de usuario en formato Scrum Manager: **ID, título, descripción (Como / Quiero / Para), valor de negocio, estimación (story points), prioridad (MoSCoW) y criterios de aceptación (Gherkin)**, más dependencias y reglas de negocio relacionadas.

- **Historias:** 27 (HU-00 de fundación técnica + HU-01 a HU-15 del parcial + HU-16 a HU-26 derivadas de la documentación del grupo)
- **Puntos totales:** 127
- **Tablero:** Product Backlog contiene todas las HU salvo las que se están trabajando (HU-00 → *In progress*).

## 1. Tabla consolidada (orden de prioridad)

| # | ID | Título | Épica | Valor | Pts | MoSCoW | Estado en el tablero | Origen |
|---|----|--------|-------|------:|----:|--------|----------------------|--------|
| 1 | HU-00 | Creación del repositorio y definición de la solución en Visual Studio con Arquitectura Limpia | E0 | 100 | 8 | Must have | In progress | Mandato |
| 2 | HU-02 | Cálculo automático del precio por peso | E2 | 95 | 3 | Must have | Product Backlog | Parcial |
| 3 | HU-03 | Actualización centralizada de precios de venta | E4 | 90 | 5 | Must have | Product Backlog | Parcial |
| 4 | HU-13 | Reporte de ventas por periodos (diario, semanal, mensual) | E5 | 90 | 8 | Must have | Product Backlog | Parcial |
| 5 | HU-16 | Registro de faenas y líneas de captura | E6 | 90 | 8 | Must have | Product Backlog | Doc. Grupo 2 |
| 6 | HU-19 | Salida de inventario por FIFO (PEPS) en cada venta | E1 | 90 | 8 | Must have | Product Backlog | Doc. Grupo 2 |
| 7 | HU-05 | Registro diario de ingresos y cierres de caja | E2 | 85 | 5 | Must have | Product Backlog | Parcial |
| 8 | HU-08 | Emisión de ticket o factura simplificada para el cliente | E2 | 85 | 5 | Must have | Product Backlog | Parcial |
| 9 | HU-21 | Trazabilidad de lotes (hacia atrás y hacia adelante) | E5 | 85 | 8 | Must have | Product Backlog | Doc. Grupo 2 |
| 10 | HU-01 | Registro de entrada de mercancía por peso | E1 | 80 | 5 | Must have | Product Backlog | Parcial |
| 11 | HU-10 | Control de roles de usuario (Administrador y Cajero) | E4 | 80 | 5 | Must have | Product Backlog | Parcial |
| 12 | HU-17 | Registro de gastos de faena y costo por kilo capturado | E6 | 80 | 5 | Must have | Product Backlog | Doc. Grupo 2 |
| 13 | HU-15 | Respaldo y recuperación de datos del sistema | E4 | 85 | 5 | Should have | Product Backlog | Parcial |
| 14 | HU-04 | Consulta rápida de inventario disponible | E1 | 75 | 3 | Should have | Product Backlog | Parcial |
| 15 | HU-22 | Reporte de márgenes de ganancia | E5 | 75 | 5 | Should have | Product Backlog | Doc. Grupo 2 |
| 16 | HU-09 | Catálogo digital de productos y descripciones | E2 | 70 | 3 | Should have | Product Backlog | Parcial |
| 17 | HU-18 | Gestión de clientes y lista de precios por tipo de cliente | E2 | 70 | 5 | Should have | Product Backlog | Doc. Grupo 2 |
| 18 | HU-25 | Alertas de lotes próximos a vencer y bloqueo de lotes vencidos | E1 | 70 | 5 | Should have | Product Backlog | Doc. Grupo 2 |
| 19 | HU-23 | Bitácora de auditoría de operaciones sensibles | E4 | 65 | 5 | Should have | Product Backlog | Doc. Grupo 2 |
| 20 | HU-06 | Gestión de productos dañados o mermas | E1 | 60 | 3 | Should have | Product Backlog | Parcial |
| 21 | HU-20 | Anulación de ventas con motivo | E2 | 60 | 3 | Should have | Product Backlog | Doc. Grupo 2 |
| 22 | HU-11 | Alerta de stock mínimo o productos agotados | E1 | 65 | 3 | Could have | Product Backlog | Parcial |
| 23 | HU-12 | Registro de observaciones en el servicio al cliente | E2 | 55 | 2 | Could have | Product Backlog | Parcial |
| 24 | HU-24 | Registro de temperatura de cámaras y alerta fuera de rango | E1 | 55 | 3 | Could have | Product Backlog | Doc. Grupo 2 |
| 25 | HU-26 | Cuentas por cobrar y por pagar | E5 | 55 | 5 | Could have | Product Backlog | Doc. Grupo 2 |
| 26 | HU-07 | Consulta de historial de precios y compras a suplidores | E3 | 50 | 2 | Could have | Product Backlog | Parcial |
| 27 | HU-14 | Registro y gestión de datos de suplidores frecuentes | E3 | 50 | 2 | Won't have | Product Backlog | Parcial |

## 2. Épicas

- **E0 · Fundación técnica y gestión del proyecto** — Repositorio, solución con Arquitectura Limpia, tablero SCRUM y accesos del equipo y del profesor. (1 HU, 8 pts)
- **E1 · Inventario y Cámaras Frías** — Control de lotes, existencias, mermas, salida FIFO, alertas y cadena de frío. (7 HU, 30 pts)
- **E2 · Ventas y Facturación** — Selección de producto, peso real, cálculo automático, tickets, clientes, anulaciones y cierre de caja. (7 HU, 26 pts)
- **E3 · Compras y Suplidores** — Directorio de suplidores, registro de compras e historial de precios. (2 HU, 4 pts)
- **E4 · Administración, Seguridad y Mantenimiento** — Precios, roles de usuario, auditoría y respaldos. (4 HU, 20 pts)
- **E5 · Reportes y Trazabilidad** — Reportes de ventas y márgenes, cuentas por cobrar/pagar y seguimiento de lotes. (4 HU, 26 pts)
- **E6 · Capturas y Faenas** — Registro de faenas y capturas, gastos y costo por kilo capturado. (2 HU, 13 pts)

## 3. Historias de usuario

### E0 · Fundación técnica y gestión del proyecto

#### HU-00 · Creación del repositorio y definición de la solución en Visual Studio con Arquitectura Limpia

**Descripción:** Como equipo de desarrollo del Grupo 2, quiero crear el repositorio en GitHub y definir la solución en Visual Studio aplicando Arquitectura Limpia, para contar con una base técnica ordenada y mantenible, con las dependencias entre capas bien definidas, sobre la cual construir el resto de las historias.

**Metadatos:** Módulo: Arquitectura | Valor de negocio: 100 | Estimación: 8 pts | Prioridad MoSCoW: Must have | Estado: In progress
**Origen:** Mandato del proyecto (tarea SCRUM + Arquitectura Limpia)
**Dependencias:** Ninguna

**Tareas:**
- [ ] Crear el repositorio privado en GitHub con README y .gitignore de Visual Studio
- [ ] Confirmar que cada integrante tiene cuenta de GitHub y agregarlo al repositorio
- [ ] Agregar a profesorKelvis al repositorio
- [ ] Crear el GitHub Project (tablero SCRUM) con columnas, Estimate y Priority
- [ ] Agregar a todos los integrantes y a profesorKelvis al proyecto SCRUM
- [ ] Crear la solución en Visual Studio: Domain, Application, Infrastructure, Web (MVC) y proyecto de pruebas
- [ ] Configurar las referencias entre proyectos según Arquitectura Limpia y la cadena de conexión
- [ ] Hacer el primer commit y publicar la rama (convención: feature/<n>-descripcion)
- [ ] Cargar el Product Backlog (HU-01 en adelante)

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Repositorio y accesos del equipo*
- **Dado que** que el repositorio fue creado en GitHub y el proyecto SCRUM fue configurado
- **Cuando** se revisan los colaboradores del repositorio y los miembros del proyecto
- **Entonces** todos los integrantes del grupo y la cuenta profesorKelvis tienen acceso al repositorio y al proyecto SCRUM

*Escenario 2 – Estructura de Arquitectura Limpia*
- **Dado que** que la solución se abre en Visual Studio
- **Cuando** se revisan las referencias entre proyectos
- **Entonces** Domain no depende de ninguna capa, Application depende solo de Domain, Infrastructure depende de Application y Web depende de Application e Infrastructure

*Escenario 3 – Compilación y arranque*
- **Dado que** que la solución fue clonada desde la rama main
- **Cuando** se ejecuta dotnet build y se inicia la aplicación Web
- **Entonces** la solución compila sin errores y la aplicación MVC muestra la página de inicio

**Reglas de negocio y requerimientos no funcionales relacionados:**
- Dependencias entre capas: Domain no depende de nadie; Application depende solo de Domain; Infrastructure depende de Application; Web (MVC) depende de Application e Infrastructure.

### E1 · Inventario y Cámaras Frías

#### HU-01 · Registro de entrada de mercancía por peso

**Descripción:** Como administrador, quiero registrar la entrada de pescado y mariscos de los suplidores indicando su peso en kilogramos/libras, para controlar de manera exacta la mercancía que ingresa a los congeladores.

**Metadatos:** Módulo: Inventario | Valor de negocio: 80 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00, HU-14

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Registro exitoso*
- **Dado que** que el administrador se encuentra en el módulo de compras
- **Cuando** ingresa los datos del suplidor, el tipo de pescado y su peso en libras
- **Entonces** el sistema guarda la entrada y actualiza el inventario disponible

*Escenario 2 – Datos incompletos*
- **Dado que** que el administrador omite el peso del producto
- **Cuando** intenta guardar
- **Entonces** el sistema muestra una alerta de campo obligatorio y no registra la entrada

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-01] Todo producto en inventario pertenece a un lote; no existe stock sin lote.

#### HU-04 · Consulta rápida de inventario disponible

**Descripción:** Como cajero o administrador, quiero consultar en tiempo real la cantidad de producto disponible en los congeladores, para saber con exactitud qué mercancía hay para la venta sin tener que revisar físicamente de forma constante.

**Metadatos:** Módulo: Inventario | Valor de negocio: 75 | Estimación: 3 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-01

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Visualización de stock*
- **Dado que** que el usuario accede al panel de inventario
- **Cuando** selecciona una categoría (ej. mariscos)
- **Entonces** el sistema muestra la cantidad exacta de libras disponibles en existencia

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RF-02] Disponibilidad para venta = stock físico − reservado − cuarentena.

#### HU-06 · Gestión de productos dañados o mermas

**Descripción:** Como administrador, quiero registrar productos que no se pueden vender por deterioro o mermas y retirarlos del inventario activo, para llevar un control real de las pérdidas sin que se mezclen con la mercancía apta para consumo.

**Metadatos:** Módulo: Inventario | Valor de negocio: 60 | Estimación: 3 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-01

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Registro de merma*
- **Dado que** que se detecta pescado en mal estado
- **Cuando** el administrador lo registra como producto dañado
- **Entonces** se descuenta del inventario disponible y se archiva en un reporte de pérdidas

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.
- [Doc. RN-11] La merma se registra con motivo (descomposición, golpe, error de pesaje, etc.).

#### HU-11 · Alerta de stock mínimo o productos agotados

**Descripción:** Como administrador, quiero recibir una alerta visual cuando un tipo de pescado esté por debajo del límite de stock establecido, para planificar con tiempo las compras a los suplidores.

**Metadatos:** Módulo: Inventario | Valor de negocio: 65 | Estimación: 3 pts | Prioridad MoSCoW: Could have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-04

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Visualización de alerta*
- **Dado que** que el inventario de un producto baja del límite mínimo definido
- **Cuando** el administrador abre el panel principal
- **Entonces** se muestra una alerta visual del producto bajo en stock

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-13] Las alertas de stock bajo se calculan por especie usando el mínimo definido en el catálogo.

#### HU-19 · Salida de inventario por FIFO (PEPS) en cada venta

**Descripción:** Como vendedor, quiero que el sistema asigne automáticamente los lotes más antiguos al despachar una venta, para evitar que el producto se dañe en la cámara y garantizar la trazabilidad de cada línea vendida.

**Metadatos:** Módulo: Inventario | Valor de negocio: 90 | Estimación: 8 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-01, HU-02

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Venta que abarca varios lotes*
- **Dado que** que existen dos lotes disponibles de la misma especie
- **Cuando** se vende un peso mayor al del lote más antiguo
- **Entonces** el sistema agota primero el lote más antiguo, toma el resto del siguiente y registra un movimiento de salida por cada lote

*Escenario 2 – Stock insuficiente*
- **Dado que** que el peso solicitado supera la disponibilidad total
- **Cuando** se intenta confirmar la venta
- **Entonces** el sistema revierte la transacción sin descontar nada y ofrece una venta parcial

*Escenario 3 – Lote bloqueado*
- **Dado que** que un lote está en cuarentena o en merma
- **Cuando** el sistema busca lotes para despachar
- **Entonces** el lote queda excluido de la asignación

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Parcial RN-03] La salida de inventario se descuenta del lote con fecha de ingreso más antigua (PEPS/FIFO).
- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.
- [Doc. RN-03 / RNF-05] No se permite stock negativo; las ventas e inventario se procesan en transacciones atómicas.

#### HU-24 · Registro de temperatura de cámaras y alerta fuera de rango

**Descripción:** Como encargado de inventario, quiero registrar la temperatura de cada cámara por turno y recibir una alerta crítica si está fuera del rango configurado, para mantener la cadena de frío y evitar pérdidas de producto.

**Metadatos:** Módulo: Inventario | Valor de negocio: 55 | Estimación: 3 pts | Prioridad MoSCoW: Could have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-11

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Temperatura fuera de rango*
- **Dado que** que la cámara de congelado tiene como máximo −18 °C
- **Cuando** el encargado registra una lectura de −10 °C
- **Entonces** el sistema genera una alerta crítica visible en el panel de alertas

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-12] La temperatura debe mantenerse entre −2 °C y 2 °C para pescado fresco sobre hielo, y bajo −18 °C para congelado (valores configurables).

#### HU-25 · Alertas de lotes próximos a vencer y bloqueo de lotes vencidos

**Descripción:** Como administrador, quiero ser alertado cuando un lote supere el 75 % de su vida útil y que los lotes vencidos se bloqueen automáticamente para la venta, para vender primero lo más antiguo y no comercializar producto vencido.

**Metadatos:** Módulo: Inventario | Valor de negocio: 70 | Estimación: 5 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-01, HU-11

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Lote próximo a vencer*
- **Dado que** que un lote lleva en cámara el 75 % o más de la vida útil de su especie
- **Cuando** el sistema evalúa las alertas
- **Entonces** se genera una alerta con sugerencia de venta prioritaria

*Escenario 2 – Lote vencido*
- **Dado que** que un lote superó la vida útil de su especie
- **Cuando** el sistema evalúa las alertas
- **Entonces** el lote pasa a En cuarentena y se bloquea para la venta

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RF-08] Próximo a vencer: lote que supera el 75 % (configurable) de su vida útil.
- [Parcial RN-04] Ningún lote 'En Cuarentena' o 'Merma' puede seleccionarse para facturación.

### E2 · Ventas y Facturación

#### HU-02 · Cálculo automático del precio por peso

**Descripción:** Como cajero, quiero ingresar el peso en libras del producto seleccionado y que el sistema calcule automáticamente el total a pagar multiplicándolo por su precio, para evitar usar calculadoras manuales y reducir errores de cobro.

**Metadatos:** Módulo: Ventas | Valor de negocio: 95 | Estimación: 3 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00, HU-03

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Cálculo correcto*
- **Dado que** que se selecciona un tipo de pescado con precio fijo por libra
- **Cuando** el cajero introduce el peso exacto (ej. 3.5 libras)
- **Entonces** el sistema calcula y muestra de forma inmediata el monto total exacto a pagar

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Parcial RN-01] Ningún producto se puede vender si no tiene un precio fijado por el Administrador en la lista de precios activa.
- [Parcial RN-02] El peso ingresado para la venta debe ser mayor que 0.00 lbs/kg.
- [Parcial RNF-01] El total se calcula y presenta en menos de 500 ms en el 99% de las transacciones.

#### HU-05 · Registro diario de ingresos y cierres de caja

**Descripción:** Como administrador, quiero generar un resumen diario automático de lo vendido y el dinero recibido, para compararlo fácilmente con lo que falta por suplir y evitar diferencias de caja.

**Metadatos:** Módulo: Ventas / Administración | Valor de negocio: 85 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-02, HU-08

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Cierre de caja diario*
- **Dado que** que finaliza la jornada laboral
- **Cuando** el administrador solicita el reporte de cierre
- **Entonces** el sistema totaliza los ingresos del día de forma consolidada

#### HU-08 · Emisión de ticket o factura simplificada para el cliente

**Descripción:** Como cliente, quiero recibir un comprobante o ticket con el detalle del peso, tipo de pescado y precio total, para verificar la transparencia del cobro y evitar confusiones o quejas al pagar.

**Metadatos:** Módulo: Ventas | Valor de negocio: 85 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-02

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Generación de ticket*
- **Dado que** que la venta ha sido procesada y cobrada
- **Cuando** se completa la transacción
- **Entonces** el sistema genera un detalle con el peso exacto, precio por libra y total pagado

#### HU-09 · Catálogo digital de productos y descripciones

**Descripción:** Como cajero, quiero visualizar un catálogo digital ordenado de los pescados y mariscos disponibles con sus características, para orientar de manera rápida y profesional al cliente sobre el producto que va a adquirir.

**Metadatos:** Módulo: Ventas | Valor de negocio: 70 | Estimación: 3 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-03

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Búsqueda en catálogo*
- **Dado que** que el cliente solicita información de un marisco
- **Cuando** el cajero busca en el catálogo del sistema
- **Entonces** visualiza el nombre, descripción y precio actualizado al instante

#### HU-12 · Registro de observaciones en el servicio al cliente

**Descripción:** Como cajero, quiero añadir notas o requerimientos especiales del cliente al momento de despachar (ej. limpieza específica), para garantizar una excelente atención personalizada y evitar malentendidos.

**Metadatos:** Módulo: Ventas | Valor de negocio: 55 | Estimación: 2 pts | Prioridad MoSCoW: Could have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-08

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Agregar nota*
- **Dado que** que el cliente solicita una preparación o corte específico
- **Cuando** el cajero añade la observación en el sistema de ventas
- **Entonces** la nota queda reflejada en el ticket de despacho para el área de limpieza

#### HU-18 · Gestión de clientes y lista de precios por tipo de cliente

**Descripción:** Como vendedor, quiero registrar clientes (restaurantes, mercados, supermercados y particulares) con su tipo, RNC/cédula, contacto, límite y días de crédito, y aplicar precios según el tipo de cliente, para usar el precio mayorista o de detalle correcto en cada venta.

**Metadatos:** Módulo: Ventas | Valor de negocio: 70 | Estimación: 5 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-03

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Registro de cliente*
- **Dado que** que el vendedor ingresa los datos de un nuevo cliente con su tipo
- **Cuando** presiona guardar
- **Entonces** el sistema almacena el cliente y lo deja disponible para seleccionarlo en una venta

*Escenario 2 – Precio según tipo de cliente*
- **Dado que** que un restaurante tiene asignada la lista de precios mayorista
- **Cuando** el vendedor lo selecciona en la venta
- **Entonces** el sistema aplica el precio por kg mayorista a cada producto

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-10] Un cliente que supera su límite de crédito no puede recibir ventas a crédito sin autorización.

#### HU-20 · Anulación de ventas con motivo

**Descripción:** Como administrador, quiero anular una venta indicando el motivo, para corregir errores de despacho devolviendo el producto al lote original sin eliminar el registro.

**Metadatos:** Módulo: Ventas | Valor de negocio: 60 | Estimación: 3 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-08, HU-19

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Anulación con motivo*
- **Dado que** que existe una venta procesada
- **Cuando** el administrador la anula indicando el motivo
- **Entonces** la venta queda en estado Anulada, el peso regresa al lote original y el registro se conserva

*Escenario 2 – Anulación sin motivo*
- **Dado que** que el administrador intenta anular una venta
- **Cuando** deja el motivo vacío
- **Entonces** el sistema rechaza la anulación y solicita el motivo

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RF-05] La anulación exige motivo y devuelve el producto al inventario.

### E3 · Compras y Suplidores

#### HU-07 · Consulta de historial de precios y compras a suplidores

**Descripción:** Como administrador, quiero consultar el historial de los precios de compra anteriores por suplidor, para analizar la fluctuación de costos de los pescados y mariscos.

**Metadatos:** Módulo: Compras | Valor de negocio: 50 | Estimación: 2 pts | Prioridad MoSCoW: Could have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-01, HU-14

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Consulta de compras pasadas*
- **Dado que** que el administrador selecciona un suplidor
- **Cuando** accede al historial de compras
- **Entonces** visualiza los precios pagados en fechas anteriores

#### HU-14 · Registro y gestión de datos de suplidores frecuentes

**Descripción:** Como administrador, quiero mantener un directorio digital con la información de contacto de los suplidores de pescados y mariscos, para agilizar los pedidos de reabastecimiento.

**Metadatos:** Módulo: Compras | Valor de negocio: 50 | Estimación: 2 pts | Prioridad MoSCoW: Won't have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Guardar suplidor*
- **Dado que** que el administrador ingresa los datos de un nuevo proveedor
- **Cuando** presiona guardar
- **Entonces** el sistema almacena la información en el directorio de compras

### E4 · Administración, Seguridad y Mantenimiento

#### HU-03 · Actualización centralizada de precios de venta

**Descripción:** Como administrador, quiero actualizar los precios de venta aplicando un porcentaje sobre el costo pagado al proveedor, para garantizar precios fijos y evitar desactualizaciones que confundan al cliente.

**Metadatos:** Módulo: Administración | Valor de negocio: 90 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00, HU-10

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Actualización de lista*
- **Dado que** que el administrador modifica el costo de un producto o el porcentaje de ganancia
- **Cuando** guarda los cambios
- **Entonces** todos los registros de ventas subsecuentes aplican el nuevo precio fijo de manera automática

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Parcial RN-01] Ningún producto se puede vender si no tiene un precio fijado por el Administrador.
- [Parcial RNF-02] El 100% de las peticiones administrativas se valida con autenticación y autorización (Token/Claims).

#### HU-10 · Control de roles de usuario (Administrador y Cajero)

**Descripción:** Como administrador, quiero restringir el acceso al sistema mediante roles de usuario diferenciados, para evitar que los cajeros modifiquen precios o accedan a los reportes financieros sensibles.

**Metadatos:** Módulo: Seguridad | Valor de negocio: 80 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Acceso restringido de cajero*
- **Dado que** que un usuario con rol de cajero intenta modificar la configuración de precios
- **Cuando** intenta guardar
- **Entonces** el sistema deniega el permiso y muestra un mensaje de restricción

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Parcial RNF-02] Cualquier acceso no autorizado a cambio de precios debe ser rechazado e informado.

#### HU-15 · Respaldo y recuperación de datos del sistema

**Descripción:** Como administrador, quiero realizar respaldos periódicos de la base de datos de la pescadería, para prevenir la pérdida de información ante fallas técnicas imprevistas.

**Metadatos:** Módulo: Mantenimiento | Valor de negocio: 85 | Estimación: 5 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-00

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Exportar respaldo*
- **Dado que** que el administrador selecciona la opción de respaldo de base de datos
- **Cuando** ejecuta el proceso
- **Entonces** el sistema genera un archivo seguro con la información actual del negocio

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RNF-09] Copia de seguridad automática diaria y restauración probada.

#### HU-23 · Bitácora de auditoría de operaciones sensibles

**Descripción:** Como administrador, quiero que toda operación sensible (cambio de precios, ajustes, anulaciones, mermas) quede registrada con usuario, fecha y valores anterior y nuevo, para detectar alteraciones no autorizadas.

**Metadatos:** Módulo: Seguridad | Valor de negocio: 65 | Estimación: 5 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-10

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Registro de cambio de precio*
- **Dado que** que un administrador modifica el precio de un producto
- **Cuando** guarda el cambio
- **Entonces** el sistema registra en la bitácora el usuario, la fecha, la entidad y los valores anterior y nuevo

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RNF-08] Toda operación sensible queda registrada con usuario y fecha.

### E5 · Reportes y Trazabilidad

#### HU-13 · Reporte de ventas por periodos (diario, semanal, mensual)

**Descripción:** Como administrador, quiero generar reportes consolidados de ventas filtrados por día, semana o mes, para analizar el rendimiento comercial de la pescadería sin complicaciones.

**Metadatos:** Módulo: Reportes | Valor de negocio: 90 | Estimación: 8 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Parcial
**Dependencias:** HU-02, HU-08

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Filtrado de reportes*
- **Dado que** que el administrador selecciona un rango de fechas (ej. semanal)
- **Cuando** genera el reporte
- **Entonces** el sistema muestra el total de ingresos y volumen de productos vendidos en ese periodo

#### HU-21 · Trazabilidad de lotes (hacia atrás y hacia adelante)

**Descripción:** Como administrador, quiero ingresar un código de lote o de factura y ver su recorrido completo (origen, movimientos y clientes), para responder rápido ante un problema de calidad y demostrar de dónde viene el producto y a quién se vendió.

**Metadatos:** Módulo: Trazabilidad | Valor de negocio: 85 | Estimación: 8 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-16, HU-19

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Trazabilidad hacia atrás*
- **Dado que** que una línea de venta tiene lote asignado
- **Cuando** el usuario ingresa el número de factura
- **Entonces** el sistema muestra el lote, la faena o proveedor de origen, la fecha, la zona y el responsable

*Escenario 2 – Trazabilidad hacia adelante*
- **Dado que** que un lote fue vendido a varios clientes
- **Cuando** el usuario consulta el código del lote
- **Entonces** el sistema lista todos los clientes que lo recibieron y las cantidades

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-01] Todo producto pertenece a un lote; el enlace VentaDetalle → Lote → (Captura/Faena o Compra/Proveedor) habilita la trazabilidad.

#### HU-22 · Reporte de márgenes de ganancia

**Descripción:** Como administrador o contador, quiero consultar ingreso, costo, margen y margen % por especie, por lote y por cliente, para conocer la rentabilidad real considerando los gastos de la faena.

**Metadatos:** Módulo: Reportes | Valor de negocio: 75 | Estimación: 5 pts | Prioridad MoSCoW: Should have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-13, HU-17, HU-19

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Cálculo de margen*
- **Dado que** que un lote tiene un costo de RD$ 146.50 por kg y se vendió a RD$ 260 por kg
- **Cuando** se genera el reporte de márgenes
- **Entonces** el sistema muestra un margen de RD$ 113.50 por kg (43.7 %)

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-09] Margen = ingreso − costo de lo vendido; Margen % = margen ÷ ingreso × 100.

#### HU-26 · Cuentas por cobrar y por pagar

**Descripción:** Como administrador o contador, quiero consultar los saldos pendientes de clientes con crédito y de proveedores, con su antigüedad (0-30, 31-60, 61+ días), para controlar el flujo de caja y evitar créditos vencidos.

**Metadatos:** Módulo: Reportes | Valor de negocio: 55 | Estimación: 5 pts | Prioridad MoSCoW: Could have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-14, HU-18, HU-19

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Cuentas por cobrar*
- **Dado que** que un cliente tiene ventas a crédito pendientes
- **Cuando** se consulta el reporte de cuentas por cobrar
- **Entonces** el sistema muestra el saldo del cliente y su antigüedad por rango de días

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-10] Un cliente que supera su límite de crédito no puede recibir ventas a crédito sin autorización.

### E6 · Capturas y Faenas

#### HU-16 · Registro de faenas y líneas de captura

**Descripción:** Como encargado de captura (capitán), quiero registrar una faena con embarcación, fecha y responsable, y sus líneas de captura (especie, cantidad, peso en kg, calidad y zona de pesca), para que el sistema calcule los pesos totales y genere los lotes que ingresan a la cámara fría.

**Metadatos:** Módulo: Capturas | Valor de negocio: 90 | Estimación: 8 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-00

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Confirmación de faena*
- **Dado que** que el encargado registró una faena en estado Borrador con al menos una línea de captura
- **Cuando** confirma la faena
- **Entonces** el sistema genera un lote con código único por cada línea y lo ingresa a la cámara asignada

*Escenario 2 – Peso inválido*
- **Dado que** que el encargado agrega una línea de captura con peso en cero o negativo
- **Cuando** intenta guardar
- **Entonces** el sistema rechaza la línea y muestra el mensaje de validación

*Escenario 3 – Faena confirmada*
- **Dado que** que la faena ya fue confirmada
- **Cuando** el encargado intenta editar una captura
- **Entonces** el sistema solo permite corregirla mediante un ajuste auditado

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-06] Una faena confirmada no se elimina; solo se anula con motivo.
- [Doc. RF-01] La captura solo se edita mientras la faena esté en estado Borrador; confirmada, solo se corrige con un ajuste auditado.

#### HU-17 · Registro de gastos de faena y costo por kilo capturado

**Descripción:** Como encargado de captura, quiero registrar los gastos de cada faena (combustible, hielo, carnada, tripulación, mantenimiento y otros), para que el sistema calcule el costo por kilo capturado y los márgenes reflejen la rentabilidad real.

**Metadatos:** Módulo: Capturas | Valor de negocio: 80 | Estimación: 5 pts | Prioridad MoSCoW: Must have | Estado: Product Backlog
**Origen:** Documentación del Grupo 2 (derivada)
**Dependencias:** HU-16

**Criterios de aceptación (Gherkin):**

*Escenario 1 – Cálculo del costo por kilo*
- **Dado que** que una faena tiene gastos por RD$ 58,600 y 400 kg capturados
- **Cuando** el encargado confirma la faena
- **Entonces** el sistema calcula un costo de RD$ 146.50 por kg y lo asigna a los lotes generados

*Escenario 2 – Gasto general*
- **Dado que** que el encargado registra un gasto que no pertenece a ninguna faena
- **Cuando** guarda el gasto
- **Entonces** queda registrado como gasto general del negocio y no afecta el costo por kg de ninguna faena

**Reglas de negocio y requerimientos no funcionales relacionados:**
- [Doc. RN-07] Costo del lote capturado = (gastos de la faena ÷ kg totales capturados) × kg del lote.

## 4. Definición de Terminado (DoD)

1. Funcionalidad totalmente desarrollada y alineada al patrón técnico del proyecto (Arquitectura Limpia).
2. Cumplimiento al 100% de los criterios de aceptación en formato Gherkin.
3. Pruebas unitarias de la lógica de negocio ejecutadas exitosamente.
4. Código integrado en main mediante Pull Request aprobado por al menos un compañero (Tech Lead), sin conflictos de compilación.
5. Validaciones de entrada de datos comprobadas (no pesos negativos, no precios nulos).
6. HU probada en QA sin errores y certificada por el Product Owner (Certificación) antes de pasar a Done.

## 5. Supuestos y puntos por confirmar con el Product Owner

1. **HU-00 en In progress:** es la única historia que se está trabajando; si otra ya está en curso, se cambia su estado en el tablero.
2. **Arquitectura:** Arquitectura Limpia con ASP.NET Core MVC + SQL Server (según la documentación del grupo). El parcial menciona Web API + React; si el grupo prefiere esa presentación, solo cambia la capa Web.
3. **HU-16 a HU-26** salen de la documentación del grupo (faenas, gastos, FIFO, trazabilidad, auditoría, alertas, cuentas). Su valor de negocio y estimación son **propuestos** y se deben validar en el refinamiento.
4. **HU-14 (Won't have)** es requerida por HU-01 y HU-07 (necesitan suplidores registrados): conviene revisar su prioridad.
5. Los requerimientos no funcionales y reglas de negocio se citan con su origen (`Parcial` o `Doc.`) porque ambas fuentes numeran RN-01, RN-02… de forma distinta.
