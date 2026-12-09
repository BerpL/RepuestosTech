using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class UsuariosController(UsuarioRepository repositorio) : ControllerBase
{
    [HttpGet] //api/usuarios
    public async Task<IActionResult> Listar() => Ok(await repositorio.Listar());

    [HttpGet("{id:int}")] //api/usuarios/1
    public async Task<IActionResult> Obtener(int id)
    {
        var usuario = await repositorio.Obtener(id);

        return usuario is null ? NotFound(new { mensaje = "No existe el usuario " + id }) : Ok(usuario);
    }

    [HttpPost] //api/usuarios
    public async Task<IActionResult> Registrar(UsuarioRequest usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Clave))
            return BadRequest(new { mensaje = "Ingrese la clave." });

        var nuevo = await repositorio.Registrar(usuario);

        return CreatedAtAction(nameof(Obtener), new { id = nuevo.IdUsuario }, nuevo);
    }

    [HttpPut("{id:int}")] //api/usuarios/1, si la clave va vacia no se cambia
    public async Task<IActionResult> Actualizar(int id, UsuarioRequest usuario)
    {
        int filas = await repositorio.Actualizar(id, usuario);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el usuario " + id })
            : Ok(new { mensaje = "Usuario actualizado correctamente." });
    }

    [HttpDelete("{id:int}")] //api/usuarios/1
    public async Task<IActionResult> Eliminar(int id)
    {
        int filas = await repositorio.Eliminar(id);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el usuario " + id })
            : Ok(new { mensaje = "Usuario eliminado correctamente." });
    }
}
