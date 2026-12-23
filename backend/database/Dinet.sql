-- =========================================================
--CREAR BASE DE DATOS SI NO EXISTE
-- =========================================================

IF DB_ID('Dinet') IS NULL
BEGIN
    CREATE DATABASE Dinet;
END
GO

USE Dinet;
GO

--TABLA DEL DOCUMENTO
IF OBJECT_ID('MOV_INVENTARIO') IS NULL
BEGIN
    CREATE TABLE MOV_INVENTARIO(
     COD_CIA varchar(5) NOT NULL,
     COMPANIA_VENTA_3 varchar(5) NOT NULL,
     ALMACEN_VENTA varchar(10) NOT NULL,
     TIPO_MOVIMIENTO varchar(2) NOT NULL,
     TIPO_DOCUMENTO varchar(2) NOT NULL,
     NRO_DOCUMENTO varchar(50) NOT NULL,
     COD_ITEM_2 varchar(50) NOT NULL,
     PROVEEDOR varchar(100) NULL,
     ALMACEN_DESTINO varchar(50) NULL,
     CANTIDAD int NULL,
     DOC_REF_1 varchar(50) NULL,
     DOC_REF_2 varchar(50) NULL,
     DOC_REF_3 varchar(50) NULL,
     DOC_REF_4 varchar(50) NULL,
     DOC_REF_5 varchar(50) NULL,
     FECHA_TRANSACCION DATE NULL,
     CONSTRAINT PK_MOV_INVENTARIO PRIMARY KEY CLUSTERED (
       COD_CIA, COMPANIA_VENTA_3, ALMACEN_VENTA, TIPO_MOVIMIENTO,
       TIPO_DOCUMENTO, NRO_DOCUMENTO, COD_ITEM_2)
    )
END
GO

--TABLA TIPO DE MOVIMIENTO
IF OBJECT_ID('TB_TIPO_MOVIMIENTO') IS NULL
BEGIN
    CREATE TABLE TB_TIPO_MOVIMIENTO (
      TIPO_MOVIMIENTO varchar(2) NOT NULL,
      DESCRIPCION varchar(50) NOT NULL,
      CONSTRAINT PK_TB_TIPO_MOVIMIENTO PRIMARY KEY (TIPO_MOVIMIENTO)
    )
END
GO

--TABLA TIPO DE DOCUMENTO
IF OBJECT_ID('TB_TIPO_DOCUMENTO') IS NULL
BEGIN
    CREATE TABLE TB_TIPO_DOCUMENTO (
      TIPO_DOCUMENTO varchar(2) NOT NULL,
      DESCRIPCION varchar(50) NOT NULL,
      CONSTRAINT PK_TB_TIPO_DOCUMENTO PRIMARY KEY (TIPO_DOCUMENTO)
    )
END
GO

--TABLA PARA MANTENER STOCK EN ALMACEN DE ACUERDO A LOS MOVIMIENTOS
IF OBJECT_ID('STOCK_ALMACEN_ITEM') IS NULL
BEGIN
    CREATE TABLE STOCK_ALMACEN_ITEM (
      COD_CIA     varchar(5)  NOT NULL,
      ALMACEN     varchar(10) NOT NULL,
      COD_ITEM    varchar(50) NOT NULL,
      CANTIDAD_DISPONIBLE int NOT NULL DEFAULT 0,
      FECHA_ACTUALIZACION DATETIME NOT NULL DEFAULT GETDATE(),
      CONSTRAINT PK_STOCK_ALMACEN_ITEM PRIMARY KEY CLUSTERED (COD_CIA, ALMACEN, COD_ITEM)
    )
END
GO


-- TABLAS FORANEAS DESDE MOV_INVENTARIO PARA LAS TABLAS TB_TIPO_MOVIMIENTO Y TB_TIPO_DOCUMENTO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOV_TIPO_MOVIMIENTO')
BEGIN
    ALTER TABLE MOV_INVENTARIO
      ADD CONSTRAINT FK_MOV_TIPO_MOVIMIENTO FOREIGN KEY (TIPO_MOVIMIENTO)
          REFERENCES TB_TIPO_MOVIMIENTO(TIPO_MOVIMIENTO)
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MOV_TIPO_DOCUMENTO')
BEGIN
    ALTER TABLE MOV_INVENTARIO
      ADD CONSTRAINT FK_MOV_TIPO_DOCUMENTO FOREIGN KEY (TIPO_DOCUMENTO)
          REFERENCES TB_TIPO_DOCUMENTO(TIPO_DOCUMENTO)
