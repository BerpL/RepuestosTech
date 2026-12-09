using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//Gestion de pedidos: confirmar, despachar, entregar o anular
[Rol("Administrador", "Almacen")]
public class PedidosController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index(string? estado, DateTime? desde, DateTime? hasta, int pagina = 1)
    {
        if (desde > hasta)
        {
            TempData["Error"] = "La fecha desde no puede ser mayor que la fecha hasta.";
            hasta = null;
        }

        string url = "Pedidos?pagina=" + pagina + "&tamPagina=10";
        if (!string.IsNullOrEmpty(estado)) url += "&estado=" + estado;
        if (desde is not null) url += "&desde=" + desde.Value.ToString("yyyy-MM-dd");
        if (hasta is not null) url += "&hasta=" + hasta.Value.ToString("yyyy-MM-dd");

        var resultado = await _client.GetFromJsonAsync<PedidosPaginado>(url) ?? new PedidosPaginado();

        ViewBag.Estado = estado;
        ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
        ViewBag.Paginacion = new Paginacion
        {
            Pagina = resultado.Pagina,
            TotalPaginas = resultado.TotalPaginas,
            TotalRegistros = resultado.TotalRegistros,
            Filtros = new() { ["estado"] = estado ?? "", ["desde"] = ViewBag.Desde ?? "", ["hasta"] = ViewBag.Hasta ?? "" }
        };

        return View(resultado.Items);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var respuesta = await _client.GetAsync("Pedidos/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        return View(await respuesta.Content.ReadFromJsonAsync<Pedido>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string estado)
    {
        var respuesta = await _client.PutAsJsonAsync("Pedidos/" + id + "/estado", new CambioEstadoRequest { Estado = estado });

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Detalle), new { id });
    }
}
