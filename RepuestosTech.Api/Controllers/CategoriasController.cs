using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class CategoriasController(CategoriaRepository repositorio) : ControllerBase
{
    [HttpGet] //api/categorias
    public async Task<IActionResult> Listar() => Ok(await repositorio.Listar());

    [HttpGet("{id:int}")] //api/categorias/1
    public async Task<IActionResult> Obtener(int id)
    {
        var categoria = await repositorio.Obtener(id);

        return categoria is null ? NotFound(new { mensaje = "No existe la categoria " + id }) : Ok(categoria);
    }

    [HttpPost] //api/categorias
    public async Task<IActionResult> Registrar(Categoria categoria)
    {
        var nueva = await repositorio.Registrar(categoria);

        return CreatedAtAction(nameof(Obtener), new { id = nueva.IdCategoria }, nueva);
    }

    [HttpPut("{id:int}")] //api/categorias/1
    public async Task<IActionResult> Actualizar(int id, Categoria categoria)
    {
        int filas = await repositorio.Actualizar(id, categoria);

        return filas == 0
            ? NotFound(new { mensaje = "No existe la categoria " + id })
            : Ok(new { mensaje = "Categoria actualizada correctamente." });
    }

    [HttpDelete("{id:int}")] //api/categorias/1
    public async Task<IActionResult> Eliminar(int id)
    {
        int filas = await repositorio.Eliminar(id);

        return filas == 0
            ? NotFound(new { mensaje = "No existe la categoria " + id })
            : Ok(new { mensaje = "Categoria eliminada correctamente." });
    }
}