END
GO


-- Indice para que el filtro de consulta (fecha, tipo mov., nro documento)
-- siga siendo rápido con cientos de miles de filas

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'INDICE_MOV_INVENTARIO_Filtros')
BEGIN
    CREATE NONCLUSTERED INDEX INDICE_MOV_INVENTARIO_Filtros
      ON MOV_INVENTARIO (FECHA_TRANSACCION, TIPO_MOVIMIENTO, NRO_DOCUMENTO)
      INCLUDE (ALMACEN_VENTA, COD_ITEM_2, CANTIDAD)
END
GO

--INSERCIONES DATOS INICIALES EN LAS TABLAS TB_TIPO_MOVIMIENTO Y TB_TIPO_DOCUMENTO
IF NOT EXISTS (SELECT 1 FROM TB_TIPO_MOVIMIENTO)
BEGIN
    INSERT INTO TB_TIPO_MOVIMIENTO (TIPO_MOVIMIENTO, DESCRIPCION) VALUES
    ('EN', 'Entrada'),
    ('SA', 'Salida'),
    ('TR', 'Transferencia')
END
GO

IF NOT EXISTS (SELECT 1 FROM TB_TIPO_DOCUMENTO)
BEGIN
    INSERT INTO TB_TIPO_DOCUMENTO (TIPO_DOCUMENTO, DESCRIPCION) VALUES
    ('FC', 'Factura'),
    ('GR', 'Guía de remisión'),
    ('NI', 'Nota de ingreso'),
    ('NS', 'Nota de salida'),
    ('OT', 'Orden de transferencia')
END
GO

--SP PARA ACTUALIZAR EL STOCK
CREATE OR ALTER PROCEDURE usp_dnt_Stock_AplicarAjuste
    @CodCia   VARCHAR(5),
    @Almacen  VARCHAR(10),
    @CodItem  VARCHAR(50),
    @Cantidad INT   -- positivo = entra, negativo = sale
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM STOCK_ALMACEN_ITEM WITH (UPDLOCK, HOLDLOCK)
        WHERE COD_CIA = @CodCia AND ALMACEN = @Almacen AND COD_ITEM = @CodItem
    )
    BEGIN
        UPDATE STOCK_ALMACEN_ITEM
        SET CANTIDAD_DISPONIBLE = CANTIDAD_DISPONIBLE + @Cantidad,
            FECHA_ACTUALIZACION = GETDATE()
        WHERE COD_CIA = @CodCia AND ALMACEN = @Almacen AND COD_ITEM = @CodItem;
    END
    ELSE
    BEGIN
        INSERT INTO STOCK_ALMACEN_ITEM (COD_CIA, ALMACEN, COD_ITEM, CANTIDAD_DISPONIBLE, FECHA_ACTUALIZACION)
        VALUES (@CodCia, @Almacen, @CodItem, @Cantidad, GETDATE());
    END
END
GO


-- Consultar movimientos: filtros opcionales (fecha, tipo, nro documento) + paginación
CREATE OR ALTER PROCEDURE usp_dnt_MovimientoInventario_Consultar
    @FechaDesde      DATE        = NULL,
    @FechaHasta      DATE        = NULL,
    @TipoMovimiento  VARCHAR(2)  = NULL,
    @NroDocumento    VARCHAR(50) = NULL,
    @PageNumber      INT         = 1,
    @PageSize        INT         = 50
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COD_CIA           AS CodCia,
        COMPANIA_VENTA_3  AS CompaniaVenta3,
        ALMACEN_VENTA     AS AlmacenVenta,
        TIPO_MOVIMIENTO   AS TipoMovimiento,
        TIPO_DOCUMENTO    AS TipoDocumento,
        NRO_DOCUMENTO     AS NroDocumento,
        COD_ITEM_2        AS CodItem,
        PROVEEDOR         AS Proveedor,
        ALMACEN_DESTINO   AS AlmacenDestino,
        CANTIDAD          AS Cantidad,
        DOC_REF_1         AS DocRef1,
        DOC_REF_2         AS DocRef2,
        DOC_REF_3         AS DocRef3,
        DOC_REF_4         AS DocRef4,
        DOC_REF_5         AS DocRef5,
        FECHA_TRANSACCION AS FechaTransaccion,
        COUNT(*) OVER()   AS TotalRegistros
    FROM MOV_INVENTARIO
    WHERE (@FechaDesde     IS NULL OR FECHA_TRANSACCION >= @FechaDesde)
      AND (@FechaHasta     IS NULL OR FECHA_TRANSACCION <= @FechaHasta)
      AND (@TipoMovimiento IS NULL OR TIPO_MOVIMIENTO = @TipoMovimiento)
      AND (@NroDocumento   IS NULL OR NRO_DOCUMENTO = @NroDocumento)
    ORDER BY FECHA_TRANSACCION DESC, NRO_DOCUMENTO DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY
    OPTION (RECOMPILE);
