using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Administrador")]
public class ProductosController(IHttpClientFactory factory) : BaseController(factory)
{
    private async Task CargarCombos(ProductoForm? producto = null)
    {
        var categorias = await _client.GetFromJsonAsync<List<Categoria>>("Categorias") ?? new List<Categoria>();
        var marcas = await _client.GetFromJsonAsync<List<Marca>>("Marcas") ?? new List<Marca>();
        var modelos = await _client.GetFromJsonAsync<List<ModeloEquipo>>("ModelosEquipo") ?? new List<ModeloEquipo>();

        ViewBag.Categorias = new SelectList(categorias, "IdCategoria", "Nombre", producto?.IdCategoria);
        ViewBag.Marcas = new SelectList(marcas, "IdMarca", "Nombre", producto?.IdMarca);
        ViewBag.Modelos = modelos;
    }

    public async Task<IActionResult> Index(string? texto, int? idCategoria, int pagina = 1)
    {
        string url = "Productos?pagina=" + pagina + "&tamPagina=10";
        if (!string.IsNullOrWhiteSpace(texto)) url += "&texto=" + Uri.EscapeDataString(texto);
        if (idCategoria is not null) url += "&idCategoria=" + idCategoria;

        var resultado = await _client.GetFromJsonAsync<Paginado<Producto>>(url) ?? new Paginado<Producto>();

        var categorias = await _client.GetFromJsonAsync<List<Categoria>>("Categorias") ?? new List<Categoria>();
        ViewBag.Categorias = new SelectList(categorias, "IdCategoria", "Nombre", idCategoria);
        ViewBag.Texto = texto;
        ViewBag.Paginacion = new Paginacion
        {
            Pagina = resultado.Pagina,
            TotalPaginas = resultado.TotalPaginas,
            TotalRegistros = resultado.TotalRegistros,
            Filtros = new() { ["texto"] = texto ?? "", ["idCategoria"] = idCategoria?.ToString() ?? "" }
        };

        return View(resultado.Items);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        var producto = new ProductoForm { MesesGarantia = 6, StockMinimo = 3 };
        await CargarCombos(producto);
        return View("Formulario", producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ProductoForm producto)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _client.PostAsJsonAsync("Productos", producto);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Producto " + producto.Codigo + " registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        await CargarCombos(producto);
        return View("Formulario", producto);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var respuesta = await _client.GetAsync("Productos/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        var p = await respuesta.Content.ReadFromJsonAsync<Producto>();
        var producto = new ProductoForm
        {
            IdProducto = p!.IdProducto,
            Codigo = p.Codigo,
            Nombre = p.Nombre,
            IdCategoria = p.IdCategoria,
            IdMarca = p.IdMarca,
            Precio = p.Precio,
            Stock = p.Stock,
            StockMinimo = p.StockMinimo,
            MesesGarantia = p.MesesGarantia,
            ImagenUrl = p.ImagenUrl,
            Modelos = p.Compatibles.Select(c => c.IdModelo).ToList()
        };

        await CargarCombos(producto);
        return View("Formulario", producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ProductoForm producto)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _client.PutAsJsonAsync("Productos/" + producto.IdProducto, producto);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = await LeerMensaje(respuesta);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        await CargarCombos(producto);
        return View("Formulario", producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var respuesta = await _client.DeleteAsync("Productos/" + id);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
