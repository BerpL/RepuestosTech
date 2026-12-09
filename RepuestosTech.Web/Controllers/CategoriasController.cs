using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Administrador")]
public class CategoriasController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index()
    {
        var lista = await _client.GetFromJsonAsync<List<Categoria>>("Categorias") ?? new List<Categoria>();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear() => View("Formulario", new Categoria());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Categoria categoria)
    {
        if (!ModelState.IsValid) return View("Formulario", categoria);

        var respuesta = await _client.PostAsJsonAsync("Categorias", categoria);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View("Formulario", categoria);
        }

        TempData["Mensaje"] = "Categoria registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var respuesta = await _client.GetAsync("Categorias/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        return View("Formulario", await respuesta.Content.ReadFromJsonAsync<Categoria>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Categoria categoria)
    {
        if (!ModelState.IsValid) return View("Formulario", categoria);

        var respuesta = await _client.PutAsJsonAsync("Categorias/" + categoria.IdCategoria, categoria);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View("Formulario", categoria);
        }

        TempData["Mensaje"] = await LeerMensaje(respuesta);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var respuesta = await _client.DeleteAsync("Categorias/" + id);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
