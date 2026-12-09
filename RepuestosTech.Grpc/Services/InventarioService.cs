using Grpc.Core;
using Microsoft.Data.SqlClient;
using RepuestosTech.Contracts;
using RepuestosTech.Grpc.Data;

namespace RepuestosTech.Grpc.Services;

public class InventarioService(InventarioRepository repo) : Inventario.InventarioBase
{
    static T Existe<T>(List<T> filas) => filas.FirstOrDefault() ?? throw new
        RpcException(new Status(StatusCode.NotFound, "Producto no encontrado"));

    static void Validar(Movimiento m)
    {
        if (m.IdProducto <= 0 || m.Tipo is not ("Ingreso" or "Salida") || m.Cantidad <= 0 || m.Cantidad > 10000
            || string.IsNullOrWhiteSpace(m.Motivo) || m.Motivo.Length > 150 || string.IsNullOrWhiteSpace(m.Usuario))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Datos invalidos"));
    }

    public override async Task<ListaStock> Listar(Filtro r, ServerCallContext c)
    {
        var result = new ListaStock();
        result.Items.AddRange(await repo.Listar(r, c.CancellationToken));
        return result;
    }

    public override async Task<Stock> Obtener(Clave r, ServerCallContext c) =>
        Existe(await repo.Obtener(r.Id, c.CancellationToken));

    public override async Task<ListaMovimientos> Kardex(Clave r, ServerCallContext c)
    {
        Existe(await repo.Obtener(r.Id, c.CancellationToken));
        var result = new ListaMovimientos();
        result.Items.AddRange(await repo.Kardex(r.Id, c.CancellationToken));
        return result;
    }

    public override async Task<Movimiento> Registrar(Movimiento r, ServerCallContext c)
    {
        Validar(r);
        try
        {
            return Existe(await repo.Registrar(r, c.CancellationToken));
        }
        catch (SqlException e) when (e.Number == 50001)
        {
            //Errores de negocio del procedimiento, por ejemplo cuando no alcanza el stock
            throw new RpcException(new Status(StatusCode.FailedPrecondition, e.Message));
        }
    }
}
