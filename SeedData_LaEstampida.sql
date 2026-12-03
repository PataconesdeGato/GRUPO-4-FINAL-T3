USE LaEstampida;
GO
SET NOCOUNT ON;

-- Limpiar datos previos de prueba para recargar con codificación UTF-8 limpia y carta real
DELETE FROM core.AjusteInventario;
DELETE FROM core.ReporteDiferencias;
DELETE FROM core.DetalleInventario;
DELETE FROM core.InventarioFisico;
DELETE FROM core.DetalleNotaInsumos;
DELETE FROM core.NotaInsumos;
DELETE FROM core.DetalleSalida;
DELETE FROM core.SalidaInsumos;
DELETE FROM core.DetallePedidoInsumos;
DELETE FROM core.PedidoInsumos;
DELETE FROM core.Incidencia;
DELETE FROM core.DetalleIngreso;
DELETE FROM core.IngresoInsumos;
DELETE FROM core.DetalleOrdenCompra;
DELETE FROM core.OrdenCompra;
DELETE FROM core.Preparacion;
DELETE FROM core.PrePreparaciones;
DELETE FROM core.DetallePedido;
DELETE FROM core.Pedido;
DELETE FROM core.Reserva;

DELETE FROM mant.RecetaDetalle;
DELETE FROM mant.Receta;
DELETE FROM mant.Producto;
DELETE FROM mant.CategoriaProducto;
DELETE FROM mant.Insumo;
DELETE FROM mant.CategoriaInsumo;
DELETE FROM mant.Proveedor;
DELETE FROM mant.Mesa;
DELETE FROM mant.Cliente;
DELETE FROM mant.Usuario;
DELETE FROM mant.Empleado;
GO

-- 1. Empleados y Usuarios
INSERT INTO mant.Empleado (dni, nombres, cargo, turno, telefono, correo, estado) VALUES
('71234561', N'Carlos Mendoza Ríos', 'Administrador', 'Manana', '944111222', 'cmendoza@laestampida.pe', 1),
('71234562', N'Lucía Huamán Paredes', 'Mesero', 'Tarde', '944111223', 'lhuaman@laestampida.pe', 1),
('71234563', N'Jorge Medina Flores', 'JefeAlmacen', 'Manana', '944111224', 'jmedina@laestampida.pe', 1),
('71234564', N'Marco Antonio Quispe', 'JefeCocina', 'Tarde', '944111225', 'mquispe@laestampida.pe', 1),
('71234565', N'Diego Saldarriaga León', 'Chef', 'Tarde', '944111226', 'dsaldarriaga@laestampida.pe', 1),
('71234566', N'Valeria Castro Núñez', 'Recepcionista', 'Tarde', '944111227', 'vcastro@laestampida.pe', 1);

DECLARE @idAdmin INT = (SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE dni = '71234561');
DECLARE @idMesero INT = (SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE dni = '71234562');
DECLARE @idAlmacen INT = (SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE dni = '71234563');
DECLARE @idCocina INT = (SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE dni = '71234564');
DECLARE @idRecep INT = (SELECT TOP 1 idEmpleado FROM mant.Empleado WHERE dni = '71234566');

INSERT INTO mant.Usuario (idEmpleado, usuario, claveHash, rol, estado) VALUES
(@idAdmin, 'admin', '123456', 'Administrador', 1),
(@idMesero, 'lhuaman', '123456', 'Mesero', 1),
(@idAlmacen, 'jmedina', '123456', 'JefeAlmacen', 1),
(@idCocina, 'mquispe', '123456', 'JefeCocina', 1),
(@idRecep, 'vcastro', '123456', 'Recepcionista', 1);

-- 2. Clientes
INSERT INTO mant.Cliente (documentoIdentidad, nombres, telefono, estado) VALUES
('45128974', N'Ana Torres Vargas', '987654321', 1),
('41236589', N'Luis Alberto Paredes', '987112233', 1),
('72548963', N'Sofía Ramírez Delgado', '944556677', 1),
('18192034', N'Pedro Pablo Chávez', '949887766', 1),
('70451298', N'Camila Gutiérrez Rojas', '948123456', 1);

