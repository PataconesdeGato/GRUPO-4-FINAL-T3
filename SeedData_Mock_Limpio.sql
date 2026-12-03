/* =====================================================================
   DATOS MOCK LIMPIOS PARA "LA ESTAMPIDA PARRILLADAS"
   Ejecutar después de crear la base de datos y procedimientos.
   ===================================================================== */
USE LaEstampida;
GO
SET NOCOUNT ON;

-- 1. Mesas (20: Salón 1 y Salón 2)
IF NOT EXISTS (SELECT 1 FROM mant.Mesa WHERE numero = 1)
    INSERT INTO mant.Mesa (numero, capacidad, ubicacion) VALUES
    (1,  2, N'Salón 1'), (2,  2, N'Salón 1'), (3,  2, N'Salón 1'),
    (4,  4, N'Salón 1'), (5,  4, N'Salón 1'), (6,  4, N'Salón 1'), (7, 4, N'Salón 1'),
    (8,  6, N'Salón 1'), (9,  6, N'Salón 1'), (10, 8, N'Salón 1'),
    (11, 2, N'Salón 2'), (12, 2, N'Salón 2'), (13, 2, N'Salón 2'),
    (14, 4, N'Salón 2'), (15, 4, N'Salón 2'), (16, 4, N'Salón 2'), (17, 4, N'Salón 2'),
    (18, 6, N'Salón 2'), (19, 6, N'Salón 2'), (20, 8, N'Salón 2');

-- 2. Clientes (5)
IF NOT EXISTS (SELECT 1 FROM mant.Cliente WHERE documentoIdentidad = '72845196')
    INSERT INTO mant.Cliente (documentoIdentidad, nombres, telefono) VALUES
    ('72845196', N'Carlos Alberto Pérez Quispe',      '987654321'),
    ('45123987', N'Ana María Torres Villanueva',      '956321478'),
    ('70981234', N'Luis Fernando Gómez Castillo',     '945812367'),
    ('48267351', N'Abigail Estefania Gonzalez Chau',  '912345678'),
    ('73456218', N'Jorge Luis Mendoza Paredes',       '968741235');

-- 3. Reservas de ejemplo de hoy (usando el SP core.usp_Reserva_Registrar)
IF NOT EXISTS (SELECT 1 FROM core.Reserva)
BEGIN
    DECLARE @c1 INT = (SELECT TOP 1 idCliente FROM mant.Cliente WHERE documentoIdentidad = '72845196');
    DECLARE @c2 INT = (SELECT TOP 1 idCliente FROM mant.Cliente WHERE documentoIdentidad = '45123987');
    DECLARE @m2 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 2);
    DECLARE @m4 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 4);
    DECLARE @m5 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 5);

    DECLARE @hoy DATETIME2(0) = CAST(DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) AS DATETIME2(0));
    DECLARE @ini1 DATETIME2(0) = DATEADD(HOUR, 13, @hoy);
    DECLARE @fin1 DATETIME2(0) = DATEADD(HOUR, 15, @hoy);
    DECLARE @ini2 DATETIME2(0) = DATEADD(HOUR, 19, @hoy);
    DECLARE @fin2 DATETIME2(0) = DATEADD(HOUR, 21, @hoy);
    DECLARE @ids2 VARCHAR(200) = CAST(@m4 AS VARCHAR(10)) + ',' + CAST(@m5 AS VARCHAR(10));
    DECLARE @ids1 VARCHAR(200) = CAST(@m2 AS VARCHAR(10));

    EXEC core.usp_Reserva_Registrar @c1, 2, @ini1, @fin1, @ids1;
    EXEC core.usp_Reserva_Registrar @c2, 6, @ini2, @fin2, @ids2;
END
GO
