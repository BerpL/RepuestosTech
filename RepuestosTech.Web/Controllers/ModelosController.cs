using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//Modelos de equipo (laptops, celulares) para la compatibilidad de los repuestos
[Rol("Administrador")]
public class ModelosController(IHttpClientFactory factory) : BaseController(factory)
{
    private async Task CargarMarcas(int seleccionada = 0)
    {
        var marcas = await _client.GetFromJsonAsync<List<Marca>>("Marcas") ?? new List<Marca>();
        ViewBag.Marcas = new SelectList(marcas, "IdMarca", "Nombre", seleccionada);
        ViewBag.Tipos = new SelectList(new[] { "Laptop", "Celular", "PC", "Tablet" });
    }

    public async Task<IActionResult> Index(int? idMarca)
    {
        string url = idMarca is null ? "ModelosEquipo" : "ModelosEquipo?idMarca=" + idMarca;
        var lista = await _client.GetFromJsonAsync<List<ModeloEquipo>>(url) ?? new List<ModeloEquipo>();

        await CargarMarcas(idMarca ?? 0);
        ViewBag.IdMarca = idMarca;
        return View(lista);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarMarcas();
        return View("Formulario", new ModeloEquipo());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ModeloEquipo modelo)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _client.PostAsJsonAsync("ModelosEquipo", modelo);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Modelo registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        await CargarMarcas(modelo.IdMarca);
        return View("Formulario", modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var respuesta = await _client.GetAsync("ModelosEquipo/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        var modelo = await respuesta.Content.ReadFromJsonAsync<ModeloEquipo>();
        await CargarMarcas(modelo!.IdMarca);
        return View("Formulario", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(ModeloEquipo modelo)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _client.PutAsJsonAsync("ModelosEquipo/" + modelo.IdModelo, modelo);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = await LeerMensaje(respuesta);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        await CargarMarcas(modelo.IdMarca);
        return View("Formulario", modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var respuesta = await _client.DeleteAsync("ModelosEquipo/" + id);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
