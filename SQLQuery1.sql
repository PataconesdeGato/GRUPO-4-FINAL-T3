IF DB_ID(N'LaESTAMPIDA') IS NOT NULL
BEGIN
    ALTER DATABASE LaESTAMPIDA SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LaESTAMPIDA;
END;
GO

CREATE DATABASE LaESTAMPIDA;
GO
USE LaESTAMPIDA;
GO

IF SCHEMA_ID(N'mant') IS NULL EXEC(N'CREATE SCHEMA mant');
GO
IF SCHEMA_ID(N'core') IS NULL EXEC(N'CREATE SCHEMA core');
GO

/* =====================================================================
   1. TABLAS MANTENEDORES ([mant]) — SIN RECETAS
   ===================================================================== */

CREATE TABLE mant.CategoriaProducto (
    idCategoriaProducto INT IDENTITY(1,1) CONSTRAINT PK_CategoriaProducto PRIMARY KEY,
    nombre              NVARCHAR(50) NOT NULL CONSTRAINT UQ_CategoriaProducto_nombre UNIQUE,
    estado              BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.CategoriaInsumo (
    idCategoriaInsumo INT IDENTITY(1,1) CONSTRAINT PK_CategoriaInsumo PRIMARY KEY,
    nombre            NVARCHAR(50) NOT NULL CONSTRAINT UQ_CategoriaInsumo_nombre UNIQUE,
    estado            BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Mesa (
    idMesa    INT IDENTITY(1,1) CONSTRAINT PK_Mesa PRIMARY KEY,
    numero    INT NOT NULL CONSTRAINT UQ_Mesa_numero UNIQUE,
    capacidad INT NOT NULL CONSTRAINT CK_Mesa_capacidad CHECK (capacidad > 0),
    ubicacion NVARCHAR(50) NULL,
    estado    BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Cliente (
    idCliente          INT IDENTITY(1,1) CONSTRAINT PK_Cliente PRIMARY KEY,
    documentoIdentidad VARCHAR(15) NOT NULL CONSTRAINT UQ_Cliente_documento UNIQUE,
    nombres            NVARCHAR(150) NOT NULL,
    telefono           VARCHAR(15) NULL,
    estado             BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Proveedor (
    idProveedor INT IDENTITY(1,1) CONSTRAINT PK_Proveedor PRIMARY KEY,
    ruc         VARCHAR(11) NOT NULL CONSTRAINT UQ_Proveedor_ruc UNIQUE
                CONSTRAINT CK_Proveedor_ruc CHECK (LEN(ruc) = 11 AND ruc NOT LIKE '%[^0-9]%'),
    razonSocial NVARCHAR(150) NOT NULL,
    telefono    VARCHAR(15) NULL,
    correo      VARCHAR(100) NULL,
    direccion   NVARCHAR(200) NULL,
    estado      BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Empleado (
    idEmpleado INT IDENTITY(1,1) CONSTRAINT PK_Empleado PRIMARY KEY,
    dni        VARCHAR(8) NOT NULL CONSTRAINT UQ_Empleado_dni UNIQUE
               CONSTRAINT CK_Empleado_dni CHECK (LEN(dni) = 8 AND dni NOT LIKE '%[^0-9]%'),
    nombres    NVARCHAR(150) NOT NULL,
    cargo      VARCHAR(20) NOT NULL
               CONSTRAINT CK_Empleado_cargo CHECK (cargo IN ('Chef','JefeCocina','Mesero','Almacenero','JefeAlmacen','Recepcionista','Administrador')),
    turno      VARCHAR(10) NOT NULL
               CONSTRAINT CK_Empleado_turno CHECK (turno IN ('Manana','Tarde','Noche')),
    telefono   VARCHAR(15) NULL,
    correo     VARCHAR(100) NULL,
    estado     BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Usuario (
    idUsuario  INT IDENTITY(1,1) CONSTRAINT PK_Usuario PRIMARY KEY,
    idEmpleado INT NOT NULL CONSTRAINT UQ_Usuario_empleado UNIQUE
               CONSTRAINT FK_Usuario_Empleado REFERENCES mant.Empleado (idEmpleado),
    usuario    VARCHAR(30) NOT NULL CONSTRAINT UQ_Usuario_usuario UNIQUE,
    claveHash  VARCHAR(256) NOT NULL,
    rol        VARCHAR(20) NOT NULL
               CONSTRAINT CK_Usuario_rol CHECK (rol IN ('Recepcionista','Mesero','JefeCocina','JefeAlmacen','Administrador')),
    estado     BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Producto (
    idProducto          INT IDENTITY(1,1) CONSTRAINT PK_Producto PRIMARY KEY,
    codigo              VARCHAR(20) NOT NULL CONSTRAINT UQ_Producto_codigo UNIQUE,
    nombre              NVARCHAR(100) NOT NULL,
    precio              DECIMAL(10,2) NOT NULL CONSTRAINT CK_Producto_precio CHECK (precio >= 0),
    idCategoriaProducto INT NOT NULL CONSTRAINT FK_Producto_Categoria REFERENCES mant.CategoriaProducto (idCategoriaProducto),
    estado              BIT NOT NULL DEFAULT 1
);

CREATE TABLE mant.Insumo (
    idInsumo          INT IDENTITY(1,1) CONSTRAINT PK_Insumo PRIMARY KEY,
    codigo            VARCHAR(20) NOT NULL CONSTRAINT UQ_Insumo_codigo UNIQUE,
    nombre            NVARCHAR(100) NOT NULL,
    unidadMedida      VARCHAR(10) NOT NULL,
    idCategoriaInsumo INT NOT NULL CONSTRAINT FK_Insumo_Categoria REFERENCES mant.CategoriaInsumo (idCategoriaInsumo),
    stockAlmacen      DECIMAL(12,3) NOT NULL DEFAULT 0 CONSTRAINT CK_Insumo_stockAlmacen CHECK (stockAlmacen >= 0),
    stockCocina       DECIMAL(12,3) NOT NULL DEFAULT 0 CONSTRAINT CK_Insumo_stockCocina CHECK (stockCocina >= 0),
    stockMinimo       DECIMAL(12,3) NOT NULL DEFAULT 0 CONSTRAINT CK_Insumo_stockMinimo CHECK (stockMinimo >= 0),
    estado            BIT NOT NULL DEFAULT 1
);

/* =====================================================================
   2. TABLAS PROCESOS CORE ([core])
   ===================================================================== */

-- CORE 1: Reservas (rango inicio/fin + fusión de mesas)
CREATE TABLE core.Reserva (
    idReserva        INT IDENTITY(1,1) CONSTRAINT PK_Reserva PRIMARY KEY,
    codigoVale       VARCHAR(20) NOT NULL CONSTRAINT UQ_Reserva_vale UNIQUE,
    idCliente        INT NOT NULL CONSTRAINT FK_Reserva_Cliente REFERENCES mant.Cliente (idCliente),
    numeroComensales INT NOT NULL CONSTRAINT CK_Reserva_comensales CHECK (numeroComensales > 0),
    fechaHoraInicio  DATETIME2(0) NOT NULL,
    fechaHoraFin     DATETIME2(0) NOT NULL,
    estado           VARCHAR(15) NOT NULL DEFAULT 'Registrada'
                     CONSTRAINT CK_Reserva_estado CHECK (estado IN ('Registrada','Atendida','Anulada','Inasistencia')),
    fechaRegistro    DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Reserva_rango CHECK (DATEDIFF(MINUTE, fechaHoraInicio, fechaHoraFin) >= 60)
);

CREATE TABLE core.ReservaMesa (
    idReserva   INT NOT NULL CONSTRAINT FK_ReservaMesa_Reserva REFERENCES core.Reserva (idReserva),
    idMesa      INT NOT NULL CONSTRAINT FK_ReservaMesa_Mesa    REFERENCES mant.Mesa (idMesa),
    esPrincipal BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_ReservaMesa PRIMARY KEY (idReserva, idMesa)
);

-- CORE 2: Pedido (Venta)
CREATE TABLE core.Pedido (
    idPedido   INT IDENTITY(1,1) CONSTRAINT PK_Pedido PRIMARY KEY,
    fecha      DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    fechaEnvio DATETIME2(0) NULL,
    idMesa     INT NOT NULL CONSTRAINT FK_Pedido_Mesa REFERENCES mant.Mesa (idMesa),
    idReserva  INT NULL CONSTRAINT FK_Pedido_Reserva REFERENCES core.Reserva (idReserva),
    idCliente  INT NULL CONSTRAINT FK_Pedido_Cliente REFERENCES mant.Cliente (idCliente),
    idUsuario  INT NOT NULL CONSTRAINT FK_Pedido_Usuario REFERENCES mant.Usuario (idUsuario),
    estado     VARCHAR(15) NOT NULL DEFAULT 'Registrado'
               CONSTRAINT CK_Pedido_estado CHECK (estado IN ('Registrado','Enviado','Anulado'))
);

CREATE TABLE core.DetallePedido (
    idDetallePedido INT IDENTITY(1,1) CONSTRAINT PK_DetallePedido PRIMARY KEY,
    idPedido        INT NOT NULL CONSTRAINT FK_DetallePedido_Pedido REFERENCES core.Pedido (idPedido),
    idProducto      INT NOT NULL CONSTRAINT FK_DetallePedido_Producto REFERENCES mant.Producto (idProducto),
    cantidad        INT NOT NULL CONSTRAINT CK_DetallePedido_cantidad CHECK (cantidad > 0),
    precioUnitario  DECIMAL(10,2) NOT NULL CONSTRAINT CK_DetallePedido_precio CHECK (precioUnitario >= 0),
    modificacion    NVARCHAR(200) NULL
);

-- CORE 3: Pre-Preparaciones (Complementos / Mise en place)
CREATE TABLE core.PrePreparaciones (
    idPrePreparacion INT IDENTITY(1,1) CONSTRAINT PK_PrePreparaciones PRIMARY KEY,
    fecha            DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idInsumo         INT NOT NULL CONSTRAINT FK_PrePreparaciones_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidad         DECIMAL(12,3) NOT NULL CONSTRAINT CK_PrePreparaciones_cantidad CHECK (cantidad > 0),
    idUsuario        INT NOT NULL CONSTRAINT FK_PrePreparaciones_Usuario REFERENCES mant.Usuario (idUsuario),
    observacion      NVARCHAR(200) NULL,
    estado           VARCHAR(15) NOT NULL DEFAULT 'Pendiente'
                     CONSTRAINT CK_PrePreparaciones_estado CHECK (estado IN ('Pendiente','EnProceso','Completado','Anulado'))
);

-- CORE 4: Preparación de Pedido en Cocina
CREATE TABLE core.Preparacion (
    idPreparacion     INT IDENTITY(1,1) CONSTRAINT PK_Preparacion PRIMARY KEY,
    idPedido          INT NOT NULL CONSTRAINT UQ_Preparacion_pedido UNIQUE
                      CONSTRAINT FK_Preparacion_Pedido REFERENCES core.Pedido (idPedido),
    idChef            INT NULL CONSTRAINT FK_Preparacion_Chef REFERENCES mant.Empleado (idEmpleado),
    idUsuario         INT NOT NULL CONSTRAINT FK_Preparacion_Usuario REFERENCES mant.Usuario (idUsuario),
    fechaVerificacion DATETIME2(0) NULL,
    fechaInicio       DATETIME2(0) NULL,
    fechaEmplatado    DATETIME2(0) NULL,
    fechaAviso        DATETIME2(0) NULL,
    estado            VARCHAR(15) NOT NULL DEFAULT 'Pendiente'
                      CONSTRAINT CK_Preparacion_estado CHECK (estado IN ('Pendiente','EnPreparacion','Emplatado','Avisado'))
);

-- CORE 5: Orden de Compra
CREATE TABLE core.OrdenCompra (
    idOrdenCompra        INT IDENTITY(1,1) CONSTRAINT PK_OrdenCompra PRIMARY KEY,
    fecha                DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    fechaEstimadaEntrega DATE NULL,
    idProveedor          INT NOT NULL CONSTRAINT FK_OrdenCompra_Proveedor REFERENCES mant.Proveedor (idProveedor),
    idUsuario            INT NOT NULL CONSTRAINT FK_OrdenCompra_Usuario REFERENCES mant.Usuario (idUsuario),
    total                DECIMAL(12,2) NOT NULL DEFAULT 0 CONSTRAINT CK_OrdenCompra_total CHECK (total >= 0),
    estado               VARCHAR(20) NOT NULL DEFAULT 'Emitida'
                         CONSTRAINT CK_OrdenCompra_estado CHECK (estado IN ('Emitida','RecibidaParcial','Recibida','Anulada'))
);

CREATE TABLE core.DetalleOrdenCompra (
    idDetalleOrdenCompra INT IDENTITY(1,1) CONSTRAINT PK_DetalleOrdenCompra PRIMARY KEY,
    idOrdenCompra        INT NOT NULL CONSTRAINT FK_DetalleOC_OrdenCompra REFERENCES core.OrdenCompra (idOrdenCompra),
    idInsumo             INT NOT NULL CONSTRAINT FK_DetalleOC_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidad             DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetalleOC_cantidad CHECK (cantidad > 0),
    precioUnitario       DECIMAL(10,2) NOT NULL CONSTRAINT CK_DetalleOC_precio CHECK (precioUnitario >= 0),
    cantidadRecibida     DECIMAL(12,3) NOT NULL DEFAULT 0,
    importe              AS (cantidad * precioUnitario),
    CONSTRAINT UQ_DetalleOC UNIQUE (idOrdenCompra, idInsumo),
    CONSTRAINT CK_DetalleOC_recibida CHECK (cantidadRecibida >= 0 AND cantidadRecibida <= cantidad)
);

-- CORE 6: Ingreso de Insumos e Incidencias
CREATE TABLE core.IngresoInsumos (
    idIngreso       INT IDENTITY(1,1) CONSTRAINT PK_IngresoInsumos PRIMARY KEY,
    fecha           DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idOrdenCompra   INT NOT NULL CONSTRAINT FK_Ingreso_OrdenCompra REFERENCES core.OrdenCompra (idOrdenCompra),
    idUsuario       INT NOT NULL CONSTRAINT FK_Ingreso_Usuario REFERENCES mant.Usuario (idUsuario),
    tipoDocumento   VARCHAR(10) NOT NULL CONSTRAINT CK_Ingreso_tipo CHECK (tipoDocumento IN ('Factura','Guia')),
    numeroDocumento VARCHAR(20) NOT NULL,
    estado          VARCHAR(10) NOT NULL DEFAULT 'Registrado'
                    CONSTRAINT CK_Ingreso_estado CHECK (estado IN ('Registrado','Anulado'))
);

CREATE TABLE core.DetalleIngreso (
    idDetalleIngreso INT IDENTITY(1,1) CONSTRAINT PK_DetalleIngreso PRIMARY KEY,
    idIngreso        INT NOT NULL CONSTRAINT FK_DetalleIngreso_Ingreso REFERENCES core.IngresoInsumos (idIngreso),
    idInsumo         INT NOT NULL CONSTRAINT FK_DetalleIngreso_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidadRecibida DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetalleIngreso_cantidad CHECK (cantidadRecibida > 0),
    peso             DECIMAL(10,3) NULL,
    resultado        VARCHAR(10) NOT NULL CONSTRAINT CK_DetalleIngreso_resultado CHECK (resultado IN ('Aceptado','Rechazado'))
);

CREATE TABLE core.Incidencia (
    idIncidencia INT IDENTITY(1,1) CONSTRAINT PK_Incidencia PRIMARY KEY,
    idIngreso    INT NOT NULL CONSTRAINT FK_Incidencia_Ingreso REFERENCES core.IngresoInsumos (idIngreso),
    idInsumo     INT NOT NULL CONSTRAINT FK_Incidencia_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidad     DECIMAL(12,3) NOT NULL CONSTRAINT CK_Incidencia_cantidad CHECK (cantidad > 0),
    motivo       VARCHAR(10) NOT NULL CONSTRAINT CK_Incidencia_motivo CHECK (motivo IN ('Calidad','Peso')),
    fecha        DATETIME2(0) NOT NULL DEFAULT SYSDATETIME()
);

-- CORE 7: Pedido de Insumos (Cocina -> Almacén)
CREATE TABLE core.PedidoInsumos (
    idPedidoInsumos INT IDENTITY(1,1) CONSTRAINT PK_PedidoInsumos PRIMARY KEY,
    fecha           DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idUsuario       INT NOT NULL CONSTRAINT FK_PedidoInsumos_Usuario REFERENCES mant.Usuario (idUsuario),
    idOrdenCompra   INT NULL CONSTRAINT FK_PedidoInsumos_OrdenCompra REFERENCES core.OrdenCompra (idOrdenCompra),
    estado          VARCHAR(25) NOT NULL DEFAULT 'Pendiente'
                    CONSTRAINT CK_PedidoInsumos_estado CHECK (estado IN ('Pendiente','Atendido','ConDesabastecimiento','Anulado'))
);

CREATE TABLE core.DetallePedidoInsumos (
    idDetallePedidoInsumos INT IDENTITY(1,1) CONSTRAINT PK_DetallePedidoInsumos PRIMARY KEY,
    idPedidoInsumos        INT NOT NULL CONSTRAINT FK_DetPedInsumos_Pedido REFERENCES core.PedidoInsumos (idPedidoInsumos),
    idInsumo               INT NOT NULL CONSTRAINT FK_DetPedInsumos_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidadSolicitada     DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetPedInsumos_cantidad CHECK (cantidadSolicitada > 0),
    CONSTRAINT UQ_DetPedInsumos UNIQUE (idPedidoInsumos, idInsumo)
);

-- CORE 8: Salida de Insumos (Almacén -> Cocina)
CREATE TABLE core.SalidaInsumos (
    idSalidaInsumos INT IDENTITY(1,1) CONSTRAINT PK_SalidaInsumos PRIMARY KEY,
    idPedidoInsumos INT NOT NULL CONSTRAINT UQ_SalidaInsumos_pedido UNIQUE
                    CONSTRAINT FK_SalidaInsumos_Pedido REFERENCES core.PedidoInsumos (idPedidoInsumos),
    fecha           DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idUsuario       INT NOT NULL CONSTRAINT FK_SalidaInsumos_Usuario REFERENCES mant.Usuario (idUsuario)
);

CREATE TABLE core.DetalleSalida (
    idDetalleSalida   INT IDENTITY(1,1) CONSTRAINT PK_DetalleSalida PRIMARY KEY,
    idSalidaInsumos   INT NOT NULL CONSTRAINT FK_DetalleSalida_Salida REFERENCES core.SalidaInsumos (idSalidaInsumos),
    idInsumo          INT NOT NULL CONSTRAINT FK_DetalleSalida_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidadEntregada DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetalleSalida_cantidad CHECK (cantidadEntregada > 0),
    CONSTRAINT UQ_DetalleSalida UNIQUE (idSalidaInsumos, idInsumo)
);

-- CORE 9: Nota de Insumos (Recepción conforme en Cocina)
CREATE TABLE core.NotaInsumos (
    idNotaInsumos   INT IDENTITY(1,1) CONSTRAINT PK_NotaInsumos PRIMARY KEY,
    idPedidoInsumos INT NOT NULL CONSTRAINT UQ_NotaInsumos_pedido UNIQUE
                    CONSTRAINT FK_NotaInsumos_Pedido REFERENCES core.PedidoInsumos (idPedidoInsumos),
    fecha           DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idUsuario       INT NOT NULL CONSTRAINT FK_NotaInsumos_Usuario REFERENCES mant.Usuario (idUsuario),
    estado          VARCHAR(10) NOT NULL DEFAULT 'Registrada'
                    CONSTRAINT CK_NotaInsumos_estado CHECK (estado IN ('Registrada','Anulada'))
);

CREATE TABLE core.DetalleNotaInsumos (
    idDetalleNota    INT IDENTITY(1,1) CONSTRAINT PK_DetalleNotaInsumos PRIMARY KEY,
    idNotaInsumos    INT NOT NULL CONSTRAINT FK_DetalleNota_Nota REFERENCES core.NotaInsumos (idNotaInsumos),
    idInsumo         INT NOT NULL CONSTRAINT FK_DetalleNota_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidadRecibida DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetalleNota_cantidad CHECK (cantidadRecibida >= 0),
    CONSTRAINT UQ_DetalleNota UNIQUE (idNotaInsumos, idInsumo)
);

-- CORE 10: Inventario Físico y Reporte de Diferencias
CREATE TABLE core.InventarioFisico (
    idInventarioFisico INT IDENTITY(1,1) CONSTRAINT PK_InventarioFisico PRIMARY KEY,
    fechaProgramada    DATE NOT NULL,
    fechaRealizacion   DATETIME2(0) NULL,
    idUsuario          INT NOT NULL CONSTRAINT FK_InventarioFisico_Usuario REFERENCES mant.Usuario (idUsuario),
    estado             VARCHAR(20) NOT NULL DEFAULT 'Programado'
                       CONSTRAINT CK_InventarioFisico_estado CHECK (estado IN ('Programado','Conforme','ConDiferencias','Ajustado','Anulado'))
);

CREATE TABLE core.DetalleInventario (
    idDetalleInventario INT IDENTITY(1,1) CONSTRAINT PK_DetalleInventario PRIMARY KEY,
    idInventarioFisico  INT NOT NULL CONSTRAINT FK_DetalleInv_Inventario REFERENCES core.InventarioFisico (idInventarioFisico),
    idInsumo            INT NOT NULL CONSTRAINT FK_DetalleInv_Insumo REFERENCES mant.Insumo (idInsumo),
    stockRegistrado     DECIMAL(12,3) NOT NULL,
    stockContado        DECIMAL(12,3) NOT NULL CONSTRAINT CK_DetalleInv_contado CHECK (stockContado >= 0),
    diferencia          AS (stockContado - stockRegistrado),
    causa               NVARCHAR(200) NULL,
    CONSTRAINT UQ_DetalleInv UNIQUE (idInventarioFisico, idInsumo)
);

CREATE TABLE core.ReporteDiferencias (
    idReporteDiferencias   INT IDENTITY(1,1) CONSTRAINT PK_ReporteDiferencias PRIMARY KEY,
    idInventarioFisico     INT NOT NULL CONSTRAINT UQ_ReporteDif_inventario UNIQUE
                           CONSTRAINT FK_ReporteDif_Inventario REFERENCES core.InventarioFisico (idInventarioFisico),
    fecha                  DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    idUsuario              INT NOT NULL CONSTRAINT FK_ReporteDif_Usuario REFERENCES mant.Usuario (idUsuario),
    idUsuarioAdministrador INT NULL CONSTRAINT FK_ReporteDif_Admin REFERENCES mant.Usuario (idUsuario),
    fechaRevision          DATETIME2(0) NULL,
    decision               VARCHAR(20) NULL
                           CONSTRAINT CK_ReporteDif_decision CHECK (decision IN ('AjusteAutorizado','AccionCorrectiva')),
    observacion            NVARCHAR(300) NULL
);

-- CORE 11: Ajuste de Inventario
CREATE TABLE core.AjusteInventario (
    idAjusteInventario   INT IDENTITY(1,1) CONSTRAINT PK_AjusteInventario PRIMARY KEY,
    idReporteDiferencias INT NOT NULL CONSTRAINT FK_Ajuste_Reporte REFERENCES core.ReporteDiferencias (idReporteDiferencias),
    idInsumo             INT NOT NULL CONSTRAINT FK_Ajuste_Insumo REFERENCES mant.Insumo (idInsumo),
    cantidad             DECIMAL(12,3) NOT NULL CONSTRAINT CK_Ajuste_cantidad CHECK (cantidad <> 0),
    motivo               NVARCHAR(200) NOT NULL,
    idUsuario            INT NOT NULL CONSTRAINT FK_Ajuste_Usuario REFERENCES mant.Usuario (idUsuario),
    idUsuarioAutoriza    INT NOT NULL CONSTRAINT FK_Ajuste_Autoriza REFERENCES mant.Usuario (idUsuario),
    fecha                DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    estado               VARCHAR(10) NOT NULL DEFAULT 'Registrado'
                         CONSTRAINT CK_Ajuste_estado CHECK (estado IN ('Registrado','Anulado'))
);

/* =====================================================================
   3. ÍNDICES
   ===================================================================== */

CREATE INDEX IX_Reserva_Rango              ON core.Reserva (fechaHoraInicio, fechaHoraFin) INCLUDE (estado, idCliente, numeroComensales);
CREATE INDEX IX_ReservaMesa_Mesa           ON core.ReservaMesa (idMesa) INCLUDE (esPrincipal);
CREATE INDEX IX_Pedido_Fecha                 ON core.Pedido (fecha) INCLUDE (idMesa, estado);
CREATE INDEX IX_Pedido_Mesa_Estado           ON core.Pedido (idMesa, estado);
CREATE INDEX IX_PedidoInsumos_Estado         ON core.PedidoInsumos (estado, fecha);
CREATE INDEX IX_OrdenCompra_Proveedor_Estado ON core.OrdenCompra (idProveedor, estado);
CREATE INDEX IX_IngresoInsumos_OrdenCompra   ON core.IngresoInsumos (idOrdenCompra);
CREATE INDEX IX_Insumo_Categoria             ON mant.Insumo (idCategoriaInsumo);
CREATE INDEX IX_Producto_Categoria           ON mant.Producto (idCategoriaProducto);
GO

/* =====================================================================
   4. PROCEDIMIENTOS ALMACENADOS - MANTENEDORES ([mant])
   ===================================================================== */

/* ---------- CategoriaProducto ---------- */
CREATE OR ALTER PROCEDURE mant.usp_CategoriaProducto_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCategoriaProducto, nombre, estado
    FROM mant.CategoriaProducto
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY nombre;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaProducto_Insertar
    @nombre NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.CategoriaProducto (nombre) VALUES (@nombre);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idCategoriaProducto;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaProducto_Editar
    @idCategoriaProducto INT,
    @nombre NVARCHAR(50),
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.CategoriaProducto WHERE idCategoriaProducto = @idCategoriaProducto)
        THROW 50001, N'La categoría de producto no existe.', 1;
    UPDATE mant.CategoriaProducto
    SET nombre = @nombre, estado = @estado
    WHERE idCategoriaProducto = @idCategoriaProducto;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaProducto_Deshabilitar
    @idCategoriaProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.CategoriaProducto WHERE idCategoriaProducto = @idCategoriaProducto)
        THROW 50001, N'La categoría de producto no existe.', 1;
    UPDATE mant.CategoriaProducto SET estado = 0 WHERE idCategoriaProducto = @idCategoriaProducto;
END;
GO

/* ---------- CategoriaInsumo ---------- */
CREATE OR ALTER PROCEDURE mant.usp_CategoriaInsumo_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCategoriaInsumo, nombre, estado
    FROM mant.CategoriaInsumo
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY nombre;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaInsumo_Insertar
    @nombre NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.CategoriaInsumo (nombre) VALUES (@nombre);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idCategoriaInsumo;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaInsumo_Editar
    @idCategoriaInsumo INT,
    @nombre NVARCHAR(50),
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.CategoriaInsumo WHERE idCategoriaInsumo = @idCategoriaInsumo)
        THROW 50001, N'La categoría de insumo no existe.', 1;
    UPDATE mant.CategoriaInsumo
    SET nombre = @nombre, estado = @estado
    WHERE idCategoriaInsumo = @idCategoriaInsumo;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_CategoriaInsumo_Deshabilitar
    @idCategoriaInsumo INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.CategoriaInsumo WHERE idCategoriaInsumo = @idCategoriaInsumo)
        THROW 50001, N'La categoría de insumo no existe.', 1;
    UPDATE mant.CategoriaInsumo SET estado = 0 WHERE idCategoriaInsumo = @idCategoriaInsumo;
END;
GO

/* ---------- Mesa ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Mesa_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idMesa, numero, capacidad, ubicacion, estado
    FROM mant.Mesa
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY numero;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Mesa_Insertar
    @numero INT,
    @capacidad INT,
    @ubicacion NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Mesa (numero, capacidad, ubicacion) VALUES (@numero, @capacidad, @ubicacion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idMesa;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Mesa_Editar
    @idMesa INT,
    @numero INT,
    @capacidad INT,
    @ubicacion NVARCHAR(50) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Mesa WHERE idMesa = @idMesa)
        THROW 50001, N'La mesa no existe.', 1;
    UPDATE mant.Mesa
    SET numero = @numero, capacidad = @capacidad, ubicacion = @ubicacion, estado = @estado
    WHERE idMesa = @idMesa;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Mesa_Deshabilitar
    @idMesa INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Mesa WHERE idMesa = @idMesa)
        THROW 50001, N'La mesa no existe.', 1;
    UPDATE mant.Mesa SET estado = 0 WHERE idMesa = @idMesa;
END;
GO

/* ---------- Cliente ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Cliente_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCliente, documentoIdentidad, nombres, telefono, estado
    FROM mant.Cliente
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY nombres;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Cliente_BuscarPorDocumento
    @documentoIdentidad VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCliente, documentoIdentidad, nombres, telefono, estado
    FROM mant.Cliente
    WHERE documentoIdentidad = @documentoIdentidad AND estado = 1;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Cliente_Insertar
    @documentoIdentidad VARCHAR(15),
    @nombres NVARCHAR(150),
    @telefono VARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Cliente (documentoIdentidad, nombres, telefono)
    VALUES (@documentoIdentidad, @nombres, @telefono);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idCliente;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Cliente_Editar
    @idCliente INT,
    @documentoIdentidad VARCHAR(15),
    @nombres NVARCHAR(150),
    @telefono VARCHAR(15) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Cliente WHERE idCliente = @idCliente)
        THROW 50001, N'El cliente no existe.', 1;
    UPDATE mant.Cliente
    SET documentoIdentidad = @documentoIdentidad, nombres = @nombres, telefono = @telefono, estado = @estado
    WHERE idCliente = @idCliente;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Cliente_Deshabilitar
    @idCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Cliente WHERE idCliente = @idCliente)
        THROW 50001, N'El cliente no existe.', 1;
    UPDATE mant.Cliente SET estado = 0 WHERE idCliente = @idCliente;
END;
GO

/* ---------- Proveedor ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Proveedor_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idProveedor, ruc, razonSocial, telefono, correo, direccion, estado
    FROM mant.Proveedor
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY razonSocial;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Proveedor_Insertar
    @ruc VARCHAR(11),
    @razonSocial NVARCHAR(150),
    @telefono VARCHAR(15) = NULL,
    @correo VARCHAR(100) = NULL,
    @direccion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Proveedor (ruc, razonSocial, telefono, correo, direccion)
    VALUES (@ruc, @razonSocial, @telefono, @correo, @direccion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idProveedor;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Proveedor_Editar
    @idProveedor INT,
    @ruc VARCHAR(11),
    @razonSocial NVARCHAR(150),
    @telefono VARCHAR(15) = NULL,
    @correo VARCHAR(100) = NULL,
    @direccion NVARCHAR(200) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Proveedor WHERE idProveedor = @idProveedor)
        THROW 50001, N'El proveedor no existe.', 1;
    UPDATE mant.Proveedor
    SET ruc = @ruc, razonSocial = @razonSocial, telefono = @telefono,
        correo = @correo, direccion = @direccion, estado = @estado
    WHERE idProveedor = @idProveedor;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Proveedor_Deshabilitar
    @idProveedor INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Proveedor WHERE idProveedor = @idProveedor)
        THROW 50001, N'El proveedor no existe.', 1;
    UPDATE mant.Proveedor SET estado = 0 WHERE idProveedor = @idProveedor;
END;
GO

/* ---------- Empleado ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Empleado_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idEmpleado, dni, nombres, cargo, turno, telefono, correo, estado
    FROM mant.Empleado
    WHERE @soloActivos = 0 OR estado = 1
    ORDER BY nombres;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Empleado_Insertar
    @dni VARCHAR(8),
    @nombres NVARCHAR(150),
    @cargo VARCHAR(20),
    @turno VARCHAR(10),
    @telefono VARCHAR(15) = NULL,
    @correo VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Empleado (dni, nombres, cargo, turno, telefono, correo)
    VALUES (@dni, @nombres, @cargo, @turno, @telefono, @correo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idEmpleado;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Empleado_Editar
    @idEmpleado INT,
    @dni VARCHAR(8),
    @nombres NVARCHAR(150),
    @cargo VARCHAR(20),
    @turno VARCHAR(10),
    @telefono VARCHAR(15) = NULL,
    @correo VARCHAR(100) = NULL,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Empleado WHERE idEmpleado = @idEmpleado)
        THROW 50001, N'El empleado no existe.', 1;
    UPDATE mant.Empleado
    SET dni = @dni, nombres = @nombres, cargo = @cargo, turno = @turno,
        telefono = @telefono, correo = @correo, estado = @estado
    WHERE idEmpleado = @idEmpleado;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Empleado_Deshabilitar
    @idEmpleado INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Empleado WHERE idEmpleado = @idEmpleado)
        THROW 50001, N'El empleado no existe.', 1;
    BEGIN TRANSACTION;
        UPDATE mant.Empleado SET estado = 0 WHERE idEmpleado = @idEmpleado;
        UPDATE mant.Usuario  SET estado = 0 WHERE idEmpleado = @idEmpleado;
    COMMIT TRANSACTION;
END;
GO

/* ---------- Usuario ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Usuario_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.idUsuario, u.idEmpleado, e.nombres, e.cargo, u.usuario, u.rol, u.estado
    FROM mant.Usuario u
    INNER JOIN mant.Empleado e ON e.idEmpleado = u.idEmpleado
    WHERE @soloActivos = 0 OR u.estado = 1
    ORDER BY u.usuario;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Usuario_Insertar
    @idEmpleado INT,
    @usuario VARCHAR(30),
    @claveHash VARCHAR(256),
    @rol VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Usuario (idEmpleado, usuario, claveHash, rol)
    VALUES (@idEmpleado, @usuario, @claveHash, @rol);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idUsuario;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Usuario_Editar
    @idUsuario INT,
    @usuario VARCHAR(30),
    @claveHash VARCHAR(256) = NULL,
    @rol VARCHAR(20),
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Usuario WHERE idUsuario = @idUsuario)
        THROW 50001, N'El usuario no existe.', 1;
    UPDATE mant.Usuario
    SET usuario = @usuario,
        claveHash = ISNULL(@claveHash, claveHash),
        rol = @rol,
        estado = @estado
    WHERE idUsuario = @idUsuario;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Usuario_Deshabilitar
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Usuario WHERE idUsuario = @idUsuario)
        THROW 50001, N'El usuario no existe.', 1;
    UPDATE mant.Usuario SET estado = 0 WHERE idUsuario = @idUsuario;
END;
GO

/* ---------- Producto ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Producto_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.idProducto, p.codigo, p.nombre, p.precio,
           p.idCategoriaProducto, c.nombre AS categoria, p.estado
    FROM mant.Producto p
    INNER JOIN mant.CategoriaProducto c ON c.idCategoriaProducto = p.idCategoriaProducto
    WHERE @soloActivos = 0 OR p.estado = 1
    ORDER BY p.nombre;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Producto_Insertar
    @codigo VARCHAR(20),
    @nombre NVARCHAR(100),
    @precio DECIMAL(10,2),
    @idCategoriaProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Producto (codigo, nombre, precio, idCategoriaProducto)
    VALUES (@codigo, @nombre, @precio, @idCategoriaProducto);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idProducto;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Producto_Editar
    @idProducto INT,
    @codigo VARCHAR(20),
    @nombre NVARCHAR(100),
    @precio DECIMAL(10,2),
    @idCategoriaProducto INT,
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Producto WHERE idProducto = @idProducto)
        THROW 50001, N'El producto no existe.', 1;
    UPDATE mant.Producto
    SET codigo = @codigo, nombre = @nombre, precio = @precio,
        idCategoriaProducto = @idCategoriaProducto, estado = @estado
    WHERE idProducto = @idProducto;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Producto_Deshabilitar
    @idProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Producto WHERE idProducto = @idProducto)
        THROW 50001, N'El producto no existe.', 1;
    UPDATE mant.Producto SET estado = 0 WHERE idProducto = @idProducto;
END;
GO

/* ---------- Insumo ---------- */
CREATE OR ALTER PROCEDURE mant.usp_Insumo_Listar
    @soloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.idInsumo, i.codigo, i.nombre, i.unidadMedida,
           i.idCategoriaInsumo, c.nombre AS categoria,
           i.stockAlmacen, i.stockCocina, i.stockMinimo, i.estado
    FROM mant.Insumo i
    INNER JOIN mant.CategoriaInsumo c ON c.idCategoriaInsumo = i.idCategoriaInsumo
    WHERE @soloActivos = 0 OR i.estado = 1
    ORDER BY i.nombre;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Insumo_Insertar
    @codigo VARCHAR(20),
    @nombre NVARCHAR(100),
    @unidadMedida VARCHAR(10),
    @idCategoriaInsumo INT,
    @stockInicial DECIMAL(12,3) = 0,
    @stockMinimo DECIMAL(12,3) = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mant.Insumo (codigo, nombre, unidadMedida, idCategoriaInsumo, stockAlmacen, stockMinimo)
    VALUES (@codigo, @nombre, @unidadMedida, @idCategoriaInsumo, @stockInicial, @stockMinimo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idInsumo;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Insumo_Editar
    @idInsumo INT,
    @codigo VARCHAR(20),
    @nombre NVARCHAR(100),
    @unidadMedida VARCHAR(10),
    @idCategoriaInsumo INT,
    @stockMinimo DECIMAL(12,3),
    @estado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Insumo WHERE idInsumo = @idInsumo)
        THROW 50001, N'El insumo no existe.', 1;
    UPDATE mant.Insumo
    SET codigo = @codigo, nombre = @nombre, unidadMedida = @unidadMedida,
        idCategoriaInsumo = @idCategoriaInsumo, stockMinimo = @stockMinimo, estado = @estado
    WHERE idInsumo = @idInsumo;
END;
GO

CREATE OR ALTER PROCEDURE mant.usp_Insumo_Deshabilitar
    @idInsumo INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM mant.Insumo WHERE idInsumo = @idInsumo)
        THROW 50001, N'El insumo no existe.', 1;
    UPDATE mant.Insumo SET estado = 0 WHERE idInsumo = @idInsumo;
END;
GO

/* =====================================================================
   5. PROCEDIMIENTOS ALMACENADOS - PROCESOS CORE ([core])
   ===================================================================== */

/* ---------- CORE 1: Reserva ---------- */
CREATE OR ALTER PROCEDURE core.usp_Reserva_EstadoMesasHoy
    @fechaHoy DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @fechaHoy = ISNULL(@fechaHoy, CAST(SYSDATETIME() AS DATE));

    SELECT
        m.idMesa, m.numero, m.capacidad, m.ubicacion, m.estado,
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM core.ReservaMesa rm
                INNER JOIN core.Reserva r ON r.idReserva = rm.idReserva
                WHERE rm.idMesa = m.idMesa
                  AND CAST(r.fechaHoraInicio AS DATE) = @fechaHoy
                  AND r.estado IN ('Registrada', 'Atendida')
            ) THEN 1
            ELSE 0
        END AS ocupadaHoy
    FROM mant.Mesa m
    WHERE m.estado = 1
    ORDER BY m.numero;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Reserva_ListarPorMesaYFecha
    @idMesa INT,
    @fecha  DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @fecha = ISNULL(@fecha, CAST(SYSDATETIME() AS DATE));

    SELECT
        r.idReserva, r.codigoVale, c.documentoIdentidad, c.nombres AS cliente,
        r.numeroComensales,
        CONVERT(VARCHAR(5), r.fechaHoraInicio, 108) + ' - ' + CONVERT(VARCHAR(5), r.fechaHoraFin, 108) AS horario,
        r.fechaHoraInicio, r.fechaHoraFin, r.estado, rm.esPrincipal,
        (SELECT COUNT(1) FROM core.ReservaMesa rm2 WHERE rm2.idReserva = r.idReserva) AS totalMesasFusionadas,
        CASE
            WHEN r.estado = 'Registrada' AND SYSDATETIME() >= DATEADD(MINUTE, 15, r.fechaHoraInicio) THEN 1
            ELSE 0
        END AS puedeAnular
    FROM core.ReservaMesa rm
    INNER JOIN core.Reserva r ON r.idReserva = rm.idReserva
    INNER JOIN mant.Cliente c ON c.idCliente = r.idCliente
    WHERE rm.idMesa = @idMesa
      AND CAST(r.fechaHoraInicio AS DATE) = @fecha
    ORDER BY r.fechaHoraInicio, r.idReserva;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Reserva_MesasDisponibles
    @fechaHoraInicio DATETIME2(0),
    @fechaHoraFin    DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.idMesa, m.numero, m.capacidad, m.ubicacion, m.estado
    FROM mant.Mesa m
    WHERE m.estado = 1
      AND NOT EXISTS (
            SELECT 1
            FROM core.ReservaMesa rm
            INNER JOIN core.Reserva r ON r.idReserva = rm.idReserva
            WHERE rm.idMesa = m.idMesa
              AND r.estado IN ('Registrada','Atendida')
              AND r.fechaHoraInicio < @fechaHoraFin
              AND r.fechaHoraFin    > @fechaHoraInicio)
    ORDER BY m.numero;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Reserva_Registrar
    @idCliente        INT,
    @numeroComensales INT,
    @fechaHoraInicio  DATETIME2(0),
    @fechaHoraFin     DATETIME2(0),
    @idsMesas         VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @mesas TABLE (idMesa INT PRIMARY KEY);
    INSERT INTO @mesas (idMesa)
    SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(@idsMesas, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @mesas)
        THROW 50030, N'Debe seleccionar al menos una mesa.', 1;
    IF NOT EXISTS (SELECT 1 FROM mant.Cliente WHERE idCliente = @idCliente AND estado = 1)
        THROW 50031, N'El cliente no existe o está deshabilitado.', 1;
    IF DATEDIFF(MINUTE, @fechaHoraInicio, @fechaHoraFin) < 60
        THROW 50032, N'La reserva debe durar como mínimo 1 hora.', 1;
    IF @fechaHoraFin <= SYSDATETIME()
        THROW 50033, N'El horario seleccionado ya pasó.', 1;
    IF EXISTS (SELECT 1 FROM @mesas m LEFT JOIN mant.Mesa t ON t.idMesa = m.idMesa AND t.estado = 1 WHERE t.idMesa IS NULL)
        THROW 50034, N'Alguna de las mesas no existe o está deshabilitada.', 1;
    IF (SELECT SUM(t.capacidad) FROM @mesas m INNER JOIN mant.Mesa t ON t.idMesa = m.idMesa) < @numeroComensales
        THROW 50035, N'La capacidad de las mesas seleccionadas no alcanza para los comensales.', 1;

    BEGIN TRANSACTION;
        IF EXISTS (
            SELECT 1
            FROM core.ReservaMesa rm WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN core.Reserva r ON r.idReserva = rm.idReserva
            INNER JOIN @mesas m       ON m.idMesa = rm.idMesa
            WHERE r.estado IN ('Registrada','Atendida')
              AND r.fechaHoraInicio < @fechaHoraFin
              AND r.fechaHoraFin    > @fechaHoraInicio)
            THROW 50036, N'Alguna de las mesas ya está reservada dentro de ese horario.', 1;

        INSERT INTO core.Reserva (codigoVale, idCliente, numeroComensales, fechaHoraInicio, fechaHoraFin)
        VALUES (LEFT(CONVERT(VARCHAR(36), NEWID()), 20), @idCliente, @numeroComensales, @fechaHoraInicio, @fechaHoraFin);

        DECLARE @id INT = CAST(SCOPE_IDENTITY() AS INT);
        DECLARE @codigo VARCHAR(20) = 'RES-' + RIGHT('000000' + CAST(@id AS VARCHAR(10)), 6);

        UPDATE core.Reserva SET codigoVale = @codigo WHERE idReserva = @id;

        INSERT INTO core.ReservaMesa (idReserva, idMesa, esPrincipal)
        SELECT @id, idMesa, CASE WHEN idMesa = (SELECT MIN(idMesa) FROM @mesas) THEN 1 ELSE 0 END
        FROM @mesas;
    COMMIT TRANSACTION;

    SELECT @id AS idReserva, @codigo AS codigoVale;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Reserva_MarcarLlegada
    @idReserva INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM core.Reserva WHERE idReserva = @idReserva AND estado = 'Registrada')
        THROW 50040, N'La reserva no existe o ya no está en estado Registrada.', 1;
    UPDATE core.Reserva SET estado = 'Atendida' WHERE idReserva = @idReserva;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Reserva_Anular
    @idReserva INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM core.Reserva WHERE idReserva = @idReserva AND estado = 'Registrada')
        THROW 50041, N'La reserva no existe o ya no está en estado Registrada.', 1;
    IF SYSDATETIME() < DATEADD(MINUTE, 15, (SELECT fechaHoraInicio FROM core.Reserva WHERE idReserva = @idReserva))
        THROW 50042, N'Solo puede anularse después de 15 minutos de la hora de inicio.', 1;
    UPDATE core.Reserva SET estado = 'Anulada' WHERE idReserva = @idReserva;