-- 3. Mesas
INSERT INTO mant.Mesa (numero, capacidad, ubicacion, estado) VALUES
(1, 2, N'Ventana', 1),
(2, 4, N'Salón Principal', 1),
(3, 4, N'Salón Principal', 1),
(4, 6, N'Terraza', 1),
(5, 2, N'Barra', 1),
(6, 4, N'Terraza', 1),
(7, 8, N'Salón VIP', 1);

-- 4. Proveedores
INSERT INTO mant.Proveedor (ruc, razonSocial, telefono, correo, direccion, estado) VALUES
('20481234567', N'Carnes Premium del Norte S.A.C.', '044251478', 'ventas@carnesnorte.pe', N'Av. América Sur 1240, Trujillo', 1),
('20519876543', N'Distribuidora La Libertad E.I.R.L.', '044289631', 'pedidos@lalibertad.pe', N'Av. Mansiche 850, Trujillo', 1),
('20601122334', N'Agrícola & Verduras Mochica S.A.', '944778899', 'contacto@mochica.pe', N'Carretera Industrial Km 4, Trujillo', 1),
('20554433221', N'Embutidos & Parrilla Trujillo S.A.C.', '044223344', 'ventas@embutidostrujillo.pe', N'Jr. Pizarro 412, Trujillo', 1);

-- 5. Categorías de Insumos e Insumos
INSERT INTO mant.CategoriaInsumo (nombre, estado) VALUES
(N'Cortes Nacionales e Importados', 1),
(N'Cortes Wagyu y Argentinos', 1),
(N'Embutidos y Hamburguesas', 1),
(N'Pastas, Lácteos y Quesos', 1),
(N'Verduras, Tubérculos y Otros', 1),
(N'Carbón y Leña', 1);

DECLARE @ciCortes INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Cortes Nacionales e Importados');
DECLARE @ciWagyu INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Cortes Wagyu y Argentinos');
DECLARE @ciEmb INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Embutidos y Hamburguesas');
DECLARE @ciPast INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Pastas, Lácteos y Quesos');
DECLARE @ciVerd INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Verduras, Tubérculos y Otros');
DECLARE @ciCarb INT = (SELECT TOP 1 idCategoriaInsumo FROM mant.CategoriaInsumo WHERE nombre = N'Carbón y Leña');

INSERT INTO mant.Insumo (codigo, nombre, unidadMedida, idCategoriaInsumo, stockAlmacen, stockCocina, stockMinimo, estado) VALUES
('INS-001', N'Bife Angosto Madurado', 'kg', @ciCortes, 8.000, 4.000, 12.000, 1),     -- Bajo mínimo
('INS-002', N'Bife Ancho Madurado', 'kg', @ciCortes, 15.000, 5.000, 10.000, 1),
('INS-003', N'Picaña Signature', 'kg', @ciCortes, 6.000, 3.000, 10.000, 1),          -- Bajo mínimo
('INS-004', N'Cuadril Nacional', 'kg', @ciCortes, 14.000, 4.000, 8.000, 1),
('INS-005', N'T-Bone Nacional', 'kg', @ciCortes, 12.000, 3.000, 8.000, 1),
('INS-006', N'Tomahawk Madurado', 'kg', @ciCortes, 9.000, 2.000, 6.000, 1),
('INS-007', N'Entraña Fina', 'kg', @ciCortes, 7.500, 2.500, 8.000, 1),               -- Bajo mínimo
('INS-008', N'Lomo Fino Nacional', 'kg', @ciCortes, 16.000, 5.000, 10.000, 1),
('INS-009', N'Wagyu Bife Angosto', 'kg', @ciWagyu, 5.000, 2.000, 4.000, 1),
('INS-010', N'Wagyu Flat Iron', 'kg', @ciWagyu, 4.500, 1.500, 4.000, 1),
('INS-011', N'Chorizo Artesanal de Cerdo', 'und', @ciEmb, 40.000, 15.000, 20.000, 1),
('INS-012', N'Chistorra Ahumada Vasca', 'kg', @ciEmb, 10.000, 4.000, 6.000, 1),
('INS-013', N'Carne Hamburguesa Premium', 'und', @ciEmb, 35.000, 12.000, 20.000, 1),
('INS-014', N'Corazón de Res Anticuchero', 'kg', @ciEmb, 12.000, 4.000, 8.000, 1),
('INS-015', N'Queso Mantecoso y Andino', 'kg', @ciPast, 10.000, 3.500, 6.000, 1),
('INS-016', N'Pasta Rigatoni / Spaguetti', 'kg', @ciPast, 14.000, 5.000, 8.000, 1),
('INS-017', N'Yuca Amarilla de Otuzco', 'kg', @ciVerd, 18.000, 6.000, 10.000, 1),
('INS-018', N'Papa Legítima San Ignacio', 'kg', @ciVerd, 8.000, 5.000, 15.000, 1),   -- Bajo mínimo
('INS-019', N'Mix Lechugas y Tomate Cherry', 'kg', @ciVerd, 10.000, 4.000, 6.000, 1),
('INS-020', N'Carbón de Algarrobo', 'kg', @ciCarb, 15.000, 10.000, 25.000, 1);       -- Bajo mínimo

