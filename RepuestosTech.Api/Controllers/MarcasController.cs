using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class MarcasController(MarcaRepository repositorio) : ControllerBase
{
    [HttpGet] //api/marcas
    public async Task<IActionResult> Listar() => Ok(await repositorio.Listar());

    [HttpGet("{id:int}")] //api/marcas/1
    public async Task<IActionResult> Obtener(int id)
    {
        var marca = await repositorio.Obtener(id);

        return marca is null ? NotFound(new { mensaje = "No existe la marca " + id }) : Ok(marca);
    }

    [HttpPost] //api/marcas
    public async Task<IActionResult> Registrar(Marca marca)
    {
        var nueva = await repositorio.Registrar(marca);

        return CreatedAtAction(nameof(Obtener), new { id = nueva.IdMarca }, nueva);
    }

    [HttpPut("{id:int}")] //api/marcas/1
    public async Task<IActionResult> Actualizar(int id, Marca marca)
    {
        int filas = await repositorio.Actualizar(id, marca);

        return filas == 0
            ? NotFound(new { mensaje = "No existe la marca " + id })
            : Ok(new { mensaje = "Marca actualizada correctamente." });
    }

    [HttpDelete("{id:int}")] //api/marcas/1
    public async Task<IActionResult> Eliminar(int id)
    {
        int filas = await repositorio.Eliminar(id);

        return filas == 0
            ? NotFound(new { mensaje = "No existe la marca " + id })
            : Ok(new { mensaje = "Marca eliminada correctamente." });
    }
}