END;
GO

/* ---------- CORE 2: Pedido y DetallePedido ---------- */
CREATE OR ALTER PROCEDURE core.usp_Pedido_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.idPedido, p.fecha, p.fechaEnvio, p.idMesa, m.numero AS numeroMesa,
           p.idReserva, p.idCliente, c.nombres AS cliente, p.idUsuario, u.usuario, p.estado
    FROM core.Pedido p
    INNER JOIN mant.Mesa m ON m.idMesa = p.idMesa
    LEFT JOIN mant.Cliente c ON c.idCliente = p.idCliente
    INNER JOIN mant.Usuario u ON u.idUsuario = p.idUsuario
    WHERE p.estado <> 'Anulado'
      AND NOT EXISTS (
          SELECT 1
          FROM core.Preparacion pr
          WHERE pr.idPedido = p.idPedido
      )
    ORDER BY p.idPedido DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Pedido_Registrar
    @idMesa INT,
    @idReserva INT = NULL,
    @idCliente INT = NULL,
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.Pedido (idMesa, idReserva, idCliente, idUsuario)
    VALUES (@idMesa, @idReserva, @idCliente, @idUsuario);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idPedido;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetallePedido_Listar
    @idPedido INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetallePedido, d.idPedido, d.idProducto, pr.nombre AS producto,
           d.cantidad, d.precioUnitario, d.modificacion
    FROM core.DetallePedido d
    INNER JOIN mant.Producto pr ON pr.idProducto = d.idProducto
    WHERE d.idPedido = @idPedido;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetallePedido_Registrar
    @idPedido INT,
    @idProducto INT,
    @cantidad INT,
    @precioUnitario DECIMAL(10,2),
    @modificacion NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetallePedido (idPedido, idProducto, cantidad, precioUnitario, modificacion)
    VALUES (@idPedido, @idProducto, @cantidad, @precioUnitario, @modificacion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetallePedido;
END;
GO

/* ---------- CORE 3: PrePreparaciones ---------- */
CREATE OR ALTER PROCEDURE core.usp_PrePreparaciones_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.idPrePreparacion, p.fecha, p.idInsumo, i.nombre AS insumo, i.unidadMedida,
           p.cantidad, p.idUsuario, u.usuario, p.observacion, p.estado
    FROM core.PrePreparaciones p
    INNER JOIN mant.Insumo i ON i.idInsumo = p.idInsumo
    INNER JOIN mant.Usuario u ON u.idUsuario = p.idUsuario
    ORDER BY p.idPrePreparacion DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_PrePreparaciones_Registrar
    @idInsumo          INT = NULL,
    @cantidad          DECIMAL(12,3) = NULL,
    @idUsuario         INT = NULL,
    @observacion       NVARCHAR(200) = NULL,
    @idPrePreparacion  INT = NULL,
    @estado            VARCHAR(15) = 'Pendiente'
AS
BEGIN
    SET NOCOUNT ON;

    IF (@idPrePreparacion IS NOT NULL AND @idPrePreparacion > 0)
    BEGIN
        -- Actualiza el estado de una pre-preparación existente
        UPDATE core.PrePreparaciones
        SET estado = @estado
        WHERE idPrePreparacion = @idPrePreparacion;

        SELECT @idPrePreparacion AS idPrePreparacion;
    END
    ELSE
    BEGIN
        -- Registra una nueva pre-preparación
        INSERT INTO core.PrePreparaciones (idInsumo, cantidad, idUsuario, observacion, estado)
        VALUES (@idInsumo, @cantidad, @idUsuario, @observacion, 'Pendiente');

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS idPrePreparacion;
    END
END;
GO

/* ---------- CORE 4: Preparacion (Sin dependencia de Recetas) ---------- */
CREATE OR ALTER PROCEDURE core.usp_Preparacion_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT pr.idPreparacion, pr.idPedido, pr.idChef, e.nombres AS chef,
           pr.idUsuario, pr.fechaVerificacion, pr.fechaInicio, pr.fechaEmplatado, pr.fechaAviso, pr.estado
    FROM core.Preparacion pr
    LEFT JOIN mant.Empleado e ON e.idEmpleado = pr.idChef
    WHERE pr.estado <> 'Avisado'
    ORDER BY pr.idPreparacion DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Preparacion_Registrar
    @idPedido      INT = NULL,
    @idChef        INT = NULL,
    @idUsuario     INT = NULL,
    @idPreparacion INT = NULL,
    @estado        VARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@idPreparacion IS NOT NULL AND @idPreparacion > 0)
    BEGIN
        UPDATE core.Preparacion
        SET estado = @estado,
            fechaEmplatado = CASE WHEN @estado = 'Emplatado' THEN SYSDATETIME() ELSE fechaEmplatado END,
            fechaAviso = CASE WHEN @estado = 'Avisado' THEN SYSDATETIME() ELSE fechaAviso END
        WHERE idPreparacion = @idPreparacion;

        SELECT @idPreparacion AS idPreparacion;
    END
    ELSE
    BEGIN
        INSERT INTO core.Preparacion (idPedido, idChef, idUsuario, fechaVerificacion, fechaInicio, estado)
        VALUES (@idPedido, @idChef, @idUsuario, SYSDATETIME(), SYSDATETIME(), 'EnPreparacion');
        SELECT CAST(SCOPE_IDENTITY() AS INT) AS idPreparacion;
    END
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Preparacion_DescontarInsumoCocina
    @idInsumo INT,
    @cantidad DECIMAL(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    IF @cantidad <= 0
        THROW 50002, N'La cantidad a descontar debe ser mayor a 0.', 1;

    DECLARE @stockCocina DECIMAL(12,3), @nombre NVARCHAR(100);
    SELECT @stockCocina = stockCocina, @nombre = nombre
    FROM mant.Insumo
    WHERE idInsumo = @idInsumo;

    IF @nombre IS NULL
        THROW 50001, N'El insumo no existe.', 1;
    IF @stockCocina < @cantidad
        THROW 50003, N'Stock insuficiente en cocina para uno de los insumos seleccionados.', 1;

    UPDATE mant.Insumo
    SET stockCocina = stockCocina - @cantidad
    WHERE idInsumo = @idInsumo;
END;
GO

/* ---------- CORE 5: OrdenCompra y DetalleOrdenCompra ---------- */
CREATE OR ALTER PROCEDURE core.usp_OrdenCompra_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT oc.idOrdenCompra, oc.fecha, oc.fechaEstimadaEntrega,
           oc.idProveedor, p.razonSocial AS proveedor, oc.idUsuario, oc.total, oc.estado
    FROM core.OrdenCompra oc
    INNER JOIN mant.Proveedor p ON p.idProveedor = oc.idProveedor
    ORDER BY oc.idOrdenCompra DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_OrdenCompra_Registrar
    @fechaEstimadaEntrega DATE = NULL,
    @idProveedor INT,
    @idUsuario INT,
    @total DECIMAL(12,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.OrdenCompra (fechaEstimadaEntrega, idProveedor, idUsuario, total)
    VALUES (@fechaEstimadaEntrega, @idProveedor, @idUsuario, @total);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idOrdenCompra;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleOrdenCompra_Listar
    @idOrdenCompra INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetalleOrdenCompra, d.idOrdenCompra, d.idInsumo, i.nombre AS insumo,
           d.cantidad, d.precioUnitario, d.cantidadRecibida, d.importe
    FROM core.DetalleOrdenCompra d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idOrdenCompra = @idOrdenCompra;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleOrdenCompra_Registrar
    @idOrdenCompra INT,
    @idInsumo INT,
    @cantidad DECIMAL(12,3),
    @precioUnitario DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetalleOrdenCompra (idOrdenCompra, idInsumo, cantidad, precioUnitario)
    VALUES (@idOrdenCompra, @idInsumo, @cantidad, @precioUnitario);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetalleOrdenCompra;
END;
GO

/* ---------- CORE 6: IngresoInsumos, DetalleIngreso e Incidencia ---------- */
CREATE OR ALTER PROCEDURE core.usp_IngresoInsumos_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ing.idIngreso, ing.fecha, ing.idOrdenCompra, p.razonSocial AS proveedor,
           ing.tipoDocumento, ing.numeroDocumento, ing.estado
    FROM core.IngresoInsumos ing
    INNER JOIN core.OrdenCompra oc ON oc.idOrdenCompra = ing.idOrdenCompra
    INNER JOIN mant.Proveedor p ON p.idProveedor = oc.idProveedor
    ORDER BY ing.idIngreso DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_IngresoInsumos_Registrar
    @idOrdenCompra INT,
    @idUsuario INT,
    @tipoDocumento VARCHAR(10),
    @numeroDocumento VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.IngresoInsumos (idOrdenCompra, idUsuario, tipoDocumento, numeroDocumento)
    VALUES (@idOrdenCompra, @idUsuario, @tipoDocumento, @numeroDocumento);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idIngreso;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleIngreso_Listar
    @idIngreso INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetalleIngreso, d.idIngreso, d.idInsumo, i.nombre AS insumo,
           d.cantidadRecibida, d.peso, d.resultado
    FROM core.DetalleIngreso d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idIngreso = @idIngreso;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleIngreso_Registrar
    @idIngreso INT,
    @idInsumo INT,
    @cantidadRecibida DECIMAL(12,3),
    @peso DECIMAL(10,3) = NULL,
    @resultado VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetalleIngreso (idIngreso, idInsumo, cantidadRecibida, peso, resultado)
    VALUES (@idIngreso, @idInsumo, @cantidadRecibida, @peso, @resultado);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetalleIngreso;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Incidencia_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT inc.idIncidencia, inc.idIngreso, inc.idInsumo, i.nombre AS insumo,
           inc.cantidad, inc.motivo, inc.fecha
    FROM core.Incidencia inc
    INNER JOIN mant.Insumo i ON i.idInsumo = inc.idInsumo
    ORDER BY inc.idIncidencia DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_Incidencia_Registrar
    @idIngreso INT,
    @idInsumo INT,
    @cantidad DECIMAL(12,3),
    @motivo VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.Incidencia (idIngreso, idInsumo, cantidad, motivo)
    VALUES (@idIngreso, @idInsumo, @cantidad, @motivo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idIncidencia;
END;
GO

/* ---------- CORE 7: PedidoInsumos y DetallePedidoInsumos ---------- */
CREATE OR ALTER PROCEDURE core.usp_PedidoInsumos_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.idPedidoInsumos, p.fecha, p.idUsuario, u.usuario, p.idOrdenCompra, p.estado
    FROM core.PedidoInsumos p
    INNER JOIN mant.Usuario u ON u.idUsuario = p.idUsuario
    ORDER BY p.idPedidoInsumos DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_PedidoInsumos_Registrar
    @idUsuario INT,
    @idOrdenCompra INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.PedidoInsumos (idUsuario, idOrdenCompra)
    VALUES (@idUsuario, @idOrdenCompra);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idPedidoInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetallePedidoInsumos_Listar
    @idPedidoInsumos INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetallePedidoInsumos, d.idPedidoInsumos, d.idInsumo, i.nombre AS insumo,
           d.cantidadSolicitada
    FROM core.DetallePedidoInsumos d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idPedidoInsumos = @idPedidoInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetallePedidoInsumos_Registrar
    @idPedidoInsumos INT,
    @idInsumo INT,
    @cantidadSolicitada DECIMAL(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetallePedidoInsumos (idPedidoInsumos, idInsumo, cantidadSolicitada)
    VALUES (@idPedidoInsumos, @idInsumo, @cantidadSolicitada);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetallePedidoInsumos;
END;
GO

/* ---------- CORE 8: SalidaInsumos y DetalleSalida ---------- */
CREATE OR ALTER PROCEDURE core.usp_SalidaInsumos_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.idSalidaInsumos, s.idPedidoInsumos, s.fecha, s.idUsuario, u.usuario
    FROM core.SalidaInsumos s
    INNER JOIN mant.Usuario u ON u.idUsuario = s.idUsuario
    ORDER BY s.idSalidaInsumos DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_SalidaInsumos_Registrar
    @idPedidoInsumos INT,
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.SalidaInsumos (idPedidoInsumos, idUsuario)
    VALUES (@idPedidoInsumos, @idUsuario);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idSalidaInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleSalida_Listar
    @idSalidaInsumos INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetalleSalida, d.idSalidaInsumos, d.idInsumo, i.nombre AS insumo,
           d.cantidadEntregada
    FROM core.DetalleSalida d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idSalidaInsumos = @idSalidaInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleSalida_Registrar
    @idSalidaInsumos INT,
    @idInsumo INT,
    @cantidadEntregada DECIMAL(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetalleSalida (idSalidaInsumos, idInsumo, cantidadEntregada)
    VALUES (@idSalidaInsumos, @idInsumo, @cantidadEntregada);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetalleSalida;
END;
GO

/* ---------- CORE 9: NotaInsumos y DetalleNotaInsumos ---------- */
CREATE OR ALTER PROCEDURE core.usp_NotaInsumos_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT n.idNotaInsumos, n.idPedidoInsumos, n.fecha, n.idUsuario, u.usuario, n.estado
    FROM core.NotaInsumos n
    INNER JOIN mant.Usuario u ON u.idUsuario = n.idUsuario
    ORDER BY n.idNotaInsumos DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_NotaInsumos_Registrar
    @idPedidoInsumos INT,
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.NotaInsumos (idPedidoInsumos, idUsuario)
    VALUES (@idPedidoInsumos, @idUsuario);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idNotaInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleNotaInsumos_Listar
    @idNotaInsumos INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetalleNota, d.idNotaInsumos, d.idInsumo, i.nombre AS insumo,
           d.cantidadRecibida
    FROM core.DetalleNotaInsumos d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idNotaInsumos = @idNotaInsumos;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleNotaInsumos_Registrar
    @idNotaInsumos INT,
    @idInsumo INT,
    @cantidadRecibida DECIMAL(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetalleNotaInsumos (idNotaInsumos, idInsumo, cantidadRecibida)
    VALUES (@idNotaInsumos, @idInsumo, @cantidadRecibida);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetalleNota;
END;
GO

/* ---------- CORE 10: InventarioFisico, DetalleInventario y ReporteDiferencias ---------- */
CREATE OR ALTER PROCEDURE core.usp_InventarioFisico_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT inv.idInventarioFisico, inv.fechaProgramada, inv.fechaRealizacion,
           inv.idUsuario, u.usuario, inv.estado
    FROM core.InventarioFisico inv
    INNER JOIN mant.Usuario u ON u.idUsuario = inv.idUsuario
    ORDER BY inv.idInventarioFisico DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_InventarioFisico_Registrar
    @fechaProgramada DATE,
    @idUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.InventarioFisico (fechaProgramada, idUsuario)
    VALUES (@fechaProgramada, @idUsuario);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idInventarioFisico;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleInventario_Listar
    @idInventarioFisico INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.idDetalleInventario, d.idInventarioFisico, d.idInsumo, i.nombre AS insumo,
           d.stockRegistrado, d.stockContado, d.diferencia, d.causa
    FROM core.DetalleInventario d
    INNER JOIN mant.Insumo i ON i.idInsumo = d.idInsumo
    WHERE d.idInventarioFisico = @idInventarioFisico;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_DetalleInventario_Registrar
    @idInventarioFisico INT,
    @idInsumo INT,
    @stockRegistrado DECIMAL(12,3),
    @stockContado DECIMAL(12,3),
    @causa NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.DetalleInventario (idInventarioFisico, idInsumo, stockRegistrado, stockContado, causa)
    VALUES (@idInventarioFisico, @idInsumo, @stockRegistrado, @stockContado, @causa);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idDetalleInventario;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_ReporteDiferencias_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idReporteDiferencias, idInventarioFisico, fecha, idUsuario,
           idUsuarioAdministrador, fechaRevision, decision, observacion
    FROM core.ReporteDiferencias
    ORDER BY idReporteDiferencias DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_ReporteDiferencias_Registrar
    @idInventarioFisico INT,
    @idUsuario INT,
    @observacion NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.ReporteDiferencias (idInventarioFisico, idUsuario, observacion)
    VALUES (@idInventarioFisico, @idUsuario, @observacion);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idReporteDiferencias;
END;
GO

/* ---------- CORE 11: AjusteInventario ---------- */
CREATE OR ALTER PROCEDURE core.usp_AjusteInventario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.idAjusteInventario, a.idReporteDiferencias, a.idInsumo, i.nombre AS insumo,
           a.cantidad, a.motivo, a.idUsuario, a.idUsuarioAutoriza, a.fecha, a.estado
    FROM core.AjusteInventario a
    INNER JOIN mant.Insumo i ON i.idInsumo = a.idInsumo
    ORDER BY a.idAjusteInventario DESC;
END;
GO

CREATE OR ALTER PROCEDURE core.usp_AjusteInventario_Registrar
    @idReporteDiferencias INT,
    @idInsumo INT,
    @cantidad DECIMAL(12,3),
    @motivo NVARCHAR(200),
    @idUsuario INT,
    @idUsuarioAutoriza INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO core.AjusteInventario (idReporteDiferencias, idInsumo, cantidad, motivo, idUsuario, idUsuarioAutoriza)
    VALUES (@idReporteDiferencias, @idInsumo, @cantidad, @motivo, @idUsuario, @idUsuarioAutoriza);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS idAjusteInventario;
END;
GO

/* =====================================================================
   6. DATOS BASE INICIALES (MESAS Y CLIENTES)
   ===================================================================== */

INSERT INTO mant.Mesa (numero, capacidad, ubicacion) VALUES
(1, 2, N'Salón 1'), (2, 2, N'Salón 1'), (3, 2, N'Salón 1'), (4, 4, N'Salón 1'), (5, 4, N'Salón 1'),
(6, 4, N'Salón 1'), (7, 4, N'Salón 1'), (8, 6, N'Salón 1'), (9, 6, N'Salón 1'), (10, 8, N'Salón 1'),
(11, 2, N'Salón 2'), (12, 2, N'Salón 2'), (13, 2, N'Salón 2'), (14, 4, N'Salón 2'), (15, 4, N'Salón 2'),
(16, 4, N'Salón 2'), (17, 4, N'Salón 2'), (18, 6, N'Salón 2'), (19, 6, N'Salón 2'), (20, 8, N'Salón 2');
GO

INSERT INTO mant.Cliente (documentoIdentidad, nombres, telefono) VALUES
('72845196', N'Carlos Alberto Pérez Quispe', '987654321'),
('45123987', N'Ana María Torres Villanueva', '956321478'),
('70981234', N'Luis Fernando Gómez Castillo', '945812367'),
('48267351', N'Abigail Estefania Gonzalez Chau', '912345678'),
('73456218', N'Jorge Luis Mendoza Paredes', '968741235');
GO

USE LaESTAMPIDA;
GO

/* 1. CATEGORÍAS DE PRODUCTO */
INSERT INTO mant.CategoriaProducto (nombre) VALUES
(N'Para Compartir'),
(N'Chorizos Signature'),
(N'Hamburguesa Premium'),
(N'Desde Nuestra Cocina'),
(N'Carnes Nacionales'),
(N'Carnes Importadas'),
(N'Cortes Argentinos'),
(N'Wagyu Argentino');
GO

/* 2. PRODUCTOS (Carta real de La Estampida) */
INSERT INTO mant.Producto (codigo, nombre, precio, idCategoriaProducto) VALUES
-- Para Compartir
('PAR-001', N'Humita Cremosa', 25.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-002', N'Ensalada Doña Tita', 33.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-003', N'Ensalada La Estampida', 25.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-004', N'Mac and Cheese', 39.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-005', N'Yuca Rellena (5 unid.)', 30.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-006', N'Hongos a la Parrilla', 35.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
('PAR-007', N'Anticuchos de Carretilla (2 unid.)', 28.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir')),
-- Chorizos Signature
('CHO-001', N'Chorizo Artesanal (2 unid.)', 22.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Chorizos Signature')),
('CHO-002', N'Chistorra Ahumada', 30.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Chorizos Signature')),
('CHO-003', N'Chorizos con Pasas y Pecanas', 25.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Chorizos Signature')),
-- Hamburguesa Premium
('HAM-001', N'Hamburguesa Especial Queso y Tocino', 32.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Hamburguesa Premium')),
('HAM-002', N'La Doble Toro', 40.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Hamburguesa Premium')),
-- Desde Nuestra Cocina
('COC-001', N'Rigatoni Rabioso', 58.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Desde Nuestra Cocina')),
('COC-002', N'Spaguetti a la Crema', 55.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Desde Nuestra Cocina')),
('COC-003', N'Lasagna de Ragu', 55.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Desde Nuestra Cocina')),
('COC-004', N'Lomo Saltado', 58.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Desde Nuestra Cocina')),
-- Carnes Nacionales
('NAC-001', N'Cuadril Nacional 400g', 75.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-002', N'Picaña Nacional 400g', 95.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-003', N'T-Bone 600g', 120.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-004', N'Cowboy 15 días 600g', 135.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-005', N'Asado de Tira Emperador 600g', 115.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-006', N'Tomahawk 1kg Aprox', 290.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-007', N'Lomo Fino Nacional 400g', 95.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-008', N'Flat Iron Nacional 400g', 110.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-009', N'Entraña Fina Nacional 400g', 150.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-010', N'Bife Angosto 15 días 400g', 99.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-011', N'Bife Angosto 21 días 400g', 130.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-012', N'Bife Ancho 15 días 400g', 99.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-013', N'Bife Ancho 21 días 400g', 130.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-014', N'Cowboy 21 días 600g', 165.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
('NAC-015', N'Tomahawk 21 días 1kg Aprox', 320.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales')),
-- Carnes Importadas
('IMP-001', N'Picaña Importada 400g', 135.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Importadas')),
('IMP-002', N'Bife Ancho Importado 400g', 155.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Importadas')),
('IMP-003', N'Bife Angosto Importado 400g', 155.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Importadas')),
('IMP-004', N'Entraña Fina Importada 500g', 205.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Importadas')),
-- Cortes Argentinos
('ARG-001', N'Bife Ancho Argentino 400g', 135.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos')),
('ARG-002', N'Lomo Fino Argentino 400g', 140.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos')),
('ARG-003', N'Bife Angosto Argentino 400g', 130.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos')),
('ARG-004', N'Picaña Argentina 400g', 120.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos')),
('ARG-005', N'Cuadril Argentino 400g', 100.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos')),
-- Wagyu Argentino
('WAG-001', N'Lomo Fino Wagyu', 240.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-002', N'Bife Ancho Wagyu', 300.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-003', N'Bife Angosto Wagyu', 240.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-004', N'Corazón de Cuadril Wagyu', 175.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-005', N'Tapa de Bife Ancho Wagyu', 175.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-006', N'Denver Wagyu', 175.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-007', N'Flat Iron Wagyu', 189.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-008', N'Asado de Tira Wagyu', 175.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino')),
('WAG-009', N'Vacío Wagyu', 175.00, (SELECT idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino'));
GO

/* 3. CATEGORÍAS DE INSUMO */
INSERT INTO mant.CategoriaInsumo (nombre) VALUES
(N'Carnes y Cortes'),
(N'Embutidos'),
(N'Verduras y Tubérculos'),
(N'Lácteos y Quesos'),
(N'Pastas y Granos'),
(N'Condimentos y Salsas');
GO

/* 4. INSUMOS (Con stock en Almacén y Cocina listos para operar) */
INSERT INTO mant.Insumo (codigo, nombre, unidadMedida, idCategoriaInsumo, stockAlmacen, stockCocina, stockMinimo) VALUES
('INS-001', N'Lomo Fino de Res', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 25.00, 10.00, 5.00),
('INS-002', N'Bife Ancho', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 30.00, 12.00, 6.00),
('INS-003', N'Bife Angosto', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 30.00, 12.00, 6.00),
('INS-004', N'Picaña', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 20.00, 8.00, 5.00),
('INS-005', N'Corazón de Res', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 15.00, 6.00, 3.00),
('INS-006', N'Carne Molida Premium', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carnes y Cortes'), 20.00, 8.00, 4.00),
('INS-007', N'Chorizo Artesanal', 'UND', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Embutidos'), 60.00, 24.00, 15.00),
('INS-008', N'Chistorra Ahumada', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Embutidos'), 12.00, 5.00, 3.00),
('INS-009', N'Tocino Ahumado', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Embutidos'), 10.00, 4.00, 2.00),
('INS-010', N'Papa Amarilla / San Ignacio', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Verduras y Tubérculos'), 50.00, 20.00, 10.00),
('INS-011', N'Yuca Amarilla', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Verduras y Tubérculos'), 30.00, 12.00, 8.00),
('INS-012', N'Choclo Tierno', 'UND', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Verduras y Tubérculos'), 40.00, 15.00, 10.00),
('INS-013', N'Mix de Lechugas y Tomate Cherry', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Verduras y Tubérculos'), 15.00, 6.00, 4.00),
('INS-014', N'Queso Cheddar / Gruyere / Mozzarella', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Lácteos y Quesos'), 18.00, 8.00, 4.00),
('INS-015', N'Pasta Rigatoni / Spaguetti', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Pastas y Granos'), 20.00, 8.00, 5.00),
('INS-016', N'Ají Panca / Ají Mochero', 'KG', (SELECT idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Condimentos y Salsas'), 8.00, 4.00, 2.00);
GO

/* 5. EMPLEADOS Y USUARIOS */
INSERT INTO mant.Empleado (dni, nombres, cargo, turno, telefono, correo) VALUES
('71234561', N'Marco Antonio Salazar Ruiz', 'JefeCocina', 'Tarde', '949111221', 'msalazar@laestampida.pe'),
('71234562', N'Ricardo José Paredes Luna', 'Chef', 'Tarde', '949111222', 'rparedes@laestampida.pe'),
('71234563', N'Valeria Sofía Chávez Mora', 'Mesero', 'Tarde', '949111223', 'vchavez@laestampida.pe'),
('71234564', N'Diego Armando Ríos Vera', 'JefeAlmacen', 'Manana', '949111224', 'drios@laestampida.pe'),
('71234565', N'Camila Andrea Vega Ortiz', 'Administrador', 'Manana', '949111225', 'cvega@laestampida.pe');
GO

INSERT INTO mant.Usuario (idEmpleado, usuario, claveHash, rol) VALUES
((SELECT idEmpleado FROM mant.Empleado WHERE dni = '71234561'), 'jcocina', '1234', 'JefeCocina'),
((SELECT idEmpleado FROM mant.Empleado WHERE dni = '71234563'), 'mesero1', '1234', 'Mesero'),
((SELECT idEmpleado FROM mant.Empleado WHERE dni = '71234564'), 'jalmacen', '1234', 'JefeAlmacen'),
((SELECT idEmpleado FROM mant.Empleado WHERE dni = '71234565'), 'admin', '1234', 'Administrador');
GO

/* 6. PROVEEDORES */
INSERT INTO mant.Proveedor (ruc, razonSocial, telefono, correo, direccion) VALUES
('20601234561', N'Frigorífico Carnes del Norte S.A.C.', '944112233', 'ventas@carnesdelnorte.pe', N'Av. América Sur 1420 - Trujillo'),
('20609876542', N'Importadora Barcos & Sons Perú S.A.C.', '944556677', 'pedidos@barcosandsons.pe', N'Av. El Golf 850 - Víctor Larco'),
('20554433221', N'Agroindustrias Valle Trujillo S.R.L.', '944889900', 'contacto@valletrujillo.pe', N'Carretera Industrial Km 4 - Trujillo');
GO