-- 6. Categorías de Productos y Carta Real "LA ESTAMPIDA PARRILLADAS"
INSERT INTO mant.CategoriaProducto (nombre, estado) VALUES
(N'Para Compartir', 1),
(N'Chorizos Signature', 1),
(N'Hamburguesa Premium', 1),
(N'Desde Nuestra Cocina', 1),
(N'Carnes Nacionales', 1),
(N'Carnes Importadas', 1),
(N'Cortes Argentinos', 1),
(N'Wagyu Argentino', 1);

DECLARE @cpComp INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Para Compartir');
DECLARE @cpChor INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Chorizos Signature');
DECLARE @cpHamb INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Hamburguesa Premium');
DECLARE @cpCoci INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Desde Nuestra Cocina');
DECLARE @cpNac INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Nacionales');
DECLARE @cpImp INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Carnes Importadas');
DECLARE @cpArg INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Cortes Argentinos');
DECLARE @cpWag INT = (SELECT TOP 1 idCategoriaProducto FROM mant.CategoriaProducto WHERE nombre = N'Wagyu Argentino');

INSERT INTO mant.Producto (codigo, nombre, precio, idCategoriaProducto, estado) VALUES
-- Para Compartir
('CMP-001', N'Humita Cremosa', 25.00, @cpComp, 1),
('CMP-002', N'Ensalada "La Estampida"', 25.00, @cpComp, 1),
('CMP-003', N'Yuca rellena', 30.00, @cpComp, 1),
('CMP-004', N'Hongos a la parrilla', 28.00, @cpComp, 1),
('CMP-005', N'Ensalada "Doña Tita"', 33.00, @cpComp, 1),
('CMP-006', N'Mac and Cheese', 39.00, @cpComp, 1),
('CMP-007', N'Anticuchos de Carretilla (2 unid.)', 35.00, @cpComp, 1),
-- Chorizos Signature
('CHR-001', N'Chorizo Artesanal (2 unid.)', 22.00, @cpChor, 1),
('CHR-002', N'Chistorra Ahumada', 25.00, @cpChor, 1),
('CHR-003', N'Chorizos con Pasas y Pecanas', 30.00, @cpChor, 1),
-- Hamburguesa Premium
('HMB-001', N'Hamburguesa Especial', 32.00, @cpHamb, 1),
('HMB-002', N'La Doble Toro', 40.00, @cpHamb, 1),
-- Desde Nuestra Cocina
('COC-001', N'Rigatoni Rabioso', 58.00, @cpCoci, 1),
('COC-002', N'Spaguetti a la Crema', 55.00, @cpCoci, 1),
('COC-003', N'Lasagna de Ragu', 55.00, @cpCoci, 1),
('COC-004', N'Lomo Saltado', 58.00, @cpCoci, 1),
-- Carnes Nacionales
('NAC-001', N'400 g | Cuadril', 75.00, @cpNac, 1),
('NAC-002', N'400 g | Picaña', 95.00, @cpNac, 1),
('NAC-003', N'600 g | T-Bone', 120.00, @cpNac, 1),
('NAC-004', N'600 g | Cowboy 15 días', 135.00, @cpNac, 1),
('NAC-005', N'600 g | Asado de Tira Emperador', 115.00, @cpNac, 1),
('NAC-006', N'1kg Aprox | Tomahawk', 290.00, @cpNac, 1),
('NAC-007', N'400 g | Lomo Fino', 95.00, @cpNac, 1),
('NAC-008', N'400 g | Flat Iron', 110.00, @cpNac, 1),
('NAC-009', N'400 g | Entraña fina', 150.00, @cpNac, 1),
('NAC-010', N'400 g | Bife Angosto 15 días', 99.00, @cpNac, 1),
('NAC-011', N'400 g | Bife Ancho 15 días', 99.00, @cpNac, 1),
('NAC-012', N'600 g | Cowboy 21 días', 165.00, @cpNac, 1),
('NAC-013', N'400 g | Bife Angosto 21 días (CMDC)', 130.00, @cpNac, 1),
('NAC-014', N'400 g | Bife Ancho 21 días (CMDC)', 130.00, @cpNac, 1),
('NAC-015', N'1kg Aprox | Tomahawk 21 días', 320.00, @cpNac, 1),
-- Carnes Importadas
('IMP-001', N'400 g | Picaña Importada', 135.00, @cpImp, 1),
('IMP-002', N'400 g | Bife Ancho Importado', 155.00, @cpImp, 1),
('IMP-003', N'400 g | Bife Angosto Importado', 155.00, @cpImp, 1),
('IMP-004', N'500 g | Entraña Fina Importada', 205.00, @cpImp, 1),
-- Cortes Argentinos
('ARG-001', N'400 g | Bife Ancho Argentino', 135.00, @cpArg, 1),
('ARG-002', N'400 g | Lomo Fino Argentino', 140.00, @cpArg, 1),
('ARG-003', N'400 g | Bife Angosto Argentino', 130.00, @cpArg, 1),
('ARG-004', N'400 g | Picaña Argentina', 120.00, @cpArg, 1),
('ARG-005', N'400 g | Cuadril Argentino', 100.00, @cpArg, 1),
-- Wagyu Argentino
('WAG-001', N'Lomo fino Wagyu', 240.00, @cpWag, 1),
('WAG-002', N'Bife ancho Wagyu', 300.00, @cpWag, 1),
('WAG-003', N'Bife angosto Wagyu', 240.00, @cpWag, 1),
('WAG-004', N'Corazón de cuadril Wagyu', 175.00, @cpWag, 1),
('WAG-005', N'Tapa de bife ancho Wagyu', 175.00, @cpWag, 1),
('WAG-006', N'Denver Wagyu', 175.00, @cpWag, 1),
('WAG-007', N'Flat Iron Wagyu', 189.00, @cpWag, 1),
('WAG-008', N'Asado de tira Wagyu', 175.00, @cpWag, 1),
('WAG-009', N'Vacío Wagyu', 175.00, @cpWag, 1);

