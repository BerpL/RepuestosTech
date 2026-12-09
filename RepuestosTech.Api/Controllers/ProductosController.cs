using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ProductosController(ProductoRepository repositorio) : ControllerBase
{
    [HttpGet] //api/productos?texto=ram&idCategoria=5&pagina=1&tamPagina=10
    public async Task<IActionResult> Listar(string? texto, int? idCategoria, int pagina = 1, int tamPagina = 10)
    {
        if (pagina < 1 || tamPagina < 1 || tamPagina > 50)
            return BadRequest(new { mensaje = "La pagina debe ser mayor a 0 y el tamano entre 1 y 50." });

        return Ok(await repositorio.Listar(texto, idCategoria, pagina, tamPagina));
    }

    [HttpGet("catalogo")] //api/productos/catalogo?idModelo=1&pagina=1&tamPagina=9
    public async Task<IActionResult> Catalogo(string? texto, int? idCategoria, int? idModelo, int pagina = 1, int tamPagina = 9)
    {
        if (pagina < 1 || tamPagina < 1 || tamPagina > 50)
            return BadRequest(new { mensaje = "La pagina debe ser mayor a 0 y el tamano entre 1 y 50." });

        return Ok(await repositorio.Catalogo(texto, idCategoria, idModelo, pagina, tamPagina));
    }

    [HttpGet("{id:int}")] //api/productos/1, incluye los modelos compatibles
    public async Task<IActionResult> Obtener(int id)
    {
        var producto = await repositorio.Obtener(id);

        return producto is null ? NotFound(new { mensaje = "No existe el producto " + id }) : Ok(producto);
    }

    [HttpPost] //api/productos
    public async Task<IActionResult> Registrar(ProductoRequest producto)
    {
        int id = await repositorio.Registrar(producto);

        return CreatedAtAction(nameof(Obtener), new { id }, await repositorio.Obtener(id));
    }

    [HttpPut("{id:int}")] //api/productos/1
    public async Task<IActionResult> Actualizar(int id, ProductoRequest producto)
    {
        int filas = await repositorio.Actualizar(id, producto);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el producto " + id })
            : Ok(new { mensaje = "Producto actualizado correctamente." });
    }

    [HttpDelete("{id:int}")] //api/productos/1
    public async Task<IActionResult> Eliminar(int id)
    {
        int filas = await repositorio.Eliminar(id);

        return filas == 0
            ? NotFound(new { mensaje = "No existe el producto " + id })
            : Ok(new { mensaje = "Producto eliminado correctamente." });
    }
}