END
GO


-- Registrar un movimiento (EN / SA / TR). Bloquea SA/TR si no hay stock suficiente.

CREATE OR ALTER PROCEDURE usp_dnt_MovimientoInventario_Insertar
    @CodCia            VARCHAR(5),
    @CompaniaVenta3    VARCHAR(5),
    @AlmacenVenta      VARCHAR(10),
    @TipoMovimiento    VARCHAR(2),
    @TipoDocumento     VARCHAR(2),
    @NroDocumento      VARCHAR(50),
    @CodItem           VARCHAR(50),
    @Proveedor         VARCHAR(100) = NULL,
    @AlmacenDestino    VARCHAR(50)  = NULL,
    @Cantidad          INT,
    @DocRef1           VARCHAR(50)  = NULL,
    @DocRef2           VARCHAR(50)  = NULL,
    @DocRef3           VARCHAR(50)  = NULL,
    @DocRef4           VARCHAR(50)  = NULL,
    @DocRef5           VARCHAR(50)  = NULL,
    @FechaTransaccion  DATE
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CantidadNeg INT = -@Cantidad;
    DECLARE @StockDisponible INT;

    IF @Cantidad IS NULL OR @Cantidad <= 0
    BEGIN
        RAISERROR('CANTIDAD debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    IF ISNULL(@CodCia,'') = '' OR ISNULL(@CompaniaVenta3,'') = '' OR ISNULL(@AlmacenVenta,'') = ''
       OR ISNULL(@NroDocumento,'') = '' OR ISNULL(@CodItem,'') = ''
    BEGIN
        RAISERROR('Los campos de la clave (compañía, almacén, nro. documento, ítem) no pueden estar vacíos.', 16, 1);
        RETURN;
    END

    IF @TipoMovimiento = 'TR' AND @AlmacenDestino IS NULL
    BEGIN
        RAISERROR('ALMACEN_DESTINO es obligatorio para transferencias.', 16, 1);
        RETURN;
    END

    IF @TipoMovimiento <> 'TR' AND @AlmacenDestino IS NOT NULL
    BEGIN
        RAISERROR('ALMACEN_DESTINO solo aplica a transferencias.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @TipoMovimiento IN ('SA', 'TR')
        BEGIN
            SELECT @StockDisponible = CANTIDAD_DISPONIBLE
            FROM STOCK_ALMACEN_ITEM WITH (UPDLOCK, HOLDLOCK)
            WHERE COD_CIA = @CodCia AND ALMACEN = @AlmacenVenta AND COD_ITEM = @CodItem;

            IF ISNULL(@StockDisponible, 0) < @Cantidad
            BEGIN
                RAISERROR('Stock insuficiente en el almacén origen para esta salida/transferencia.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END

        INSERT INTO MOV_INVENTARIO (
            COD_CIA, COMPANIA_VENTA_3, ALMACEN_VENTA, TIPO_MOVIMIENTO, TIPO_DOCUMENTO,
            NRO_DOCUMENTO, COD_ITEM_2, PROVEEDOR, ALMACEN_DESTINO, CANTIDAD,
            DOC_REF_1, DOC_REF_2, DOC_REF_3, DOC_REF_4, DOC_REF_5, FECHA_TRANSACCION
        )
        VALUES (
            @CodCia, @CompaniaVenta3, @AlmacenVenta, @TipoMovimiento, @TipoDocumento,
            @NroDocumento, @CodItem, @Proveedor, @AlmacenDestino, @Cantidad,
            @DocRef1, @DocRef2, @DocRef3, @DocRef4, @DocRef5, @FechaTransaccion
        );

        IF @TipoMovimiento = 'EN'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @Cantidad;
        ELSE
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @CantidadNeg;

        IF @TipoMovimiento = 'TR'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenDestino, @CodItem, @Cantidad;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


-- Corregir un movimiento existente. No permite cambiar su identidad
-- (compañía, almacén venta, tipo movimiento, tipo documento, nro documento, ítem):
-- solo cantidad, proveedor, almacén destino, fecha y referencias.

CREATE OR ALTER PROCEDURE usp_dnt_MovimientoInventario_Actualizar
    @CodCia            VARCHAR(5),
    @CompaniaVenta3    VARCHAR(5),
    @AlmacenVenta      VARCHAR(10),
    @TipoMovimiento    VARCHAR(2),
    @TipoDocumento     VARCHAR(2),
    @NroDocumento      VARCHAR(50),
    @CodItem           VARCHAR(50),
    @Proveedor         VARCHAR(100) = NULL,
    @AlmacenDestino    VARCHAR(50)  = NULL,
    @Cantidad          INT,
    @DocRef1           VARCHAR(50)  = NULL,
    @DocRef2           VARCHAR(50)  = NULL,
    @DocRef3           VARCHAR(50)  = NULL,
    @DocRef4           VARCHAR(50)  = NULL,
    @DocRef5           VARCHAR(50)  = NULL,
    @FechaTransaccion  DATE
AS
BEGIN
    DECLARE @CantidadNegativa INT = -@Cantidad;
    DECLARE @CantidadAnterior INT;
    DECLARE @AlmacenDestinoAnterior VARCHAR(50);
    DECLARE @CantidadAnteriorNegativa INT;

    BEGIN TRY
        BEGIN TRAN;

        SELECT @CantidadAnterior = CANTIDAD, @AlmacenDestinoAnterior = ALMACEN_DESTINO
        FROM MOV_INVENTARIO
        WHERE COD_CIA = @CodCia
          AND COMPANIA_VENTA_3 = @CompaniaVenta3
          AND ALMACEN_VENTA = @AlmacenVenta
          AND TIPO_MOVIMIENTO = @TipoMovimiento
          AND TIPO_DOCUMENTO = @TipoDocumento
          AND NRO_DOCUMENTO = @NroDocumento
          AND COD_ITEM_2 = @CodItem;

        SET @CantidadAnteriorNegativa = -@CantidadAnterior;

        -- Revertir el efecto anterior antes de aplicar el nuevo
        IF @TipoMovimiento = 'EN'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @CantidadAnteriorNegativa;
        ELSE
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @CantidadAnterior;

        IF @TipoMovimiento = 'TR'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenDestinoAnterior, @CodItem, @CantidadAnteriorNegativa;

        UPDATE MOV_INVENTARIO
        SET
            PROVEEDOR = @Proveedor,
            ALMACEN_DESTINO = @AlmacenDestino,
            CANTIDAD = @Cantidad,
            DOC_REF_1 = @DocRef1,
            DOC_REF_2 = @DocRef2,
            DOC_REF_3 = @DocRef3,
            DOC_REF_4 = @DocRef4,
            DOC_REF_5 = @DocRef5,
            FECHA_TRANSACCION = @FechaTransaccion
        WHERE COD_CIA = @CodCia
          AND COMPANIA_VENTA_3 = @CompaniaVenta3
          AND ALMACEN_VENTA = @AlmacenVenta
          AND TIPO_MOVIMIENTO = @TipoMovimiento
          AND TIPO_DOCUMENTO = @TipoDocumento
          AND NRO_DOCUMENTO = @NroDocumento
          AND COD_ITEM_2 = @CodItem;

        IF @TipoMovimiento = 'EN'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @Cantidad;
        ELSE
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @CantidadNegativa;

        IF @TipoMovimiento = 'TR'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenDestino, @CodItem, @Cantidad;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;

        THROW;
    END CATCH
END
GO


-- Eliminar un movimiento

CREATE OR ALTER PROCEDURE usp_dnt_MovimientoInventario_Eliminar
    @CodCia            VARCHAR(5),
    @CompaniaVenta3    VARCHAR(5),
    @AlmacenVenta      VARCHAR(10),
    @TipoMovimiento    VARCHAR(2),
    @TipoDocumento     VARCHAR(2),
    @NroDocumento      VARCHAR(50),
    @CodItem           VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Cantidad INT;
    DECLARE @AlmacenDestino VARCHAR(50);
    DECLARE @CantidadNeg INT;
    DECLARE @StockDisponible INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Leer el movimiento (bloqueando la fila)
        SELECT @Cantidad = CANTIDAD, @AlmacenDestino = ALMACEN_DESTINO
        FROM MOV_INVENTARIO WITH (UPDLOCK, HOLDLOCK)
        WHERE COD_CIA = @CodCia AND COMPANIA_VENTA_3 = @CompaniaVenta3
          AND ALMACEN_VENTA = @AlmacenVenta AND TIPO_MOVIMIENTO = @TipoMovimiento
          AND TIPO_DOCUMENTO = @TipoDocumento AND NRO_DOCUMENTO = @NroDocumento
          AND COD_ITEM_2 = @CodItem;

        IF @Cantidad IS NULL
        BEGIN
            RAISERROR('El movimiento indicado no existe.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        SET @CantidadNeg = -@Cantidad;

        -- 2. Validar que revertir no deje stock negativo
        IF @TipoMovimiento = 'EN'
        BEGIN
            SELECT @StockDisponible = CANTIDAD_DISPONIBLE
            FROM STOCK_ALMACEN_ITEM WITH (UPDLOCK, HOLDLOCK)
            WHERE COD_CIA = @CodCia AND ALMACEN = @AlmacenVenta AND COD_ITEM = @CodItem;

            IF ISNULL(@StockDisponible, 0) < @Cantidad
            BEGIN
                RAISERROR('No se puede eliminar: el stock de ese almacén ya se consumió, quedaría negativo.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END

        IF @TipoMovimiento = 'TR'
        BEGIN
            SELECT @StockDisponible = CANTIDAD_DISPONIBLE
            FROM STOCK_ALMACEN_ITEM WITH (UPDLOCK, HOLDLOCK)
            WHERE COD_CIA = @CodCia AND ALMACEN = @AlmacenDestino AND COD_ITEM = @CodItem;

            IF ISNULL(@StockDisponible, 0) < @Cantidad
            BEGIN
                RAISERROR('No se puede eliminar: el stock del almacén destino ya se consumió, quedaría negativo.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END
        END

        -- 3. Revertir el efecto sobre el stock
        IF @TipoMovimiento = 'EN'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @CantidadNeg;
        ELSE
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenVenta, @CodItem, @Cantidad;

        IF @TipoMovimiento = 'TR'
            EXEC usp_dnt_Stock_AplicarAjuste @CodCia, @AlmacenDestino, @CodItem, @CantidadNeg;

        -- 4. Eliminar el movimiento
        DELETE FROM MOV_INVENTARIO
        WHERE COD_CIA = @CodCia AND COMPANIA_VENTA_3 = @CompaniaVenta3
          AND ALMACEN_VENTA = @AlmacenVenta AND TIPO_MOVIMIENTO = @TipoMovimiento
          AND TIPO_DOCUMENTO = @TipoDocumento AND NRO_DOCUMENTO = @NroDocumento
          AND COD_ITEM_2 = @CodItem;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


-- Consultar stock disponible (filtros opcionales: almacén, ítem)

CREATE OR ALTER PROCEDURE usp_dnt_Stock_Consultar
    @CodCia   VARCHAR(5),
    @Almacen  VARCHAR(10) = NULL,
    @CodItem  VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COD_CIA             AS CodCia,
        ALMACEN             AS Almacen,
        COD_ITEM            AS CodItem,
        CANTIDAD_DISPONIBLE AS CantidadDisponible,
        FECHA_ACTUALIZACION AS FechaActualizacion
    FROM STOCK_ALMACEN_ITEM
    WHERE COD_CIA = @CodCia
      AND (@Almacen IS NULL OR ALMACEN = @Almacen)
      AND (@CodItem IS NULL OR COD_ITEM = @CodItem)
    ORDER BY ALMACEN, COD_ITEM
    OPTION (RECOMPILE);
END
GO

--LISTAR TIPO DE MOVIMIENTOS Y LISTAR TIPODE DOCUMENTOS
CREATE OR ALTER PROCEDURE usp_dnt_TipoMovimiento_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TIPO_MOVIMIENTO AS Codigo, DESCRIPCION AS Descripcion
    FROM TB_TIPO_MOVIMIENTO WITH (NOLOCK)
    ORDER BY TIPO_MOVIMIENTO;
END
GO

CREATE OR ALTER PROCEDURE usp_dnt_TipoDocumento_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TIPO_DOCUMENTO AS Codigo, DESCRIPCION AS Descripcion
    FROM TB_TIPO_DOCUMENTO WITH (NOLOCK)
    ORDER BY TIPO_DOCUMENTO;
END
GO


TRUNCATE TABLE MOV_INVENTARIO
GO

TRUNCATE TABLE STOCK_ALMACEN_ITEM
GO


INSERT INTO STOCK_ALMACEN_ITEM (COD_CIA, ALMACEN, COD_ITEM, CANTIDAD_DISPONIBLE) VALUES
('C001', 'ALM01', 'ITM-1001', 100),
('C001', 'ALM01', 'ITM-1002', 100),
('C001', 'ALM01', 'ITM-1003', 100),
('C001', 'ALM02', 'ITM-1001', 50),
('C001', 'ALM02', 'ITM-1002', 50),
('C001', 'ALM02', 'ITM-1003', 50)
GO

INSERT INTO MOV_INVENTARIO (
    COD_CIA, COMPANIA_VENTA_3, ALMACEN_VENTA, TIPO_MOVIMIENTO, TIPO_DOCUMENTO,
    NRO_DOCUMENTO, COD_ITEM_2, PROVEEDOR, ALMACEN_DESTINO, CANTIDAD, FECHA_TRANSACCION
) VALUES
-- ITM-1001: 150 (EN) - 20 (SA) - 30 (TR) = 100 en ALM01; 30 (TR) + 20 (EN) = 50 en ALM02
('C001', '001', 'ALM01', 'EN', 'NI', 'NI-0001', 'ITM-1001', 'Proveedor Uno', NULL,    150, '2026-12-01'),
('C001', '001', 'ALM01', 'SA', 'NS', 'NS-0001', 'ITM-1001', NULL,            NULL,    20,  '2026-12-05'),
('C001', '001', 'ALM01', 'TR', 'OT', 'OT-0001', 'ITM-1001', NULL,            'ALM02', 30,  '2026-12-08'),
('C001', '001', 'ALM02', 'EN', 'NI', 'NI-0002', 'ITM-1001', 'Proveedor Dos', NULL,    20,  '2026-12-10'),

-- ITM-1002: 120 (EN) - 10 (SA) - 10 (TR) = 100 en ALM01; 10 (TR) + 40 (EN) = 50 en ALM02
('C001', '001', 'ALM01', 'EN', 'NI', 'NI-0003', 'ITM-1002', 'Proveedor Uno', NULL,    120, '2026-12-01'),
('C001', '001', 'ALM01', 'SA', 'NS', 'NS-0002', 'ITM-1002', NULL,            NULL,    10,  '2026-12-05'),
('C001', '001', 'ALM01', 'TR', 'OT', 'OT-0002', 'ITM-1002', NULL,            'ALM02', 10,  '2026-12-08'),
('C001', '001', 'ALM02', 'EN', 'NI', 'NI-0004', 'ITM-1002', 'Proveedor Dos', NULL,    40,  '2026-12-10'),

-- ITM-1003: 140 (EN) - 10 (SA) - 30 (TR) = 100 en ALM01; 30 (TR) + 20 (EN) = 50 en ALM02
('C001', '001', 'ALM01', 'EN', 'NI', 'NI-0005', 'ITM-1003', 'Proveedor Uno', NULL,    140, '2026-12-01'),
('C001', '001', 'ALM01', 'SA', 'NS', 'NS-0003', 'ITM-1003', NULL,            NULL,    10,  '2026-12-05'),
('C001', '001', 'ALM01', 'TR', 'OT', 'OT-0003', 'ITM-1003', NULL,            'ALM02', 30,  '2026-12-08'),
('C001', '001', 'ALM02', 'EN', 'NI', 'NI-0006', 'ITM-1003', 'Proveedor Dos', NULL,    20,  '2026-12-10')
GO

select*from MOV_INVENTARIO
go

select*from STOCK_ALMACEN_ITEM
go
