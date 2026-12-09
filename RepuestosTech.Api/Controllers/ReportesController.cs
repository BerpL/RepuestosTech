using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ReportesController(ReporteRepository repositorio, PedidoRepository pedidos) : ControllerBase
{
    [HttpGet("dashboard")] //api/reportes/dashboard
    public async Task<IActionResult> Dashboard() => Ok(await repositorio.Dashboard());

    [HttpGet("stock-bajo")] //api/reportes/stock-bajo?idCategoria=1
    public async Task<IActionResult> StockBajo(int? idCategoria) => Ok(await repositorio.StockBajo(idCategoria));

    [HttpGet("garantias")] //api/reportes/garantias?desde=2026-11-01&hasta=2026-12-31
    public async Task<IActionResult> Garantias(DateTime? desde, DateTime? hasta) =>
        Ok(await repositorio.Garantias(desde, hasta));

    [HttpGet("pedidos")] //api/reportes/pedidos?desde=2026-11-01&hasta=2026-12-31&estado=Entregado
    public async Task<IActionResult> Pedidos(string? estado, DateTime? desde, DateTime? hasta, int pagina = 1, int tamPagina = 10)
    {
        if (pagina < 1 || tamPagina < 1 || tamPagina > 50)
            return BadRequest(new { mensaje = "La pagina debe ser mayor a 0 y el tamano entre 1 y 50." });

        if (desde is not null && hasta is not null && desde > hasta)
            return BadRequest(new { mensaje = "La fecha desde no puede ser mayor que la fecha hasta." });

        return Ok(await pedidos.Listar(estado, desde, hasta, pagina, tamPagina));
    }
}
