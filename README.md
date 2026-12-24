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
[dinet-prueba-tecnica](https://github.com/sistemasaraujoti/dinet-prueba-tecnica/tree/main)/[backend](https://github.com/sistemasaraujoti/dinet-prueba-tecnica/tree/main/backend)/database/Dinet.sql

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
- **Todo el acceso a datos es por stored procedures** (prefijo `usp_dnt_`), con Dapper.
- **Tablas agregadas**: `STOCK_ALMACEN_ITEM` (saldo materializado por almacén/ítem,
  mantenido transaccionalmente junto con cada movimiento), `TB_TIPO_MOVIMIENTO`
  y `TB_TIPO_DOCUMENTO`.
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
- **Actualizar**: modifica cambios en los movimientos como entradas, salidas y
  transferencias, actualizando también el stock disponible en `STOCK_ALMACEN_ITEM`.
- **Eliminar**: bloquea si revertir el movimiento dejaría el stock negativo
  (aplica a Entradas, y al lado destino de una Transferencia).
- `ALMACEN_DESTINO` es obligatorio solo para Transferencias.
- `CANTIDAD` siempre debe ser mayor a cero, y los campos que forman la clave
  primaria no pueden quedar vacíos.
- El stock disponible se mantiene en una tabla materializada, actualizada en la
  misma transacción de cada movimiento.

---

## Uso de herramientas de IA

Usé **Claude Code**, para análisis de las tablas complementarias respecto al
enunciado y qué tipo de información podía ser ingresada en las tablas para
hacer pruebas en MOV_INVENTARIO y STOCK_ALMACEN_ITEM.

El patrón que se usó es CQRS en el backend.

En el front, un Gateway: una clase que encapsula todas las llamadas HTTP a la API
detrás de métodos simples orientados al negocio.
