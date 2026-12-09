using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Cliente")]
public class MisPedidosController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index()
    {
        var lista = await _client.GetFromJsonAsync<List<PedidoResumen>>("Pedidos/cliente/" + IdCliente) ?? new List<PedidoResumen>();
        return View(lista);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var respuesta = await _client.GetAsync("Pedidos/" + id);
        var pedido = respuesta.IsSuccessStatusCode ? await respuesta.Content.ReadFromJsonAsync<Pedido>() : null;

        //Un cliente no puede ver pedidos de otro
        if (pedido is null || pedido.IdCliente != IdCliente)
        {
            TempData["Error"] = "El pedido no existe.";
            return RedirectToAction(nameof(Index));
        }

        return View(pedido);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id)
    {
        var respuesta = await _client.PutAsJsonAsync("Pedidos/" + id + "/anular", new AnularRequest { IdCliente = IdCliente });

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Detalle), new { id });
    }
}
