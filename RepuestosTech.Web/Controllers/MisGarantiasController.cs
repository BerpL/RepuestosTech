using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Cliente")]
public class MisGarantiasController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index()
    {
        var lista = await _client.GetFromJsonAsync<List<Garantia>>("Garantias/cliente/" + IdCliente) ?? new List<Garantia>();
        return View(lista);
    }

    [HttpGet]
    public async Task<IActionResult> Crear(int idPedido, int idProducto)
    {
        if (!await CargarProducto(idPedido, idProducto))
        {
            TempData["Error"] = "Ese producto no esta en tus pedidos.";
            return RedirectToAction("Index", "MisPedidos");
        }

        return View(new GarantiaRequest { IdPedido = idPedido, IdProducto = idProducto, IdCliente = IdCliente });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(GarantiaRequest garantia)
    {
        //El cliente siempre es el de la sesion, no el que venga en el formulario
        garantia.IdCliente = IdCliente;

        if (ModelState.IsValid)
        {
            var respuesta = await _client.PostAsJsonAsync("Garantias", garantia);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = await LeerMensaje(respuesta);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        await CargarProducto(garantia.IdPedido, garantia.IdProducto);
        return View(garantia);
    }

    //Datos del producto reclamado para mostrarlos en el formulario
    private async Task<bool> CargarProducto(int idPedido, int idProducto)
    {
        var respuesta = await _client.GetAsync("Pedidos/" + idPedido);
        if (!respuesta.IsSuccessStatusCode) return false;

        var pedido = await respuesta.Content.ReadFromJsonAsync<Pedido>();
        var detalle = pedido?.Detalle.FirstOrDefault(d => d.IdProducto == idProducto);
        if (pedido is null || pedido.IdCliente != IdCliente || detalle is null) return false;

        ViewBag.Detalle = detalle;
        return true;
    }
}
