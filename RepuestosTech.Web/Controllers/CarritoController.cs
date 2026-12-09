using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//El carrito vive en la sesion, recien al confirmar se manda el pedido al API
[Rol("Cliente")]
public class CarritoController(IHttpClientFactory factory) : BaseController(factory)
{
    private const string Clave = "Carrito";

    private List<CarritoItem> ObtenerCarrito() =>
        HttpContext.Session.GetObjeto<List<CarritoItem>>(Clave) ?? new List<CarritoItem>();

    private void GuardarCarrito(List<CarritoItem> carrito) =>
        HttpContext.Session.SetObjeto(Clave, carrito);

    public async Task<IActionResult> Index()
    {
        var cliente = await _client.GetFromJsonAsync<Cliente>("Clientes/" + IdCliente);
        ViewBag.Direccion = cliente?.Direccion ?? "";

        return View(ObtenerCarrito());
    }

    //AJAX desde el catalogo, responde JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Agregar(int idProducto, int cantidad = 1)
    {
        var respuesta = await _client.GetAsync("Productos/" + idProducto);

        if (!respuesta.IsSuccessStatusCode)
            return BadRequest(new { mensaje = "El producto ya no esta disponible." });

        var producto = await respuesta.Content.ReadFromJsonAsync<Producto>();
        var carrito = ObtenerCarrito();
        var item = carrito.FirstOrDefault(c => c.IdProducto == idProducto);
        int nuevaCantidad = (item?.Cantidad ?? 0) + cantidad;

        if (nuevaCantidad > producto!.Stock)
            return BadRequest(new { mensaje = "Solo quedan " + producto.Stock + " unidades de " + producto.Nombre + "." });

        if (item is null)
        {
            carrito.Add(new CarritoItem
            {
                IdProducto = producto.IdProducto,
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Cantidad = cantidad,
                Stock = producto.Stock
            });
        }
        else
        {
            item.Cantidad = nuevaCantidad;
            item.Stock = producto.Stock;
        }

        GuardarCarrito(carrito);
        return Json(new { mensaje = producto.Nombre + " agregado al carrito.", cantidad = carrito.Sum(c => c.Cantidad) });
    }

    //AJAX desde el carrito al cambiar la cantidad
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Actualizar(int idProducto, int cantidad)
    {
        var carrito = ObtenerCarrito();
        var item = carrito.FirstOrDefault(c => c.IdProducto == idProducto);

        if (item is null) return BadRequest(new { mensaje = "El producto no esta en el carrito." });
        if (cantidad < 1) return BadRequest(new { mensaje = "La cantidad minima es 1." });
        if (cantidad > item.Stock) return BadRequest(new { mensaje = "Solo quedan " + item.Stock + " unidades." });

        item.Cantidad = cantidad;
        GuardarCarrito(carrito);

        return Json(new
        {
            subtotal = item.Subtotal,
            total = carrito.Sum(c => c.Subtotal),
            cantidad = carrito.Sum(c => c.Cantidad)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quitar(int idProducto)
    {
        var carrito = ObtenerCarrito();
        carrito.RemoveAll(c => c.IdProducto == idProducto);
        GuardarCarrito(carrito);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Vaciar()
    {
        HttpContext.Session.Remove(Clave);
        return RedirectToAction(nameof(Index));
    }

    //Se arma el pedido con lo del carrito, el API descuenta el stock en una transaccion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(string direccionEnvio)
    {
        var carrito = ObtenerCarrito();

        if (carrito.Count == 0)
        {
            TempData["Error"] = "Tu carrito esta vacio.";
            return RedirectToAction(nameof(Index));
        }

        var pedido = new PedidoRequest
        {
            IdCliente = IdCliente,
            DireccionEnvio = direccionEnvio,
            Detalle = carrito.Select(c => new ItemPedido { IdProducto = c.IdProducto, Cantidad = c.Cantidad }).ToList()
        };

        var respuesta = await _client.PostAsJsonAsync("Pedidos", pedido);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        var registrado = await respuesta.Content.ReadFromJsonAsync<Pedido>();
        HttpContext.Session.Remove(Clave);
        TempData["Mensaje"] = "Pedido N° " + registrado!.IdPedido + " registrado, te avisaremos cuando lo confirmemos.";

        return RedirectToAction("Detalle", "MisPedidos", new { id = registrado.IdPedido });
    }
}
