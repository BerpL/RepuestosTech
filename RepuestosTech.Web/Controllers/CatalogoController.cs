using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Cliente")]
public class CatalogoController(IHttpClientFactory factory) : BaseController(factory)
{
    //El cliente elige su equipo (marca y modelo) y ve solo los repuestos que le sirven
    public async Task<IActionResult> Index(string? texto, int? idCategoria, int? idMarca, int? idModelo, int pagina = 1)
    {
        string url = "Productos/catalogo?pagina=" + pagina + "&tamPagina=9";
        if (!string.IsNullOrWhiteSpace(texto)) url += "&texto=" + Uri.EscapeDataString(texto);
        if (idCategoria is not null) url += "&idCategoria=" + idCategoria;
        if (idModelo is not null) url += "&idModelo=" + idModelo;

        var resultado = await _client.GetFromJsonAsync<Paginado<ProductoCatalogo>>(url) ?? new Paginado<ProductoCatalogo>();
        var categorias = await _client.GetFromJsonAsync<List<Categoria>>("Categorias") ?? new List<Categoria>();
        var marcas = await _client.GetFromJsonAsync<List<Marca>>("Marcas") ?? new List<Marca>();

        ViewBag.Categorias = new SelectList(categorias, "IdCategoria", "Nombre", idCategoria);
        ViewBag.Marcas = new SelectList(marcas, "IdMarca", "Nombre", idMarca);
        ViewBag.Texto = texto;
        ViewBag.IdMarca = idMarca;
        ViewBag.IdModelo = idModelo;
        ViewBag.Paginacion = new Paginacion
        {
            Pagina = resultado.Pagina,
            TotalPaginas = resultado.TotalPaginas,
            TotalRegistros = resultado.TotalRegistros,
            Filtros = new()
            {
                ["texto"] = texto ?? "",
                ["idCategoria"] = idCategoria?.ToString() ?? "",
                ["idMarca"] = idMarca?.ToString() ?? "",
                ["idModelo"] = idModelo?.ToString() ?? ""
            }
        };

        return View(resultado.Items);
    }

    //AJAX: modelos de la marca elegida para llenar el segundo combo
    [HttpGet]
    public async Task<IActionResult> Modelos(int idMarca)
    {
        var modelos = await _client.GetFromJsonAsync<List<ModeloEquipo>>("ModelosEquipo?idMarca=" + idMarca) ?? new List<ModeloEquipo>();
        return Json(modelos.Select(m => new { m.IdModelo, m.Nombre, m.Tipo }));
    }

    //AJAX: ficha del producto con sus equipos compatibles
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var respuesta = await _client.GetAsync("Productos/" + id);

        if (!respuesta.IsSuccessStatusCode)
            return NotFound(new { mensaje = await LeerMensaje(respuesta) });

        var p = await respuesta.Content.ReadFromJsonAsync<Producto>();
        return Json(new
        {
            p!.IdProducto,
            p.Codigo,
            p.Nombre,
            p.Categoria,
            p.Marca,
            p.Precio,
            p.Stock,
            p.MesesGarantia,
            Compatibles = p.Compatibles.Select(c => c.NombreCompleto)
        });
    }
}
