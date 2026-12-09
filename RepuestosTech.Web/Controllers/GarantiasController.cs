using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//El tecnico de almacen revisa los reclamos y los aprueba o rechaza
[Rol("Administrador", "Almacen")]
public class GarantiasController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index(string? estado = "Pendiente", int pagina = 1)
    {
        string url = "Garantias?pagina=" + pagina + "&tamPagina=10";
        if (!string.IsNullOrEmpty(estado)) url += "&estado=" + estado;

        var resultado = await _client.GetFromJsonAsync<Paginado<Garantia>>(url) ?? new Paginado<Garantia>();

        ViewBag.Estado = estado;
        ViewBag.Paginacion = new Paginacion
        {
            Pagina = resultado.Pagina,
            TotalPaginas = resultado.TotalPaginas,
            TotalRegistros = resultado.TotalRegistros,
            Filtros = new() { ["estado"] = estado ?? "" }
        };

        return View(resultado.Items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Evaluar(int id, EvaluacionRequest evaluacion)
    {
        var respuesta = await _client.PutAsJsonAsync("Garantias/" + id + "/evaluar", evaluacion);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
