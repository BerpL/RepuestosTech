create database BDREPUESTOSTECH
go
use BDREPUESTOSTECH
go

----------------------Creacion de tablas----------------------------------------

create table Usuarios
(
	IdUsuario int identity(1,1) primary key,
	Nombres nvarchar(100) not null,
	Correo nvarchar(100) not null unique,
	Clave varbinary(32) not null,
	Rol nvarchar(15) not null check(Rol in('Administrador','Almacen','Cliente')),
	Activo bit not null default 1,
	FechaRegistro datetime not null default getdate()
);
go

create table Clientes
(
	IdCliente int identity(1,1) primary key,
	IdUsuario int not null unique references Usuarios(IdUsuario),
	Dni char(8) not null unique,
	Telefono nvarchar(15) null,
	Direccion nvarchar(200) not null
);
go

create table Categorias
(
	IdCategoria int identity(1,1) primary key,
	Nombre nvarchar(60) not null unique,
	Activo bit not null default 1
);
go

create table Marcas
(
	IdMarca int identity(1,1) primary key,
	Nombre nvarchar(60) not null unique,
	Activo bit not null default 1
);
go

create table ModelosEquipo
(
	IdModelo int identity(1,1) primary key,
	IdMarca int not null references Marcas(IdMarca),
	Nombre nvarchar(80) not null,
	Tipo nvarchar(10) not null check(Tipo in('Laptop','Celular','PC','Tablet')),
	Activo bit not null default 1,
	unique(IdMarca, Nombre)
);
go

create table Productos
(
	IdProducto int identity(1,1) primary key,
	Codigo nvarchar(20) not null unique,
	Nombre nvarchar(120) not null,
	IdCategoria int not null references Categorias(IdCategoria),
	IdMarca int not null references Marcas(IdMarca),
	Precio decimal(10,2) not null check(Precio > 0),
	Stock int not null check(Stock >= 0),
	StockMinimo int not null default 5 check(StockMinimo >= 0),
	MesesGarantia int not null default 3 check(MesesGarantia >= 0),
	ImagenUrl nvarchar(300) null,
	Activo bit not null default 1
);
go

create table ProductoCompatibilidad
(
	IdProducto int not null references Productos(IdProducto),
	IdModelo int not null references ModelosEquipo(IdModelo),
	primary key(IdProducto, IdModelo)
);
go

create table Pedidos
(
	IdPedido int identity(1,1) primary key,
	IdCliente int not null references Clientes(IdCliente),
	Fecha datetime not null default getdate(),
	Estado nvarchar(12) not null default 'Pendiente'
		check(Estado in('Pendiente','Confirmado','Despachado','Entregado','Anulado')),
	Total decimal(10,2) not null default 0,
	DireccionEnvio nvarchar(200) not null,
	FechaEntrega datetime null
);
go

create table PedidoDetalle
(
	IdPedido int not null references Pedidos(IdPedido),
	IdProducto int not null references Productos(IdProducto),
	Cantidad int not null check(Cantidad > 0),
	PrecioUnitario decimal(10,2) not null check(PrecioUnitario > 0),
	primary key(IdPedido, IdProducto)
);
go

create table Garantias
(
	IdGarantia int identity(1,1) primary key,
	IdPedido int not null,
	IdProducto int not null,
	Fecha datetime not null default getdate(),
	Motivo nvarchar(300) not null,
	Estado nvarchar(10) not null default 'Pendiente' check(Estado in('Pendiente','Aprobada','Rechazada')),
	Observacion nvarchar(300) null,
	FechaEvaluacion datetime null,
	foreign key(IdPedido, IdProducto) references PedidoDetalle(IdPedido, IdProducto)
);
go

-- cada entrada o salida de stock queda registrada, asi se arma el kardex del producto
create table MovimientosInventario
(
	IdMovimiento int identity(1,1) primary key,
	IdProducto int not null references Productos(IdProducto),
	Fecha datetime not null default getdate(),
	Tipo nvarchar(7) not null check(Tipo in('Ingreso','Salida')),
	Cantidad int not null check(Cantidad > 0),
	StockAnterior int not null check(StockAnterior >= 0),
	StockNuevo int not null check(StockNuevo >= 0),
	Motivo nvarchar(150) not null,
	Usuario nvarchar(100) not null
);
go

----------------------Datos de prueba----------------------------------------
-- usuarios de prueba: admin@repuestostech.pe / Admin123, almacen@repuestostech.pe / Almacen123,
-- clientes (cliente1 al cliente4 @gmail.com) / Cliente123

insert into Usuarios (Nombres, Correo, Clave, Rol) values
(N'Administrador General', N'admin@repuestostech.pe', hashbytes('SHA2_256', N'Admin123'), 'Administrador'),
(N'Carlos Ramos Vega', N'almacen@repuestostech.pe', hashbytes('SHA2_256', N'Almacen123'), 'Almacen'),
(N'Lucia Torres Quispe', N'cliente1@gmail.com', hashbytes('SHA2_256', N'Cliente123'), 'Cliente'),
(N'Jorge Mendoza Salas', N'cliente2@gmail.com', hashbytes('SHA2_256', N'Cliente123'), 'Cliente'),
(N'Andrea Paredes Luna', N'cliente3@gmail.com', hashbytes('SHA2_256', N'Cliente123'), 'Cliente'),
(N'Miguel Chavez Rojas', N'cliente4@gmail.com', hashbytes('SHA2_256', N'Cliente123'), 'Cliente');
go

insert into Clientes (IdUsuario, Dni, Telefono, Direccion) values
(3, '72458913', '987451236', N'Av. Brasil 1450, Jesus Maria'),
(4, '45781236', '956321478', N'Jr. Las Begonias 230, San Isidro'),
(5, '70125896', '912478563', N'Calle Los Pinos 118, Surco'),
(6, '46213587', null, N'Av. Universitaria 2850, San Martin de Porres');
go

insert into Categorias (Nombre) values
(N'Pantallas'), (N'Baterias'), (N'Teclados'), (N'Cargadores'),
(N'Memorias RAM'), (N'Almacenamiento'), (N'Perifericos'), (N'Accesorios');
go

insert into Marcas (Nombre) values
(N'Lenovo'), (N'HP'), (N'Samsung'), (N'Xiaomi'), (N'Apple'),
(N'Kingston'), (N'Logitech'), (N'Asus');
go