-- 7. Recetas
DECLARE @prBife INT = (SELECT TOP 1 idProducto FROM mant.Producto WHERE codigo = 'NAC-010');
DECLARE @prPic INT = (SELECT TOP 1 idProducto FROM mant.Producto WHERE codigo = 'NAC-002');
DECLARE @prLomo INT = (SELECT TOP 1 idProducto FROM mant.Producto WHERE codigo = 'COC-004');
DECLARE @inBife INT = (SELECT TOP 1 idInsumo FROM mant.Insumo WHERE codigo = 'INS-001');
DECLARE @inPic INT = (SELECT TOP 1 idInsumo FROM mant.Insumo WHERE codigo = 'INS-003');
DECLARE @inLomo INT = (SELECT TOP 1 idInsumo FROM mant.Insumo WHERE codigo = 'INS-008');
DECLARE @inPapa INT = (SELECT TOP 1 idInsumo FROM mant.Insumo WHERE codigo = 'INS-018');

INSERT INTO mant.Receta (idProducto, descripcion, estado) VALUES (@prBife, N'400g Bife Angosto 15 días', 1);
DECLARE @r1 INT = SCOPE_IDENTITY();
INSERT INTO mant.RecetaDetalle (idReceta, idInsumo, cantidad) VALUES (@r1, @inBife, 0.400);

INSERT INTO mant.Receta (idProducto, descripcion, estado) VALUES (@prPic, N'400g Picaña a la parrilla', 1);
DECLARE @r2 INT = SCOPE_IDENTITY();
INSERT INTO mant.RecetaDetalle (idReceta, idInsumo, cantidad) VALUES (@r2, @inPic, 0.400);

