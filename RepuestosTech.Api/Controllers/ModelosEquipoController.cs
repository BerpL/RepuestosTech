using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ModelosEquipoController(ModeloEquipoRepository repositorio) : ControllerBase
{
    [HttpGet] //api/modelosequipo?idMarca=1
    public async Task<IActionResult> Listar(int? idMarca) => Ok(await repositorio.Listar(idMarca));

    [HttpGet("{id:int}")] //api/modelosequipo/1
    public async Task<IActionResult> Obtener(int id)
    {
        var modelo = await repositorio.Obtener(id);

        return modelo is null ? NotFound(new { mensaje = "No existe el modelo " + id }) : Ok(modelo);
    }

    [HttpPost] //api/modelosequipo
    public async Task<IActionResult> Registrar(ModeloEquipo modelo)
    {
        int id = await repositorio.Registrar(modelo);

        return CreatedAtAction(nameof(Obtener), new { id }, await repositorio.Obtener(id));
    }

    [HttpPut("{id:int}")] //api/modelosequipo/1
    public async Task<IActionResult> Actualizar(int id, ModeloEquipo modelo)
    {
        int filas = await repositorio.Actualizar(id, modelo);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el modelo " + id })
            : Ok(new { mensaje = "Modelo actualizado correctamente." });
    }

    [HttpDelete("{id:int}")] //api/modelosequipo/1
    public async Task<IActionResult> Eliminar(int id)
    {
        int filas = await repositorio.Eliminar(id);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el modelo " + id })
            : Ok(new { mensaje = "Modelo eliminado correctamente." });
    }
}