insert into ModelosEquipo (IdMarca, Nombre, Tipo) values
(1, N'IdeaPad 3 15ITL6', 'Laptop'),
(1, N'ThinkPad E14 Gen 2', 'Laptop'),
(2, N'Pavilion 15-eg', 'Laptop'),
(2, N'HP 240 G8', 'Laptop'),
(3, N'Galaxy A54', 'Celular'),
(3, N'Galaxy S23', 'Celular'),
(4, N'Redmi Note 12', 'Celular'),
(5, N'iPhone 13', 'Celular'),
(8, N'VivoBook 15 X515', 'Laptop'),
(5, N'MacBook Air M1', 'Laptop');
go

insert into Productos (Codigo, Nombre, IdCategoria, IdMarca, Precio, Stock, StockMinimo, MesesGarantia) values
(N'PAN-LEN-156', N'Pantalla LED 15.6 FHD 30 pines', 1, 1, 389.90, 12, 4, 6),
(N'PAN-HP-156', N'Pantalla IPS 15.6 FHD HP Pavilion', 1, 2, 429.00, 3, 4, 6),
(N'PAN-SAM-A54', N'Pantalla AMOLED Galaxy A54 con marco', 1, 3, 349.00, 8, 3, 3),
(N'PAN-IPH-13', N'Pantalla OLED iPhone 13', 1, 5, 599.00, 2, 3, 3),
(N'BAT-LEN-L19', N'Bateria Lenovo L19M3PF4 45Wh', 2, 1, 219.90, 15, 5, 6),
(N'BAT-HP-HT03', N'Bateria HP HT03XL 41.9Wh', 2, 2, 189.90, 9, 5, 6),
(N'BAT-XIA-BN5E', N'Bateria Xiaomi BN5E Redmi Note 12', 2, 4, 89.90, 20, 6, 3),
(N'BAT-IPH-13', N'Bateria iPhone 13 3227mAh', 2, 5, 159.00, 4, 5, 3),
(N'TEC-LEN-IP3', N'Teclado Lenovo IdeaPad 3 espanol', 3, 1, 129.00, 7, 3, 3),
(N'TEC-HP-240', N'Teclado HP 240 G8 espanol', 3, 2, 119.00, 1, 3, 3),
(N'CAR-LEN-65W', N'Cargador Lenovo 65W USB-C', 4, 1, 149.90, 18, 5, 6),
(N'CAR-HP-45W', N'Cargador HP 45W punta azul', 4, 2, 99.90, 14, 5, 6),
(N'CAR-SAM-25W', N'Cargador Samsung 25W USB-C', 4, 3, 79.90, 25, 8, 12),
(N'RAM-KIN-8G', N'Memoria RAM Kingston 8GB DDR4 3200 SODIMM', 5, 6, 109.00, 30, 10, 36),
(N'RAM-KIN-16G', N'Memoria RAM Kingston 16GB DDR4 3200 SODIMM', 5, 6, 199.00, 6, 8, 36),
(N'SSD-KIN-480', N'SSD Kingston A400 480GB SATA', 6, 6, 139.00, 22, 8, 36),
(N'SSD-KIN-1T', N'SSD Kingston NV2 1TB NVMe', 6, 6, 259.00, 10, 5, 36),
(N'MOU-LOG-M170', N'Mouse inalambrico Logitech M170', 7, 7, 39.90, 40, 10, 12),
(N'TEC-LOG-K380', N'Teclado bluetooth Logitech K380', 7, 7, 169.00, 5, 5, 12),
(N'ACC-ASU-BAG', N'Mochila Asus ROG para laptop 15.6', 8, 8, 189.00, 0, 3, 0);

-- fotos de los productos, estan en RepuestosTech.Web/wwwroot/img/productos con el codigo como nombre
update Productos set ImagenUrl = N'/img/productos/' + Codigo + N'.jpg';
go

insert into ProductoCompatibilidad (IdProducto, IdModelo) values
(1, 1), (1, 2), (1, 9),
(2, 3),
(3, 5),
(4, 8),
(5, 1),
(6, 3), (6, 4),
(7, 7),
(8, 8),
(9, 1),
(10, 4),
(11, 1), (11, 2),
(12, 3), (12, 4),
(13, 5), (13, 6), (13, 7),
(14, 1), (14, 2), (14, 3), (14, 4), (14, 9),
(15, 1), (15, 2), (15, 3), (15, 4), (15, 9),
(16, 3), (16, 4), (16, 9),
(17, 1), (17, 2), (17, 9);
go

insert into Pedidos (IdCliente, Fecha, Estado, Total, DireccionEnvio, FechaEntrega) values
(1, '2026-11-05 10:20', 'Entregado', 609.80, N'Av. Brasil 1450, Jesus Maria', '2026-11-07 16:00'),
(2, '2026-11-12 18:45', 'Entregado', 189.90, N'Jr. Las Begonias 230, San Isidro', '2026-11-14 11:30'),
(3, '2026-11-20 09:10', 'Entregado', 327.80, N'Calle Los Pinos 118, Surco', '2026-11-22 15:10'),
(1, '2026-12-01 20:05', 'Despachado', 278.90, N'Av. Brasil 1450, Jesus Maria', null),
(4, '2026-12-03 12:30', 'Confirmado', 349.00, N'Av. Universitaria 2850, San Martin de Porres', null),
(2, '2026-12-05 08:50', 'Anulado', 599.00, N'Jr. Las Begonias 230, San Isidro', null),
(3, '2026-12-07 19:40', 'Pendiente', 248.00, N'Calle Los Pinos 118, Surco', null),
(4, '2026-12-08 09:15', 'Pendiente', 159.70, N'Av. Universitaria 2850, San Martin de Porres', null);
go

insert into PedidoDetalle (IdPedido, IdProducto, Cantidad, PrecioUnitario) values
(1, 1, 1, 389.90), (1, 5, 1, 219.90),
(2, 6, 1, 189.90),
(3, 14, 1, 109.00), (3, 16, 1, 139.00), (3, 18, 2, 39.90),
(4, 11, 1, 149.90), (4, 9, 1, 129.00),
(5, 3, 1, 349.00),
(6, 4, 1, 599.00),
(7, 14, 1, 109.00), (7, 16, 1, 139.00),
(8, 18, 2, 39.90), (8, 13, 1, 79.90);
go

