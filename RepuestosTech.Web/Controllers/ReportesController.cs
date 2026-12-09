using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Administrador", "Almacen")]
public class ReportesController(IHttpClientFactory factory) : BaseController(factory)
{
    //Pedidos por rango de fechas y estado, con el monto total vendido
    public async Task<IActionResult> Pedidos(string? estado, DateTime? desde, DateTime? hasta, int pagina = 1)
    {
        //Por defecto el mes actual
        desde ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        hasta ??= DateTime.Today;

        if (desde > hasta)
        {
            TempData["Error"] = "La fecha desde no puede ser mayor que la fecha hasta.";
            hasta = desde;
        }

        string url = "Reportes/pedidos?pagina=" + pagina + "&tamPagina=10"
                   + "&desde=" + desde.Value.ToString("yyyy-MM-dd") + "&hasta=" + hasta.Value.ToString("yyyy-MM-dd");
        if (!string.IsNullOrEmpty(estado)) url += "&estado=" + estado;

        var resultado = await _client.GetFromJsonAsync<PedidosPaginado>(url) ?? new PedidosPaginado();

        ViewBag.Estado = estado;
        ViewBag.Desde = desde.Value.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta.Value.ToString("yyyy-MM-dd");
        ViewBag.MontoTotal = resultado.MontoTotal;
        ViewBag.Paginacion = new Paginacion
        {
            Accion = nameof(Pedidos),
            Pagina = resultado.Pagina,
            TotalPaginas = resultado.TotalPaginas,
            TotalRegistros = resultado.TotalRegistros,
            Filtros = new() { ["estado"] = estado ?? "", ["desde"] = ViewBag.Desde, ["hasta"] = ViewBag.Hasta }
        };

        return View(resultado.Items);
    }

    public async Task<IActionResult> StockBajo(int? idCategoria)
    {
        string url = "Reportes/stock-bajo" + (idCategoria is null ? "" : "?idCategoria=" + idCategoria);
        var lista = await _client.GetFromJsonAsync<List<StockBajo>>(url) ?? new List<StockBajo>();

        var categorias = await _client.GetFromJsonAsync<List<Categoria>>("Categorias") ?? new List<Categoria>();
        ViewBag.Categorias = new SelectList(categorias, "IdCategoria", "Nombre", idCategoria);

        return View(lista);
    }

    public async Task<IActionResult> Garantias(DateTime? desde, DateTime? hasta)
    {
        string url = "Reportes/garantias";
        var filtros = new List<string>();
        if (desde is not null) filtros.Add("desde=" + desde.Value.ToString("yyyy-MM-dd"));
        if (hasta is not null) filtros.Add("hasta=" + hasta.Value.ToString("yyyy-MM-dd"));
        if (filtros.Count > 0) url += "?" + string.Join("&", filtros);

        var respuesta = await _client.GetAsync(url);
        var lista = new List<GarantiaPorProducto>();

        if (respuesta.IsSuccessStatusCode)
            lista = await respuesta.Content.ReadFromJsonAsync<List<GarantiaPorProducto>>() ?? lista;
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
        return View(lista);
    }
}
