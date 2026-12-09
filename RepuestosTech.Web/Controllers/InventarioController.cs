using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using RepuestosTech.Contracts;
using RepuestosTech.Web.Helpers;
using RepuestosTech.Web.Models;

namespace RepuestosTech.Web.Controllers;

//Este modulo no usa el API, llama al servicio gRPC de inventario
[Rol("Administrador", "Almacen")]
public class InventarioController(Inventario.InventarioClient client) : Controller
{
    const int TamPagina = 10;

    DateTime Limite() => DateTime.UtcNow.AddSeconds(10);

    //Si el servicio gRPC esta apagado el mensaje se entiende mejor que el error tecnico
    static string Mensaje(RpcException e) => e.StatusCode == Grpc.Core.StatusCode.Unavailable || e.StatusCode == Grpc.Core.StatusCode.DeadlineExceeded
        ? "El servicio de inventario no responde, revisa que RepuestosTech.Grpc este corriendo."
        : e.Status.Detail;

    public async Task<IActionResult> Index(string? texto, bool soloBajo = false, int pagina = 1, CancellationToken ct = default)
    {
        var lista = new List<StockVm>();
        try
        {
            var r = await client.ListarAsync(new Filtro { Texto = texto ?? "", SoloBajo = soloBajo },
                deadline: Limite(), cancellationToken: ct);
            lista = r.Items.Select(StockVm.FromGrpc).ToList();
        }
        catch (RpcException e)
        {
            TempData["Error"] = Mensaje(e);
        }

        int totalPaginas = Math.Max(1, (int)Math.Ceiling(lista.Count / (double)TamPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        ViewBag.Texto = texto;
        ViewBag.SoloBajo = soloBajo;
        ViewBag.TotalUnidades = lista.Sum(s => s.Stock);
        ViewBag.Bajos = lista.Count(s => s.Stock <= s.StockMinimo);
        ViewBag.Paginacion = new Paginacion
        {
            Pagina = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = lista.Count,
            Filtros = new() { ["texto"] = texto ?? "", ["soloBajo"] = soloBajo.ToString().ToLower() }
        };

        return View(lista.Skip((pagina - 1) * TamPagina).Take(TamPagina).ToList());
    }

    public async Task<IActionResult> Kardex(int id, CancellationToken ct)
    {
        try
        {
            return View(await CargarKardex(id, new MovimientoForm { IdProducto = id }, ct));
        }
        catch (RpcException e)
        {
            TempData["Error"] = Mensaje(e);
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar([Bind(Prefix = "Form")] MovimientoForm m, CancellationToken ct)
    {
        try
        {
            if (!ModelState.IsValid)
                return View("Kardex", await CargarKardex(m.IdProducto, m, ct));

            string usuario = HttpContext.Session.GetString("Nombres") ?? "";
            var r = await client.RegistrarAsync(m.ToGrpc(usuario), deadline: Limite(), cancellationToken: ct);
            TempData["Mensaje"] = $"{r.Tipo} de {r.Cantidad} registrado, el stock quedo en {r.StockNuevo}.";
            return RedirectToAction(nameof(Kardex), new { id = m.IdProducto });
        }
        catch (RpcException e) when (e.StatusCode is Grpc.Core.StatusCode.FailedPrecondition or Grpc.Core.StatusCode.InvalidArgument)
        {
            ModelState.AddModelError("", e.Status.Detail);
            return View("Kardex", await CargarKardex(m.IdProducto, m, ct));
        }
        catch (RpcException e)
        {
            TempData["Error"] = Mensaje(e);
            return RedirectToAction(nameof(Index));
        }
    }

    async Task<KardexVm> CargarKardex(int id, MovimientoForm form, CancellationToken ct)
    {
        var producto = await client.ObtenerAsync(new Clave { Id = id }, deadline: Limite(), cancellationToken: ct);
        var kardex = await client.KardexAsync(new Clave { Id = id }, deadline: Limite(), cancellationToken: ct);
        return new KardexVm
        {
            Producto = StockVm.FromGrpc(producto),
            Movimientos = kardex.Items.Select(MovimientoVm.FromGrpc).ToList(),
            Form = form
        };
    }
}
