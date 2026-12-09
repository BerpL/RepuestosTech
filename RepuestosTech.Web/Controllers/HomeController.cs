using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

public class HomeController(IHttpClientFactory factory) : BaseController(factory)
{
    //Dashboard del administrador y de almacen
    [Rol("Administrador", "Almacen")]
    public async Task<IActionResult> Index()
    {
        var resumen = await _client.GetFromJsonAsync<Dashboard>("Reportes/dashboard");
        var pendientes = await _client.GetFromJsonAsync<PedidosPaginado>("Pedidos?estado=Pendiente&tamPagina=5");
        var stockBajo = await _client.GetFromJsonAsync<List<StockBajo>>("Reportes/stock-bajo");

        ViewBag.Pendientes = pendientes?.Items ?? new List<PedidoResumen>();
        ViewBag.StockBajo = (stockBajo ?? new List<StockBajo>()).Take(5).ToList();

        return View(resumen);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
