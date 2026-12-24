# Prueba Técnica .NET — Gestión de inventario (Dinet)

Aplicación para registrar, corregir, eliminar y consultar movimientos de inventario
(entradas, salidas y transferencias entre almacenes), y conocer el stock disponible
por almacén e ítem.

- **Backend**: API en .NET 8 (`backend/`), toda la lógica de negocio y todo el acceso
  a datos por stored procedures (SQL Server).
- **Frontend**: cliente de escritorio en WinForms sobre .NET Framework 4.8 (`FrontEnd/`),
  consume el backend solo por HTTP.

> Este README asume que ambos proyectos viven en una misma carpeta raíz, como
> subcarpetas `backend/` y `FrontEnd/`.

---

## Cómo levantar la solución

### Requisitos previos

- SQL Server (local o remoto).
- .NET 8 SDK.
- .NET Framework 4.8 (Developer Pack) para compilar/ejecutar el WinForms.
- Visual Studio 2022 (recomendado para abrir y ejecutar `FrontEnd/Dinet.FrontEnd.slnx`,
  por el diseñador visual de formularios).

### 1. Base de datos

Un solo script crea la base, las tablas, el índice, los catálogos semilla y los
stored procedures.

Se ingresó datos iniciales de prueba en el script.

### 2. Backend (API)

Queda escuchando en `https://localhost:7032` (Swagger en `/swagger`).

### 3. Frontend (WinForms)

Abrí `FrontEnd\Dinet.FrontEnd.slnx` en Visual Studio y ejecutá el proyecto
(`F5`), con la API ya corriendo. Si la API quedó en otro puerto, ajustá
`ApiBaseUrl` en `FrontEnd\App.config`.

---

## Arquitectura y decisiones de diseño

### Capas (backend)

```
Domain          → entidades puras, sin dependencias (MovimientoInventario, StockAlmacenItem, ...)
Application     → contratos CQRS (IMovimientoCommandService, IMovimientoQueryService), solo depende de Domain
Infrastructure  → implementa esos contratos: repositorios con Dapper + stored procedures
Api             → controllers HTTP + manejo de errores
```

- **PATRON CQRS**: una interfaz para comandos (`RegistrarAsync`,
  `CorregirAsync`, `EliminarAsync`) y otra para consultas (`ConsultarAsync`,
  `ConsultarStockAsync`, `ListarTiposMovimientoAsync`, `ObtenerNotas`), sin
  MediatR ni buses de eventos.
- **Todo el acceso a datos es por stored procedures** (prefijo `usp_dnt_`, según
  pide el enunciado), vía Dapper. Los SP de consulta alias sus columnas
  (`COD_ITEM_2 AS CodItem`, etc.) para que Dapper mapee directo a las entidades,
  sin clases intermedias de traducción.
- **Tablas agregadas** (sin tocar la clave primaria de `MOV_INVENTARIO`, que
  viene dada): `STOCK_ALMACEN_ITEM` (saldo materializado por almacén/ítem,
  mantenido transaccionalmente junto con cada movimiento), `TB_TIPO_MOVIMIENTO`
  y `TB_TIPO_DOCUMENTO` (catálogos).
- **Índice** `INDICE_MOV_INVENTARIO_Filtros` sobre `(FECHA_TRANSACCION, TIPO_MOVIMIENTO, NRO_DOCUMENTO)`,
  con columnas incluidas, para que la consulta paginada siga rindiendo con
  cientos de miles de filas.
- **Frontend**: WinForms (.NET Framework 4.8, según pide el enunciado) que solo
  arma peticiones HTTP y muestra resultados/errores — ninguna regla de negocio
  vive en el front, todo pasa por la API.

---

## Supuestos (reglas no definidas en el enunciado, resueltas con criterio propio)

- **Registrar**: bloquea Salidas y Transferencias si no hay stock suficiente en
  el almacén de origen.
- **Corregir**: no valida el stock disponible al cambiar la cantidad de un
  movimiento existente — se asumió que corregir es una operación administrativa
  inmediata, priorizando poder arreglar errores de captura por sobre
  bloquearlos.
- **Eliminar**: bloquea si revertir el movimiento dejaría el stock negativo
  (aplica a Entradas, y al lado destino de una Transferencia). Es la pregunta que
  el propio enunciado deja abierta como ejemplo ("qué pasa si se elimina una
  entrada cuyo stock ya salió").
- `ALMACEN_DESTINO` es obligatorio solo para Transferencias, y no debe venir en
  Entradas/Salidas.
- `CANTIDAD` siempre debe ser mayor a cero, y los campos que forman la clave
  primaria no pueden quedar vacíos.
- El stock disponible se mantiene en una tabla materializada, actualizada en la
  misma transacción que cada movimiento — nunca se calcula sumando
  `MOV_INVENTARIO` al vuelo, por rendimiento con tablas grandes.
- `DOC_REF_1..5` no tienen ninguna regla de negocio definida en el enunciado;
  quedan como campos libres opcionales. El frontend no expone su edición (se
  evaluó que no aportaban a la UX), pero preserva el valor existente de
  `DOC_REF_1` al corregir un movimiento que ya lo tuviera.
- `ObtenerNotas` devuelve la lista fija `{"A", "B", "C"}` tal como lo pide el
  enunciado, sin ninguna regla de negocio real detrás.

---

## Uso de herramientas de IA

Usé **Claude Code** durante toda la construcción de este proyecto:
para análisis de las tablas complementarias respecto al enunciado y qué tipo de
información podía ser ingresada para hacer pruebas en MOV_INVENTARIO y STOCK_ALMACEN_ITEM.

El patrón que se usó es CQRS en el backend.

En el front, un Gateway: una clase que encapsula todas las llamadas HTTP a la API
detrás de métodos simples orientados al negocio.
