using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;
using RepuestosTech.Api.Models;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class PedidosController(PedidoRepository repositorio) : ControllerBase
{
    [HttpGet] //api/pedidos?estado=Pendiente&desde=2026-12-01&hasta=2026-12-31&pagina=1&tamPagina=10
    public async Task<IActionResult> Listar(string? estado, DateTime? desde, DateTime? hasta, int pagina = 1, int tamPagina = 10)
    {
        if (pagina < 1 || tamPagina < 1 || tamPagina > 50)
            return BadRequest(new { mensaje = "La pagina debe ser mayor a 0 y el tamano entre 1 y 50." });

        if (desde is not null && hasta is not null && desde > hasta)
            return BadRequest(new { mensaje = "La fecha desde no puede ser mayor que la fecha hasta." });

        return Ok(await repositorio.Listar(estado, desde, hasta, pagina, tamPagina));
    }

    [HttpGet("{id:int}")] //api/pedidos/1, cabecera con su detalle
    public async Task<IActionResult> Obtener(int id)
    {
        var pedido = await repositorio.Obtener(id);

        return pedido is null ? NotFound(new { mensaje = "No existe el pedido " + id }) : Ok(pedido);
    }

    [HttpGet("cliente/{idCliente:int}")] //api/pedidos/cliente/1
    public async Task<IActionResult> ListarPorCliente(int idCliente) =>
        Ok(await repositorio.ListarPorCliente(idCliente));

    [HttpPost] //api/pedidos
    public async Task<IActionResult> Registrar(PedidoRequest pedido)
    {
        int id = await repositorio.Registrar(pedido);

        return CreatedAtAction(nameof(Obtener), new { id }, await repositorio.Obtener(id));
    }

    [HttpPut("{id:int}/estado")] //api/pedidos/1/estado
    public async Task<IActionResult> CambiarEstado(int id, CambioEstadoRequest cambio)
    {
        await repositorio.CambiarEstado(id, cambio.Estado);

        return Ok(new { mensaje = "Pedido " + id + " pasado a " + cambio.Estado + "." });
    }

    [HttpPut("{id:int}/anular")] //api/pedidos/1/anular, lo usa el cliente
    public async Task<IActionResult> Anular(int id, AnularRequest anular)
    {
        await repositorio.AnularCliente(id, anular.IdCliente);

        return Ok(new { mensaje = "Pedido " + id + " anulado." });
    }
}
