using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//Usuarios del personal, los clientes se registran solos
[Rol("Administrador")]
public class UsuariosController(IHttpClientFactory factory) : BaseController(factory)
{
    public async Task<IActionResult> Index()
    {
        var lista = await _client.GetFromJsonAsync<List<Usuario>>("Usuarios") ?? new List<Usuario>();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Crear() => View("Formulario", new UsuarioForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(UsuarioForm usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Clave))
            ModelState.AddModelError(nameof(usuario.Clave), "Ingrese la clave.");

        if (ModelState.IsValid)
        {
            var respuesta = await _client.PostAsJsonAsync("Usuarios", usuario);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Usuario " + usuario.Correo + " registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        return View("Formulario", usuario);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var respuesta = await _client.GetAsync("Usuarios/" + id);

        if (!respuesta.IsSuccessStatusCode)
        {
            TempData["Error"] = await LeerMensaje(respuesta);
            return RedirectToAction(nameof(Index));
        }

        var u = await respuesta.Content.ReadFromJsonAsync<Usuario>();
        return View("Formulario", new UsuarioForm { IdUsuario = u!.IdUsuario, Nombres = u.Nombres, Correo = u.Correo, Rol = u.Rol });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(UsuarioForm usuario)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _client.PutAsJsonAsync("Usuarios/" + usuario.IdUsuario, usuario);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = await LeerMensaje(respuesta);
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", await LeerMensaje(respuesta));
        }

        return View("Formulario", usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        //No se puede borrar el usuario con el que se inicio sesion
        if (id == IdUsuario)
        {
            TempData["Error"] = "No puedes eliminar tu propio usuario.";
            return RedirectToAction(nameof(Index));
        }

        var respuesta = await _client.DeleteAsync("Usuarios/" + id);

        if (respuesta.IsSuccessStatusCode)
            TempData["Mensaje"] = await LeerMensaje(respuesta);
        else
            TempData["Error"] = await LeerMensaje(respuesta);

        return RedirectToAction(nameof(Index));
    }
}