insert into Garantias (IdPedido, IdProducto, Fecha, Motivo, Estado, Observacion, FechaEvaluacion) values
(1, 5, '2026-11-25 10:00', N'La bateria no carga mas del 40 por ciento', 'Aprobada', N'Celda defectuosa, se entrega bateria nueva', '2026-11-26 12:00'),
(2, 6, '2026-11-28 17:30', N'La laptop no reconoce la bateria', 'Rechazada', N'El conector de la laptop esta danado, no es falla de la bateria', '2026-11-29 09:40'),
(3, 16, '2026-12-06 11:15', N'El SSD desaparece del sistema al reiniciar', 'Pendiente', null, null);
go

-- kardex inicial: un ingreso por producto el 01-11 y la salida de cada pedido que no fue anulado
insert into MovimientosInventario (IdProducto, Fecha, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
select p.IdProducto, '2026-11-01 08:00', 'Ingreso', p.Stock + isnull(v.Vendido, 0), 0, p.Stock + isnull(v.Vendido, 0),
	N'Inventario inicial', N'Carlos Ramos Vega'
from Productos p
left join (select d.IdProducto, sum(d.Cantidad) as Vendido
	from PedidoDetalle d inner join Pedidos pe on pe.IdPedido = d.IdPedido
	where pe.Estado <> 'Anulado' group by d.IdProducto) v on v.IdProducto = p.IdProducto
where p.Stock + isnull(v.Vendido, 0) > 0;

insert into MovimientosInventario (IdProducto, Fecha, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
select x.IdProducto, x.Fecha, 'Salida', x.Cantidad, x.Inicial - x.Acumulado + x.Cantidad, x.Inicial - x.Acumulado,
	N'Venta pedido N° ' + cast(x.IdPedido as nvarchar(10)), x.Cliente
from (
	select d.IdProducto, pe.IdPedido, pe.Fecha, d.Cantidad, u.Nombres as Cliente, m.StockNuevo as Inicial,
		sum(d.Cantidad) over(partition by d.IdProducto order by pe.Fecha, pe.IdPedido rows unbounded preceding) as Acumulado
	from PedidoDetalle d
	inner join Pedidos pe on pe.IdPedido = d.IdPedido
	inner join Clientes c on c.IdCliente = pe.IdCliente
	inner join Usuarios u on u.IdUsuario = c.IdUsuario
	inner join MovimientosInventario m on m.IdProducto = d.IdProducto
	where pe.Estado <> 'Anulado'
) x;
go

----------------------Procedimientos almacenados: autenticacion----------------------------------------

create or alter procedure Usuario_Validar
	@Correo nvarchar(100),
	@Clave nvarchar(100)
as
begin
	set nocount on;

	select u.IdUsuario, u.Nombres, u.Correo, u.Rol, c.IdCliente
	from Usuarios u
	left join Clientes c on c.IdUsuario = u.IdUsuario
	where u.Correo = @Correo
	  and u.Clave = hashbytes('SHA2_256', @Clave)
	  and u.Activo = 1;
end;
go

create or alter procedure Cliente_Registrar
	@Nombres nvarchar(100),
	@Correo nvarchar(100),
	@Clave nvarchar(100),
	@Dni char(8),
	@Telefono nvarchar(15),
	@Direccion nvarchar(200)
as
begin
	set nocount on;
	set xact_abort on;

	if exists(select 1 from Usuarios where Correo = @Correo)
		throw 50001, N'El correo ya esta registrado.', 1;

	if exists(select 1 from Clientes where Dni = @Dni)
		throw 50001, N'El DNI ya esta registrado.', 1;

	begin tran;
		insert into Usuarios (Nombres, Correo, Clave, Rol)
		values (@Nombres, @Correo, hashbytes('SHA2_256', @Clave), 'Cliente');

		declare @IdUsuario int = scope_identity();

		insert into Clientes (IdUsuario, Dni, Telefono, Direccion)
		values (@IdUsuario, @Dni, @Telefono, @Direccion);
	commit;

	select u.IdUsuario, u.Nombres, u.Correo, u.Rol, c.IdCliente
	from Usuarios u
	inner join Clientes c on c.IdUsuario = u.IdUsuario
	where u.IdUsuario = @IdUsuario;
end;
go

create or alter procedure Cliente_Obtener
	@IdCliente int
as
begin
	set nocount on;

	select c.IdCliente, c.IdUsuario, u.Nombres, u.Correo, c.Dni, c.Telefono, c.Direccion
	from Clientes c
	inner join Usuarios u on u.IdUsuario = c.IdUsuario
	where c.IdCliente = @IdCliente;
end;
go

----------------------Procedimientos almacenados: usuarios----------------------------------------

create or alter procedure Usuario_Listar
as
begin
	set nocount on;

	select IdUsuario, Nombres, Correo, Rol, FechaRegistro
	from Usuarios
	where Activo = 1
	order by Rol, Nombres;
end;
go

create or alter procedure Usuario_Obtener
	@IdUsuario int
as
begin
	set nocount on;

	select IdUsuario, Nombres, Correo, Rol, FechaRegistro
	from Usuarios
	where IdUsuario = @IdUsuario and Activo = 1;
end;
go

create or alter procedure Usuario_Registrar
	@Nombres nvarchar(100),
	@Correo nvarchar(100),
	@Clave nvarchar(100),
	@Rol nvarchar(15)
as
begin
	set nocount on;

	if @Rol not in('Administrador','Almacen')
		throw 50001, N'Desde aca solo se registran administradores o personal de almacen.', 1;

	if exists(select 1 from Usuarios where Correo = @Correo)
		throw 50001, N'El correo ya esta registrado.', 1;

	insert into Usuarios (Nombres, Correo, Clave, Rol)
	output inserted.IdUsuario, inserted.Nombres, inserted.Correo, inserted.Rol, inserted.FechaRegistro
	values (@Nombres, @Correo, hashbytes('SHA2_256', @Clave), @Rol);
end;
go

create or alter procedure Usuario_Actualizar
	@IdUsuario int,
	@Nombres nvarchar(100),
	@Correo nvarchar(100),
	@Clave nvarchar(100) = null
as
begin
	set nocount on;

	if exists(select 1 from Usuarios where Correo = @Correo and IdUsuario <> @IdUsuario)
		throw 50001, N'El correo ya esta registrado por otro usuario.', 1;

	update Usuarios
	set
		Nombres = @Nombres,
		Correo = @Correo,
		Clave = case when @Clave is null or @Clave = '' then Clave else hashbytes('SHA2_256', @Clave) end
	where IdUsuario = @IdUsuario and Activo = 1;

	select @@ROWCOUNT;
end;
go

create or alter procedure Usuario_Eliminar
	@IdUsuario int
as
begin
	set nocount on;

	update Usuarios
	set Activo = 0
	where IdUsuario = @IdUsuario and Activo = 1;

	select @@ROWCOUNT;
end;
go

----------------------Procedimientos almacenados: categorias----------------------------------------

create or alter procedure Categoria_Listar
as
begin
	set nocount on;

	select IdCategoria, Nombre
	from Categorias
	where Activo = 1
	order by Nombre;
end;
go

create or alter procedure Categoria_Obtener
	@IdCategoria int
as
begin
	set nocount on;

	select IdCategoria, Nombre
	from Categorias
	where IdCategoria = @IdCategoria and Activo = 1;
end;
go

create or alter procedure Categoria_Registrar
	@Nombre nvarchar(60)
as
begin
	set nocount on;

	if exists(select 1 from Categorias where Nombre = @Nombre)
		throw 50001, N'Ya existe una categoria con ese nombre.', 1;

	insert into Categorias (Nombre)
	output inserted.IdCategoria, inserted.Nombre
	values (@Nombre);
end;
go

create or alter procedure Categoria_Actualizar
	@IdCategoria int,
	@Nombre nvarchar(60)
as
begin
	set nocount on;

	if exists(select 1 from Categorias where Nombre = @Nombre and IdCategoria <> @IdCategoria)
		throw 50001, N'Ya existe una categoria con ese nombre.', 1;

	update Categorias
	set Nombre = @Nombre
	where IdCategoria = @IdCategoria and Activo = 1;

	select @@ROWCOUNT;
end;
go

create or alter procedure Categoria_Eliminar
	@IdCategoria int
as
begin
	set nocount on;

	if exists(select 1 from Productos where IdCategoria = @IdCategoria and Activo = 1)
		throw 50001, N'No se puede eliminar, la categoria tiene productos activos.', 1;

	update Categorias
	set Activo = 0
	where IdCategoria = @IdCategoria and Activo = 1;

	select @@ROWCOUNT;
end;
go

----------------------Procedimientos almacenados: marcas----------------------------------------

create or alter procedure Marca_Listar
as
begin
	set nocount on;

	select IdMarca, Nombre
	from Marcas
	where Activo = 1
	order by Nombre;
end;
go

create or alter procedure Marca_Obtener
	@IdMarca int
as
begin
	set nocount on;

	select IdMarca, Nombre
	from Marcas
	where IdMarca = @IdMarca and Activo = 1;
end;
go

create or alter procedure Marca_Registrar
	@Nombre nvarchar(60)
as
begin
	set nocount on;

	if exists(select 1 from Marcas where Nombre = @Nombre)
		throw 50001, N'Ya existe una marca con ese nombre.', 1;

	insert into Marcas (Nombre)
	output inserted.IdMarca, inserted.Nombre
	values (@Nombre);
end;
go

create or alter procedure Marca_Actualizar
	@IdMarca int,
	@Nombre nvarchar(60)
as
begin
	set nocount on;

	if exists(select 1 from Marcas where Nombre = @Nombre and IdMarca <> @IdMarca)
		throw 50001, N'Ya existe una marca con ese nombre.', 1;

	update Marcas
	set Nombre = @Nombre
	where IdMarca = @IdMarca and Activo = 1;

	select @@ROWCOUNT;
end;
go

create or alter procedure Marca_Eliminar
	@IdMarca int
as
begin
	set nocount on;

	if exists(select 1 from Productos where IdMarca = @IdMarca and Activo = 1)
		or exists(select 1 from ModelosEquipo where IdMarca = @IdMarca and Activo = 1)
		throw 50001, N'No se puede eliminar, la marca tiene productos o modelos activos.', 1;

	update Marcas
	set Activo = 0
	where IdMarca = @IdMarca and Activo = 1;

	select @@ROWCOUNT;
end;
go

----------------------Procedimientos almacenados: modelos de equipo----------------------------------------

create or alter procedure ModeloEquipo_Listar
	@IdMarca int = null
as
begin
	set nocount on;

	select m.IdModelo, m.IdMarca, ma.Nombre as Marca, m.Nombre, m.Tipo,
		ma.Nombre + ' ' + m.Nombre as NombreCompleto
	from ModelosEquipo m
	inner join Marcas ma on ma.IdMarca = m.IdMarca
	where m.Activo = 1
	  and (@IdMarca is null or m.IdMarca = @IdMarca)
	order by ma.Nombre, m.Nombre;
end;
go

create or alter procedure ModeloEquipo_Obtener
	@IdModelo int
as
begin
	set nocount on;

	select m.IdModelo, m.IdMarca, ma.Nombre as Marca, m.Nombre, m.Tipo,
		ma.Nombre + ' ' + m.Nombre as NombreCompleto
	from ModelosEquipo m
	inner join Marcas ma on ma.IdMarca = m.IdMarca
	where m.IdModelo = @IdModelo and m.Activo = 1;
end;
go

create or alter procedure ModeloEquipo_Registrar
	@IdMarca int,
	@Nombre nvarchar(80),
	@Tipo nvarchar(10)
as
begin
	set nocount on;

	if exists(select 1 from ModelosEquipo where IdMarca = @IdMarca and Nombre = @Nombre)
		throw 50001, N'Ese modelo ya esta registrado para la marca.', 1;

	insert into ModelosEquipo (IdMarca, Nombre, Tipo)
	output inserted.IdModelo, inserted.IdMarca, inserted.Nombre, inserted.Tipo
	values (@IdMarca, @Nombre, @Tipo);
end;
go

create or alter procedure ModeloEquipo_Actualizar
	@IdModelo int,
	@IdMarca int,
	@Nombre nvarchar(80),
	@Tipo nvarchar(10)
as
begin
	set nocount on;

	if exists(select 1 from ModelosEquipo where IdMarca = @IdMarca and Nombre = @Nombre and IdModelo <> @IdModelo)
		throw 50001, N'Ese modelo ya esta registrado para la marca.', 1;

	update ModelosEquipo
	set
		IdMarca = @IdMarca,
		Nombre = @Nombre,
		Tipo = @Tipo
	where IdModelo = @IdModelo and Activo = 1;

	select @@ROWCOUNT;
end;
go

create or alter procedure ModeloEquipo_Eliminar
	@IdModelo int
as
begin
	set nocount on;

	update ModelosEquipo
	set Activo = 0
	where IdModelo = @IdModelo and Activo = 1;

	select @@ROWCOUNT;
end;
go

----------------------Procedimientos almacenados: productos----------------------------------------

create or alter procedure Producto_Listar
	@Texto nvarchar(100) = null,
	@IdCategoria int = null,
	@Pagina int = 1,
	@TamPagina int = 10
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, p.IdCategoria, c.Nombre as Categoria,
		p.IdMarca, m.Nombre as Marca, p.Precio, p.Stock, p.StockMinimo, p.MesesGarantia,
		p.ImagenUrl, count(*) over() as TotalRegistros
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.Activo = 1
	  and (@IdCategoria is null or p.IdCategoria = @IdCategoria)
	  and (@Texto is null or p.Nombre like '%' + @Texto + '%' or p.Codigo like '%' + @Texto + '%')
	order by p.Nombre
	offset (@Pagina - 1) * @TamPagina rows
	fetch next @TamPagina rows only;
end;
go

create or alter procedure Producto_Catalogo
	@Texto nvarchar(100) = null,
	@IdCategoria int = null,
	@IdModelo int = null,
	@Pagina int = 1,
	@TamPagina int = 9
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, c.Nombre as Categoria, m.Nombre as Marca,
		p.Precio, p.Stock, p.MesesGarantia, p.ImagenUrl,
		cast(case when p.Stock > 0 then 1 else 0 end as bit) as Disponible,
		count(*) over() as TotalRegistros
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.Activo = 1
	  and (@IdCategoria is null or p.IdCategoria = @IdCategoria)
	  and (@Texto is null or p.Nombre like '%' + @Texto + '%')
	  and (@IdModelo is null or exists(select 1 from ProductoCompatibilidad pc
			where pc.IdProducto = p.IdProducto and pc.IdModelo = @IdModelo))
	order by Disponible desc, p.Nombre
	offset (@Pagina - 1) * @TamPagina rows
	fetch next @TamPagina rows only;
end;
go

create or alter procedure Producto_Obtener
	@IdProducto int
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, p.IdCategoria, c.Nombre as Categoria,
		p.IdMarca, m.Nombre as Marca, p.Precio, p.Stock, p.StockMinimo, p.MesesGarantia, p.ImagenUrl
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.IdProducto = @IdProducto and p.Activo = 1;
end;
go

create or alter procedure Producto_ListarCompatibilidad
	@IdProducto int
as
begin
	set nocount on;

	select me.IdModelo, ma.Nombre + ' ' + me.Nombre as NombreCompleto, me.Tipo
	from ProductoCompatibilidad pc
	inner join ModelosEquipo me on me.IdModelo = pc.IdModelo
	inner join Marcas ma on ma.IdMarca = me.IdMarca
	where pc.IdProducto = @IdProducto
	order by NombreCompleto;
end;
go

-- @Modelos llega como lista de ids separados por coma, ejemplo '1,2,9'
create or alter procedure Producto_Registrar
	@Codigo nvarchar(20),
	@Nombre nvarchar(120),
	@IdCategoria int,
	@IdMarca int,
	@Precio decimal(10,2),
	@Stock int,
	@StockMinimo int,
	@MesesGarantia int,
	@ImagenUrl nvarchar(300) = null,
	@Modelos nvarchar(max) = null
as
begin
	set nocount on;
	set xact_abort on;

	if exists(select 1 from Productos where Codigo = @Codigo)
		throw 50001, N'Ya existe un producto con ese codigo.', 1;

	begin tran;
		insert into Productos (Codigo, Nombre, IdCategoria, IdMarca, Precio, Stock, StockMinimo, MesesGarantia, ImagenUrl)
		values (@Codigo, @Nombre, @IdCategoria, @IdMarca, @Precio, @Stock, @StockMinimo, @MesesGarantia, @ImagenUrl);

		declare @IdProducto int = scope_identity();

		if @Stock > 0
			insert into MovimientosInventario (IdProducto, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
			values (@IdProducto, 'Ingreso', @Stock, 0, @Stock, N'Inventario inicial', N'Mantenimiento de productos');

		insert into ProductoCompatibilidad (IdProducto, IdModelo)
		select distinct @IdProducto, cast(value as int)
		from string_split(isnull(@Modelos, ''), ',')
		where trim(value) <> '';
	commit;

	exec Producto_Obtener @IdProducto;
end;
go

create or alter procedure Producto_Actualizar
	@IdProducto int,
	@Codigo nvarchar(20),
	@Nombre nvarchar(120),
	@IdCategoria int,
	@IdMarca int,
	@Precio decimal(10,2),
	@Stock int,
	@StockMinimo int,
	@MesesGarantia int,
	@ImagenUrl nvarchar(300) = null,
	@Modelos nvarchar(max) = null
as
begin
	set nocount on;
	set xact_abort on;

	if exists(select 1 from Productos where Codigo = @Codigo and IdProducto <> @IdProducto)
		throw 50001, N'Ya existe otro producto con ese codigo.', 1;

	begin tran;
		-- si se corrige el stock desde el mantenimiento tambien queda en el kardex
		insert into MovimientosInventario (IdProducto, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
		select IdProducto, case when @Stock > Stock then 'Ingreso' else 'Salida' end, abs(@Stock - Stock),
			Stock, @Stock, N'Ajuste desde mantenimiento', N'Mantenimiento de productos'
		from Productos
		where IdProducto = @IdProducto and Activo = 1 and Stock <> @Stock;

		update Productos
		set
			Codigo = @Codigo,
			Nombre = @Nombre,
			IdCategoria = @IdCategoria,
			IdMarca = @IdMarca,
			Precio = @Precio,
			Stock = @Stock,
			StockMinimo = @StockMinimo,
			MesesGarantia = @MesesGarantia,
			ImagenUrl = @ImagenUrl
		where IdProducto = @IdProducto and Activo = 1;

		declare @filas int = @@ROWCOUNT;

		if @filas > 0
		begin
			delete from ProductoCompatibilidad where IdProducto = @IdProducto;

			insert into ProductoCompatibilidad (IdProducto, IdModelo)
			select distinct @IdProducto, cast(value as int)
			from string_split(isnull(@Modelos, ''), ',')
			where trim(value) <> '';
		end
	commit;

	select @filas;
end;
go

create or alter procedure Producto_Eliminar
	@IdProducto int
as
begin
	set nocount on;

	update Productos
	set Activo = 0
	where IdProducto = @IdProducto and Activo = 1;

	select @@ROWCOUNT;
end;
go

----------------------Procedimientos almacenados: pedidos----------------------------------------

create or alter procedure Pedido_Obtener
	@IdPedido int
as
begin
	set nocount on;

	select pe.IdPedido, pe.IdCliente, u.Nombres as Cliente, c.Dni, pe.Fecha, pe.Estado,
		pe.Total, pe.DireccionEnvio, pe.FechaEntrega
	from Pedidos pe
	inner join Clientes c on c.IdCliente = pe.IdCliente
	inner join Usuarios u on u.IdUsuario = c.IdUsuario
	where pe.IdPedido = @IdPedido;
end;
go

-- @Detalle llega en JSON, ejemplo '[{"IdProducto":1,"Cantidad":2},{"IdProducto":5,"Cantidad":1}]'
create or alter procedure Pedido_Registrar
	@IdCliente int,
	@DireccionEnvio nvarchar(200),
	@Detalle nvarchar(max)
as
begin
	set nocount on;
	set xact_abort on;

	if not exists(select 1 from Clientes c inner join Usuarios u on u.IdUsuario = c.IdUsuario
		where c.IdCliente = @IdCliente and u.Activo = 1)
		throw 50001, N'El cliente no existe.', 1;

	declare @items table(IdProducto int primary key, Cantidad int);

	insert into @items (IdProducto, Cantidad)
	select IdProducto, sum(Cantidad)
	from openjson(@Detalle) with (IdProducto int '$.IdProducto', Cantidad int '$.Cantidad')
	group by IdProducto;

	if not exists(select 1 from @items)
		throw 50001, N'El pedido no tiene productos.', 1;

	if exists(select 1 from @items where Cantidad <= 0)
		throw 50001, N'Las cantidades deben ser mayores a cero.', 1;

	if exists(select 1 from @items i
		left join Productos p on p.IdProducto = i.IdProducto and p.Activo = 1
		where p.IdProducto is null)
		throw 50001, N'Hay productos que no existen o ya no estan a la venta.', 1;

	begin tran;
		declare @sinStock nvarchar(200);

		select top 1 @sinStock = N'No hay stock suficiente de ' + p.Nombre
			+ N', quedan ' + cast(p.Stock as nvarchar(10)) + N'.'
		from @items i
		inner join Productos p with (updlock, holdlock) on p.IdProducto = i.IdProducto
		where p.Stock < i.Cantidad;

		if @sinStock is not null
		begin
			rollback;
			throw 50001, @sinStock, 1;
		end

		insert into Pedidos (IdCliente, DireccionEnvio)
		values (@IdCliente, @DireccionEnvio);

		declare @IdPedido int = scope_identity();

		insert into PedidoDetalle (IdPedido, IdProducto, Cantidad, PrecioUnitario)
		select @IdPedido, i.IdProducto, i.Cantidad, p.Precio
		from @items i
		inner join Productos p on p.IdProducto = i.IdProducto;

		insert into MovimientosInventario (IdProducto, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
		select p.IdProducto, 'Salida', i.Cantidad, p.Stock, p.Stock - i.Cantidad,
			N'Venta pedido N° ' + cast(@IdPedido as nvarchar(10)), u.Nombres
		from @items i
		inner join Productos p on p.IdProducto = i.IdProducto
		cross join (select u.Nombres from Clientes c inner join Usuarios u on u.IdUsuario = c.IdUsuario
			where c.IdCliente = @IdCliente) u;

		update p
		set p.Stock = p.Stock - i.Cantidad
		from Productos p
		inner join @items i on i.IdProducto = p.IdProducto;

		update Pedidos
		set Total = (select sum(Cantidad * PrecioUnitario) from PedidoDetalle where IdPedido = @IdPedido)
		where IdPedido = @IdPedido;
	commit;

	exec Pedido_Obtener @IdPedido;
end;
go

create or alter procedure Pedido_ListarDetalle
	@IdPedido int
as
begin
	set nocount on;

	select d.IdPedido, d.IdProducto, p.Codigo, p.Nombre as Producto, d.Cantidad, d.PrecioUnitario,
		d.Cantidad * d.PrecioUnitario as Subtotal, p.MesesGarantia,
		case when pe.FechaEntrega is null then null
			else dateadd(month, p.MesesGarantia, pe.FechaEntrega) end as GarantiaHasta
	from PedidoDetalle d
	inner join Productos p on p.IdProducto = d.IdProducto
	inner join Pedidos pe on pe.IdPedido = d.IdPedido
	where d.IdPedido = @IdPedido
	order by p.Nombre;
end;
go

-- sirve para la gestion de pedidos (almacen) y para el reporte de pedidos
create or alter procedure Pedido_Listar
	@Estado nvarchar(12) = null,
	@Desde date = null,
	@Hasta date = null,
	@Pagina int = 1,
	@TamPagina int = 10
as
begin
	set nocount on;

	select pe.IdPedido, u.Nombres as Cliente, c.Dni, pe.Fecha, pe.Estado, pe.Total,
		pe.DireccionEnvio, pe.FechaEntrega,
		count(*) over() as TotalRegistros,
		sum(case when pe.Estado <> 'Anulado' then pe.Total else 0 end) over() as MontoTotal
	from Pedidos pe
	inner join Clientes c on c.IdCliente = pe.IdCliente
	inner join Usuarios u on u.IdUsuario = c.IdUsuario
	where (@Estado is null or pe.Estado = @Estado)
	  and (@Desde is null or pe.Fecha >= @Desde)
	  and (@Hasta is null or pe.Fecha < dateadd(day, 1, @Hasta))
	order by pe.Fecha desc
	offset (@Pagina - 1) * @TamPagina rows
	fetch next @TamPagina rows only;
end;
go

create or alter procedure Pedido_ListarPorCliente
	@IdCliente int
as
begin
	set nocount on;

	select pe.IdPedido, pe.Fecha, pe.Estado, pe.Total, pe.DireccionEnvio, pe.FechaEntrega,
		(select sum(Cantidad) from PedidoDetalle d where d.IdPedido = pe.IdPedido) as Items
	from Pedidos pe
	where pe.IdCliente = @IdCliente
	order by pe.Fecha desc;
end;
go

-- flujo: Pendiente -> Confirmado -> Despachado -> Entregado, y Anulado solo desde Pendiente o Confirmado
create or alter procedure Pedido_CambiarEstado
	@IdPedido int,
	@Estado nvarchar(12)
as
begin
	set nocount on;
	set xact_abort on;

	declare @actual nvarchar(12);

	select @actual = Estado from Pedidos where IdPedido = @IdPedido;

	if @actual is null
		throw 50001, N'El pedido no existe.', 1;

	if not (
		(@actual = 'Pendiente' and @Estado in('Confirmado','Anulado'))
		or (@actual = 'Confirmado' and @Estado in('Despachado','Anulado'))
		or (@actual = 'Despachado' and @Estado = 'Entregado')
	)
	begin
		declare @mensaje nvarchar(200) = N'No se puede pasar un pedido de ' + @actual + N' a ' + @Estado + N'.';
		throw 50001, @mensaje, 1;
	end

	begin tran;
		update Pedidos
		set
			Estado = @Estado,
			FechaEntrega = case when @Estado = 'Entregado' then getdate() else FechaEntrega end
		where IdPedido = @IdPedido and Estado = @actual;

		if @@ROWCOUNT = 0
		begin
			rollback;
			throw 50001, N'El pedido cambio de estado mientras se actualizaba, vuelve a intentarlo.', 1;
		end

		if @Estado = 'Anulado'
		begin
			insert into MovimientosInventario (IdProducto, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
			select p.IdProducto, 'Ingreso', d.Cantidad, p.Stock, p.Stock + d.Cantidad,
				N'Anulacion pedido N° ' + cast(@IdPedido as nvarchar(10)), N'Sistema'
			from Productos p
			inner join PedidoDetalle d on d.IdProducto = p.IdProducto
			where d.IdPedido = @IdPedido;

			update p
			set p.Stock = p.Stock + d.Cantidad
			from Productos p
			inner join PedidoDetalle d on d.IdProducto = p.IdProducto
			where d.IdPedido = @IdPedido;
		end
	commit;

	exec Pedido_Obtener @IdPedido;
end;
go

-- el cliente solo puede anular su propio pedido y mientras siga Pendiente
create or alter procedure Pedido_AnularCliente
	@IdPedido int,
	@IdCliente int
as
begin
	set nocount on;

	if not exists(select 1 from Pedidos where IdPedido = @IdPedido and IdCliente = @IdCliente)
		throw 50001, N'El pedido no existe.', 1;

	if not exists(select 1 from Pedidos where IdPedido = @IdPedido and Estado = 'Pendiente')
		throw 50001, N'Solo puedes anular un pedido mientras esta Pendiente.', 1;

	exec Pedido_CambiarEstado @IdPedido, N'Anulado';
end;
go

----------------------Procedimientos almacenados: garantias----------------------------------------

create or alter procedure Garantia_Registrar
	@IdPedido int,
	@IdProducto int,
	@IdCliente int,
	@Motivo nvarchar(300)
as
begin
	set nocount on;

	declare @estado nvarchar(12), @fechaEntrega datetime, @meses int, @vence datetime;

	select @estado = Estado, @fechaEntrega = FechaEntrega
	from Pedidos
	where IdPedido = @IdPedido and IdCliente = @IdCliente;

	if @estado is null
		throw 50001, N'El pedido no existe.', 1;

	if @estado <> 'Entregado'
		throw 50001, N'Solo se puede reclamar garantia de un pedido entregado.', 1;

	select @meses = p.MesesGarantia
	from PedidoDetalle d
	inner join Productos p on p.IdProducto = d.IdProducto
	where d.IdPedido = @IdPedido and d.IdProducto = @IdProducto;

	if @meses is null
		throw 50001, N'Ese producto no esta en el pedido.', 1;

	if @meses = 0
		throw 50001, N'Este producto no tiene garantia.', 1;

	set @vence = dateadd(month, @meses, @fechaEntrega);

	if getdate() > @vence
	begin
		declare @mensaje nvarchar(200) = N'La garantia de este producto vencio el ' + format(@vence, 'dd/MM/yyyy') + N'.';
		throw 50001, @mensaje, 1;
	end

	if exists(select 1 from Garantias where IdPedido = @IdPedido and IdProducto = @IdProducto and Estado = 'Pendiente')
		throw 50001, N'Ya tienes un reclamo pendiente para este producto.', 1;

	insert into Garantias (IdPedido, IdProducto, Motivo)
	output inserted.IdGarantia, inserted.IdPedido, inserted.IdProducto, inserted.Fecha,
		inserted.Motivo, inserted.Estado
	values (@IdPedido, @IdProducto, @Motivo);
end;
go

create or alter procedure Garantia_Listar
	@Estado nvarchar(10) = null,
	@Pagina int = 1,
	@TamPagina int = 10
as
begin
	set nocount on;

	select g.IdGarantia, g.IdPedido, g.IdProducto, p.Nombre as Producto, u.Nombres as Cliente,
		g.Fecha, g.Motivo, g.Estado, g.Observacion, g.FechaEvaluacion, p.Stock,
		count(*) over() as TotalRegistros
	from Garantias g
	inner join Productos p on p.IdProducto = g.IdProducto
	inner join Pedidos pe on pe.IdPedido = g.IdPedido
	inner join Clientes c on c.IdCliente = pe.IdCliente
	inner join Usuarios u on u.IdUsuario = c.IdUsuario
	where (@Estado is null or g.Estado = @Estado)
	order by case when g.Estado = 'Pendiente' then 0 else 1 end, g.Fecha desc
	offset (@Pagina - 1) * @TamPagina rows
	fetch next @TamPagina rows only;
end;
go

create or alter procedure Garantia_ListarPorCliente
	@IdCliente int
as
begin
	set nocount on;

	select g.IdGarantia, g.IdPedido, g.IdProducto, p.Nombre as Producto, g.Fecha, g.Motivo, g.Estado,
		g.Observacion, g.FechaEvaluacion
	from Garantias g
	inner join Productos p on p.IdProducto = g.IdProducto
	inner join Pedidos pe on pe.IdPedido = g.IdPedido
	where pe.IdCliente = @IdCliente
	order by g.Fecha desc;
end;
go

-- si se aprueba, se entrega un producto nuevo de reemplazo y se descuenta 1 del stock
create or alter procedure Garantia_Evaluar
	@IdGarantia int,
	@Estado nvarchar(10),
	@Observacion nvarchar(300) = null
as
begin
	set nocount on;
	set xact_abort on;

	declare @actual nvarchar(10), @IdProducto int;

	select @actual = Estado, @IdProducto = IdProducto
	from Garantias
	where IdGarantia = @IdGarantia;

	if @actual is null
		throw 50001, N'El reclamo no existe.', 1;

	if @actual <> 'Pendiente'
		throw 50001, N'Este reclamo ya fue evaluado.', 1;

	if @Estado not in('Aprobada','Rechazada')
		throw 50001, N'El resultado debe ser Aprobada o Rechazada.', 1;

	if @Estado = 'Rechazada' and (@Observacion is null or trim(@Observacion) = '')
		throw 50001, N'Para rechazar un reclamo hay que indicar el motivo.', 1;

	begin tran;
		if @Estado = 'Aprobada'
		begin
			update Productos
			set Stock = Stock - 1
			where IdProducto = @IdProducto and Stock > 0;

			if @@ROWCOUNT = 0
			begin
				rollback;
				throw 50001, N'No hay stock para entregar el reemplazo.', 1;
			end
		end

		update Garantias
		set
			Estado = @Estado,
			Observacion = @Observacion,
			FechaEvaluacion = getdate()
		where IdGarantia = @IdGarantia;
	commit;

	select IdGarantia, IdPedido, IdProducto, Fecha, Motivo, Estado, Observacion, FechaEvaluacion
	from Garantias
	where IdGarantia = @IdGarantia;
end;
go

----------------------Procedimientos almacenados: inventario (los usa el servicio gRPC)----------------------------------------

create or alter procedure Inventario_Listar
	@Texto nvarchar(60) = null,
	@SoloBajo bit = 0
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, c.Nombre as Categoria, m.Nombre as Marca, p.Stock, p.StockMinimo
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.Activo = 1
	  and (@Texto is null or p.Nombre like '%' + @Texto + '%' or p.Codigo like '%' + @Texto + '%')
	  and (@SoloBajo = 0 or p.Stock <= p.StockMinimo)
	order by p.Nombre;
end;
go

create or alter procedure Inventario_Obtener
	@IdProducto int
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, c.Nombre as Categoria, m.Nombre as Marca, p.Stock, p.StockMinimo
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.IdProducto = @IdProducto and p.Activo = 1;
end;
go

create or alter procedure Inventario_Kardex
	@IdProducto int
as
begin
	set nocount on;

	select IdMovimiento, IdProducto, Fecha, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario
	from MovimientosInventario
	where IdProducto = @IdProducto
	order by Fecha desc, IdMovimiento desc;
end;
go

-- ingreso por compra o devolucion, salida por merma o ajuste; nunca deja el stock en negativo
create or alter procedure Inventario_Registrar
	@IdProducto int,
	@Tipo nvarchar(7),
	@Cantidad int,
	@Motivo nvarchar(150),
	@Usuario nvarchar(100)
as
begin
	set nocount on;
	set xact_abort on;

	if not exists(select 1 from Productos where IdProducto = @IdProducto and Activo = 1)
		throw 50001, N'El producto no existe.', 1;

	begin tran;
		declare @stock int;

		select @stock = Stock from Productos with (updlock, holdlock) where IdProducto = @IdProducto;

		if @Tipo = 'Salida' and @stock < @Cantidad
		begin
			rollback;
			declare @mensaje nvarchar(200) = N'No hay stock suficiente, quedan ' + cast(@stock as nvarchar(10)) + N'.';
			throw 50001, @mensaje, 1;
		end

		declare @nuevo int = case when @Tipo = 'Ingreso' then @stock + @Cantidad else @stock - @Cantidad end;

		update Productos set Stock = @nuevo where IdProducto = @IdProducto;

		insert into MovimientosInventario (IdProducto, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario)
		values (@IdProducto, @Tipo, @Cantidad, @stock, @nuevo, @Motivo, @Usuario);

		declare @IdMovimiento int = scope_identity();
	commit;

	select IdMovimiento, IdProducto, Fecha, Tipo, Cantidad, StockAnterior, StockNuevo, Motivo, Usuario
	from MovimientosInventario
	where IdMovimiento = @IdMovimiento;
end;
go

----------------------Procedimientos almacenados: reportes----------------------------------------

create or alter procedure Reporte_StockBajo
	@IdCategoria int = null
as
begin
	set nocount on;

	select p.IdProducto, p.Codigo, p.Nombre, c.Nombre as Categoria, m.Nombre as Marca,
		p.Stock, p.StockMinimo, p.StockMinimo - p.Stock as Faltante
	from Productos p
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	inner join Marcas m on m.IdMarca = p.IdMarca
	where p.Activo = 1
	  and p.Stock <= p.StockMinimo
	  and (@IdCategoria is null or p.IdCategoria = @IdCategoria)
	order by p.Stock, p.Nombre;
end;
go

create or alter procedure Reporte_Garantias
	@Desde date = null,
	@Hasta date = null
as
begin
	set nocount on;

	select p.IdProducto, p.Nombre as Producto, c.Nombre as Categoria,
		count(*) as TotalReclamos,
		sum(case when g.Estado = 'Aprobada' then 1 else 0 end) as Aprobadas,
		sum(case when g.Estado = 'Rechazada' then 1 else 0 end) as Rechazadas,
		sum(case when g.Estado = 'Pendiente' then 1 else 0 end) as Pendientes
	from Garantias g
	inner join Productos p on p.IdProducto = g.IdProducto
	inner join Categorias c on c.IdCategoria = p.IdCategoria
	where (@Desde is null or g.Fecha >= @Desde)
	  and (@Hasta is null or g.Fecha < dateadd(day, 1, @Hasta))
	group by p.IdProducto, p.Nombre, c.Nombre
	order by TotalReclamos desc, p.Nombre;
end;
go

create or alter procedure Dashboard_Resumen
as
begin
	set nocount on;

	select
		(select count(*) from Pedidos where cast(Fecha as date) = cast(getdate() as date)) as PedidosHoy,
		(select count(*) from Pedidos where Estado = 'Pendiente') as PedidosPendientes,
		(select count(*) from Garantias where Estado = 'Pendiente') as GarantiasPendientes,
		(select count(*) from Productos where Activo = 1 and Stock <= StockMinimo) as ProductosStockBajo,
		(select isnull(sum(Total), 0) from Pedidos
			where Estado <> 'Anulado'
			  and year(Fecha) = year(getdate()) and month(Fecha) = month(getdate())) as VentasMes;
end;
go
