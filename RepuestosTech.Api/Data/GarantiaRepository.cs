using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class GarantiaRepository(IConfiguration configuration) : Conexion(configuration)
{
    //El SP valida que el pedido este entregado y que la garantia no haya vencido
    public async Task<int> Registrar(GarantiaRequest g)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Garantia_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdPedido", SqlDbType.Int).Value = g.IdPedido;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = g.IdProducto;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = g.IdCliente;
        cmd.Parameters.Add("@Motivo", SqlDbType.NVarChar, 300).Value = g.Motivo;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Convert.ToInt32(dr["IdGarantia"]);
    }

    public async Task<Paginado<Garantia>> Listar(string? estado, int pagina, int tamPagina)
    {
        Paginado<Garantia> resultado = new() { Pagina = pagina, TamPagina = tamPagina };
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Garantia_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 10).Value = Valor(estado);
        cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        cmd.Parameters.Add("@TamPagina", SqlDbType.Int).Value = tamPagina;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            resultado.TotalRegistros = Convert.ToInt32(dr["TotalRegistros"]);
            resultado.Items.Add(new Garantia
            {
                IdGarantia = Convert.ToInt32(dr["IdGarantia"]),
                IdPedido = Convert.ToInt32(dr["IdPedido"]),
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Producto = dr["Producto"].ToString()!,
                Cliente = dr["Cliente"].ToString()!,
                Fecha = Convert.ToDateTime(dr["Fecha"]),
                Motivo = dr["Motivo"].ToString()!,
                Estado = dr["Estado"].ToString()!,
                Observacion = Texto(dr, "Observacion"),
                FechaEvaluacion = Fecha(dr, "FechaEvaluacion"),
                Stock = Convert.ToInt32(dr["Stock"])
            });
        }

        return resultado;
    }

    public async Task<List<Garantia>> ListarPorCliente(int idCliente)
    {
        List<Garantia> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Garantia_ListarPorCliente", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            lista.Add(new Garantia
            {
                IdGarantia = Convert.ToInt32(dr["IdGarantia"]),
                IdPedido = Convert.ToInt32(dr["IdPedido"]),
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Producto = dr["Producto"].ToString()!,
                Fecha = Convert.ToDateTime(dr["Fecha"]),
                Motivo = dr["Motivo"].ToString()!,
                Estado = dr["Estado"].ToString()!,
                Observacion = Texto(dr, "Observacion"),
                FechaEvaluacion = Fecha(dr, "FechaEvaluacion")
            });
        }

        return lista;
    }

    //Si se aprueba, el SP descuenta 1 del stock por el reemplazo
    public async Task Evaluar(int id, EvaluacionRequest e)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Garantia_Evaluar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdGarantia", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 10).Value = e.Estado;
        cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 300).Value = Valor(e.Observacion);

        await cn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
