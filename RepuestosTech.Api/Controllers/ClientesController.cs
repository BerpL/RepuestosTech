using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Api.Data;

namespace RepuestosTech.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ClientesController(UsuarioRepository repositorio) : ControllerBase
{
    [HttpGet("{id:int}")] //api/clientes/1
    public async Task<IActionResult> Obtener(int id)
    {
        var cliente = await repositorio.ObtenerCliente(id);

        return cliente is null ? NotFound(new { mensaje = "No existe el cliente " + id }) : Ok(cliente);
    }
}
