# RepuestosTech

Tienda en linea de repuestos y accesorios tecnologicos. Proyecto final de Desarrollo de Servicios Web I, Cibertec.

El cliente elige la marca y el modelo de su equipo y ve solo los repuestos compatibles, arma su carrito y hace el pedido. El personal confirma, despacha y entrega los pedidos, y atiende los reclamos de garantia.

## Proyectos

| proyecto | que es |
|---|---|
| `RepuestosTech.Api` | Web API .NET 10, ADO.NET con procedimientos almacenados, Swagger |
| `RepuestosTech.Grpc` | servicio gRPC de inventario: stock, kardex y movimientos de ingreso o salida |
| `RepuestosTech.Web` | ASP.NET Core MVC, consume el API con `IHttpClientFactory` y el gRPC con `Inventario.InventarioClient`, login con sesion |
| `Script/BDREPUESTOSTECH.sql` | base de datos SQL Server con tablas, datos de prueba y procedimientos |
| `RepuestosTech.postman_collection.json` | pruebas del API ordenadas por modulo |

## Como ejecutarlo

1. Ejecutar `Script/BDREPUESTOSTECH.sql` en SQL Server, crea la base `BDREPUESTOSTECH`.
2. Revisar la cadena `RepuestosTech` en `RepuestosTech.Api/appsettings.json` y en `RepuestosTech.Grpc/appsettings.json`, por defecto apuntan a `.\SQLEXPRESS` con autenticacion de Windows.
3. Iniciar los tres proyectos a la vez (en Visual Studio: propiedades de la solucion, proyectos de inicio multiples).
   - API: http://localhost:5244/swagger
   - gRPC: http://localhost:5180 (solo HTTP/2, lo usa la Web)
   - Web: http://localhost:5062

## Usuarios de prueba

| rol | correo | clave |
|---|---|---|
| administrador | admin@repuestostech.pe | Admin123 |
| almacen | almacen@repuestostech.pe | Almacen123 |
| cliente | cliente1@gmail.com | Cliente123 |

Tambien hay `cliente2@gmail.com` a `cliente4@gmail.com` con la misma clave, y cualquiera puede crear su cuenta de cliente desde el login.

## Modulos

- Mantenimientos de productos, categorias, marcas, modelos de equipo y usuarios.
- Catalogo filtrado por modelo de equipo, carrito en sesion y registro del pedido con transaccion.
- Flujo del pedido: Pendiente, Confirmado, Despachado, Entregado o Anulado (al anular vuelve el stock).
- Reclamos de garantia dentro de los meses de garantia de cada producto.
- Inventario por gRPC: stock de cada producto, kardex y registro de ingresos o salidas. Las ventas y anulaciones tambien quedan en el kardex.
- Dashboard y reportes de pedidos por fechas, stock bajo y garantias por producto.
