using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

public class CuentaController(IHttpClientFactory factory) : BaseController(factory)
{
    //La raiz del sitio abre el login
    public IActionResult Index() => RedirectToAction(nameof(Login));

    [HttpGet]
    public IActionResult Login()
    {
        //Si ya inicio sesion no tiene que ver el login otra vez
        if (HttpContext.Session.GetString("Rol") is string rol) return IrAlInicio(rol);

        return View(new LoginRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest login)
    {
        if (!ModelState.IsValid) return View(login);

        var respuesta = await _client.PostAsJsonAsync("Auth/login", login);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View(login);
        }

        var usuario = await respuesta.Content.ReadFromJsonAsync<UsuarioSesion>();
        GuardarSesion(usuario!);
        TempData["Entrada"] = true;

        return IrAlInicio(usuario!.Rol);
    }

    [HttpGet]
    public IActionResult Registro() => View(new RegistroClienteRequest());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroClienteRequest registro)
    {
        if (!ModelState.IsValid) return View(registro);

        var respuesta = await _client.PostAsJsonAsync("Auth/registro", registro);

        if (!respuesta.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", await LeerMensaje(respuesta));
            return View(registro);
        }

        var usuario = await respuesta.Content.ReadFromJsonAsync<UsuarioSesion>();
        GuardarSesion(usuario!);
        TempData["Entrada"] = true;
        TempData["Mensaje"] = "Bienvenido " + usuario!.Nombres + ", tu cuenta fue creada.";

        return IrAlInicio(usuario.Rol);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private void GuardarSesion(UsuarioSesion usuario)
    {
        HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
        HttpContext.Session.SetString("Nombres", usuario.Nombres);
        HttpContext.Session.SetString("Rol", usuario.Rol);

        if (usuario.IdCliente is int idCliente)
            HttpContext.Session.SetInt32("IdCliente", idCliente);
    }

    //El cliente entra al catalogo, el personal al dashboard
    private IActionResult IrAlInicio(string rol) =>
        rol == "Cliente" ? RedirectToAction("Index", "Catalogo") : RedirectToAction("Index", "Home");
}
