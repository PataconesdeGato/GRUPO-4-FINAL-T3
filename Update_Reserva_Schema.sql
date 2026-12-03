USE LaEstampida;
GO
SET NOCOUNT ON;

-- Quitar FK de Pedido hacia Reserva temporalmente para recrear core.Reserva con el nuevo esquema
IF OBJECT_ID('core.FK_Pedido_Reserva', 'F') IS NOT NULL
    ALTER TABLE core.Pedido DROP CONSTRAINT FK_Pedido_Reserva;

UPDATE core.Pedido SET idReserva = NULL WHERE idReserva IS NOT NULL;

IF OBJECT_ID('core.ReservaMesa', 'U') IS NOT NULL
    DROP TABLE core.ReservaMesa;

IF OBJECT_ID('core.Reserva', 'U') IS NOT NULL
    DROP TABLE core.Reserva;
GO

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

ALTER TABLE core.Pedido WITH CHECK ADD CONSTRAINT FK_Pedido_Reserva FOREIGN KEY(idReserva) REFERENCES core.Reserva(idReserva);

CREATE INDEX IX_Reserva_Rango    ON core.Reserva (fechaHoraInicio, fechaHoraFin) INCLUDE (estado, idCliente, numeroComensales);
CREATE INDEX IX_ReservaMesa_Mesa ON core.ReservaMesa (idMesa) INCLUDE (esPrincipal);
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

CREATE OR ALTER PROCEDURE core.usp_Reserva_EstadoMesasHoy
    @fechaHoy DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @fechaHoy = ISNULL(@fechaHoy, CAST(SYSDATETIME() AS DATE));

    SELECT
        m.idMesa,
        m.numero,
        m.capacidad,
        m.ubicacion,
        m.estado,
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
        r.idReserva,
        r.codigoVale,
        c.documentoIdentidad,
        c.nombres AS cliente,
        r.numeroComensales,
        CONVERT(VARCHAR(5), r.fechaHoraInicio, 108) + ' - ' + CONVERT(VARCHAR(5), r.fechaHoraFin, 108) AS horario,
        r.fechaHoraInicio,
        r.fechaHoraFin,
        r.estado,
        rm.esPrincipal,
        (
            SELECT COUNT(1)
            FROM core.ReservaMesa rm2
            WHERE rm2.idReserva = r.idReserva
        ) AS totalMesasFusionadas,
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
