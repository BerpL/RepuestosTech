using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class GarantiasController(GarantiaRepository repositorio) : ControllerBase
{
    [HttpGet] //api/garantias?estado=Pendiente&pagina=1&tamPagina=10
    public async Task<IActionResult> Listar(string? estado, int pagina = 1, int tamPagina = 10)
    {
        if (pagina < 1 || tamPagina < 1 || tamPagina > 50)
            return BadRequest(new { mensaje = "La pagina debe ser mayor a 0 y el tamano entre 1 y 50." });

        return Ok(await repositorio.Listar(estado, pagina, tamPagina));
    }

    [HttpGet("cliente/{idCliente:int}")] //api/garantias/cliente/1
    public async Task<IActionResult> ListarPorCliente(int idCliente) =>
        Ok(await repositorio.ListarPorCliente(idCliente));

    [HttpPost] //api/garantias
    public async Task<IActionResult> Registrar(GarantiaRequest garantia)
    {
        int id = await repositorio.Registrar(garantia);

        return StatusCode(StatusCodes.Status201Created,
            new { idGarantia = id, mensaje = "Reclamo registrado, el tecnico lo revisara." });
    }

    [HttpPut("{id:int}/evaluar")] //api/garantias/1/evaluar
    public async Task<IActionResult> Evaluar(int id, EvaluacionRequest evaluacion)
    {
        await repositorio.Evaluar(id, evaluacion);

        return Ok(new { mensaje = "Reclamo " + id + " evaluado: " + evaluacion.Estado + "." });
    }
}
