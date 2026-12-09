using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class AuthController(UsuarioRepository repositorio) : ControllerBase
{
    [HttpPost("login")] //api/auth/login
    public async Task<IActionResult> Login(LoginRequest login)
    {
        var usuario = await repositorio.Validar(login);

        return usuario is null
            ? Unauthorized(new { mensaje = "Correo o clave incorrectos." })
            : Ok(usuario);
    }

    [HttpPost("registro")] //api/auth/registro
    public async Task<IActionResult> Registro(RegistroClienteRequest registro)
    {
        var usuario = await repositorio.RegistrarCliente(registro);

        return StatusCode(StatusCodes.Status201Created, usuario);
    }
}
