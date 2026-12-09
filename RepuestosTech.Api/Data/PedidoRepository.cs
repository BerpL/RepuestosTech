using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;
using System.Text.Json;

namespace RepuestosTech.Api.Data;

public class PedidoRepository(IConfiguration configuration) : Conexion(configuration)
{
    //El SP valida stock, guarda cabecera y detalle y descuenta stock en una transaccion
    public async Task<int> Registrar(PedidoRequest p)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Pedido_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = p.IdCliente;
        cmd.Parameters.Add("@DireccionEnvio", SqlDbType.NVarChar, 200).Value = p.DireccionEnvio;
        //El detalle viaja como JSON: [{"IdProducto":1,"Cantidad":2}]
        cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(p.Detalle);

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Convert.ToInt32(dr["IdPedido"]);
    }

    //Cabecera y detalle del pedido
    public async Task<Pedido?> Obtener(int id)
    {
        Pedido? pedido = null;
        await using SqlConnection cn = new(cadena);
        await cn.OpenAsync();

        await using (SqlCommand cmd = new("Pedido_Obtener", cn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdPedido", SqlDbType.Int).Value = id;

            await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                pedido = new Pedido
                {
                    IdPedido = Convert.ToInt32(dr["IdPedido"]),
                    IdCliente = Convert.ToInt32(dr["IdCliente"]),
                    Cliente = dr["Cliente"].ToString()!,
                    Dni = dr["Dni"].ToString()!,
                    Fecha = Convert.ToDateTime(dr["Fecha"]),
                    Estado = dr["Estado"].ToString()!,
                    Total = Convert.ToDecimal(dr["Total"]),
                    DireccionEnvio = dr["DireccionEnvio"].ToString()!,
                    FechaEntrega = Fecha(dr, "FechaEntrega")
                };
            }
        }

        if (pedido is null) return null;

        await using (SqlCommand cmd = new("Pedido_ListarDetalle", cn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdPedido", SqlDbType.Int).Value = id;

            await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                pedido.Detalle.Add(new PedidoDetalle
                {
                    IdProducto = Convert.ToInt32(dr["IdProducto"]),
                    Codigo = dr["Codigo"].ToString()!,
                    Producto = dr["Producto"].ToString()!,
                    Cantidad = Convert.ToInt32(dr["Cantidad"]),
                    PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                    Subtotal = Convert.ToDecimal(dr["Subtotal"]),
                    MesesGarantia = Convert.ToInt32(dr["MesesGarantia"]),
                    GarantiaHasta = Fecha(dr, "GarantiaHasta")
                });
            }
        }

        return pedido;
    }

    //Gestion de pedidos y reporte, con filtros, paginacion y monto total
    public async Task<PedidosPaginado> Listar(string? estado, DateTime? desde, DateTime? hasta, int pagina, int tamPagina)
    {
        PedidosPaginado resultado = new() { Pagina = pagina, TamPagina = tamPagina };
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Pedido_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 12).Value = Valor(estado);
        cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = Valor(desde);
        cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = Valor(hasta);
        cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        cmd.Parameters.Add("@TamPagina", SqlDbType.Int).Value = tamPagina;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            resultado.TotalRegistros = Convert.ToInt32(dr["TotalRegistros"]);
            resultado.MontoTotal = Convert.ToDecimal(dr["MontoTotal"]);
            resultado.Items.Add(new PedidoResumen
            {
                IdPedido = Convert.ToInt32(dr["IdPedido"]),
                Cliente = dr["Cliente"].ToString()!,
                Dni = dr["Dni"].ToString()!,
                Fecha = Convert.ToDateTime(dr["Fecha"]),
                Estado = dr["Estado"].ToString()!,
                Total = Convert.ToDecimal(dr["Total"]),
                DireccionEnvio = dr["DireccionEnvio"].ToString()!,
                FechaEntrega = Fecha(dr, "FechaEntrega")
            });
        }

        return resultado;
    }

    public async Task<List<PedidoResumen>> ListarPorCliente(int idCliente)
    {
        List<PedidoResumen> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Pedido_ListarPorCliente", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            lista.Add(new PedidoResumen
            {
                IdPedido = Convert.ToInt32(dr["IdPedido"]),
                Fecha = Convert.ToDateTime(dr["Fecha"]),
                Estado = dr["Estado"].ToString()!,
                Total = Convert.ToDecimal(dr["Total"]),
                DireccionEnvio = dr["DireccionEnvio"].ToString()!,
                FechaEntrega = Fecha(dr, "FechaEntrega"),
                Items = Convert.ToInt32(dr["Items"])
            });
        }

        return lista;
    }

    //El SP solo deja avanzar en orden y devuelve el stock si se anula
    public async Task CambiarEstado(int id, string estado)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Pedido_CambiarEstado", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdPedido", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 12).Value = estado;

        await cn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AnularCliente(int id, int idCliente)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Pedido_AnularCliente", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdPedido", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

        await cn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
