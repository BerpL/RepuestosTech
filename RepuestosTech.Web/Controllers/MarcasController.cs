using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

[Rol("Administrador")]
public class MarcasController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index()
    {
        var lista = await _client.GetFromJsonAsync<List<Marca>>("Marcas") ?? new List<Marca>();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear() => View("Formulario", new Marca());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Marca marca)
    {
        if (!ModelState.IsValid) return View("Formulario", marca);

        var respuesta = await _client.PostAsJsonAsync("Marcas", marca);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View("Formulario", marca);
        }

        TempData["Mensaje"] = "Marca registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var respuesta = await _client.GetAsync("Marcas/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        return View("Formulario", await respuesta.Content.ReadFromJsonAsync<Marca>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Marca marca)
    {
        if (!ModelState.IsValid) return View("Formulario", marca);

        var respuesta = await _client.PutAsJsonAsync("Marcas/" + marca.IdMarca, marca);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View("Formulario", marca);
        }

        TempData["Mensaje"] = await LeerMensaje(respuesta);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var respuesta = await _client.DeleteAsync("Marcas/" + id);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