INSERT INTO mant.Receta (idProducto, descripcion, estado) VALUES (@prLomo, N'Lomo Saltado 200g con papas fritas', 1);
DECLARE @r3 INT = SCOPE_IDENTITY();
INSERT INTO mant.RecetaDetalle (idReceta, idInsumo, cantidad) VALUES (@r3, @inLomo, 0.200), (@r3, @inPapa, 0.250);

-- 8. Datos CORE iniciales
DECLARE @uAdmin INT = (SELECT TOP 1 idUsuario FROM mant.Usuario WHERE usuario = 'admin');
DECLARE @cli1 INT = (SELECT TOP 1 idCliente FROM mant.Cliente WHERE documentoIdentidad = '45128974');
DECLARE @cli2 INT = (SELECT TOP 1 idCliente FROM mant.Cliente WHERE documentoIdentidad = '41236589');
DECLARE @cli3 INT = (SELECT TOP 1 idCliente FROM mant.Cliente WHERE documentoIdentidad = '72548963');
DECLARE @m2 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 2);
DECLARE @m4 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 4);
DECLARE @m3 INT = (SELECT TOP 1 idMesa FROM mant.Mesa WHERE numero = 3);

INSERT INTO core.Reserva (codigoVale, fecha, hora, numeroComensales, idCliente, idMesa, idUsuario, estado) VALUES
('VAL-1001', CAST(GETDATE() AS DATE), '13:30', 4, @cli1, @m2, @uAdmin, 'Registrada'),
('VAL-1002', CAST(GETDATE() AS DATE), '19:30', 5, @cli2, @m4, @uAdmin, 'Registrada');

INSERT INTO core.Pedido (fechaEnvio, idMesa, idCliente, idUsuario, estado)
VALUES (SYSDATETIME(), @m3, @cli3, @uAdmin, 'Enviado');
DECLARE @idPed INT = SCOPE_IDENTITY();
INSERT INTO core.DetallePedido (idPedido, idProducto, cantidad, precioUnitario, modificacion) VALUES
(@idPed, @prBife, 2, 99.00, N'Término medio'),
(@idPed, @prLomo, 1, 58.00, N'Sin cebolla');

DECLARE @prov1 INT = (SELECT TOP 1 idProveedor FROM mant.Proveedor WHERE ruc = '20481234567');
INSERT INTO core.OrdenCompra (fechaEstimadaEntrega, idProveedor, idUsuario, total, estado)
VALUES (DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), @prov1, @uAdmin, 1290.00, 'Emitida');
DECLARE @idOC INT = SCOPE_IDENTITY();
INSERT INTO core.DetalleOrdenCompra (idOrdenCompra, idInsumo, cantidad, precioUnitario) VALUES
(@idOC, @inBife, 15.000, 52.00),
(@idOC, @inPic, 10.000, 51.00);

INSERT INTO core.PedidoInsumos (idUsuario, estado) VALUES (@uAdmin, 'Pendiente');
DECLARE @idPI INT = SCOPE_IDENTITY();
INSERT INTO core.DetallePedidoInsumos (idPedidoInsumos, idInsumo, cantidadSolicitada) VALUES
(@idPI, @inLomo, 4.000),
(@idPI, @inPapa, 5.000);

DECLARE @inCarb INT = (SELECT TOP 1 idInsumo FROM mant.Insumo WHERE codigo = 'INS-020');
INSERT INTO core.InventarioFisico (fechaProgramada, fechaRealizacion, idUsuario, estado)
VALUES (CAST(GETDATE() AS DATE), SYSDATETIME(), @uAdmin, 'ConDiferencias');
DECLARE @idInv INT = SCOPE_IDENTITY();
INSERT INTO core.DetalleInventario (idInventarioFisico, idInsumo, stockRegistrado, stockContado, causa)
VALUES (@idInv, @inCarb, 15.000, 12.500, N'Merma por humedad en carbón');
INSERT INTO core.ReporteDiferencias (idInventarioFisico, idUsuario, idUsuarioAdministrador, fechaRevision, decision, observacion)
VALUES (@idInv, @uAdmin, @uAdmin, SYSDATETIME(), 'AjusteAutorizado', N'Aprobado ajuste por merma');
GO
