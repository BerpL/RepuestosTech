using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class ReporteRepository(IConfiguration configuration) : Conexion(configuration)
{
    public async Task<List<StockBajo>> StockBajo(int? idCategoria)
    {
        List<StockBajo> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Reporte_StockBajo", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = Valor(idCategoria);

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            lista.Add(new StockBajo
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Codigo = dr["Codigo"].ToString()!,
                Nombre = dr["Nombre"].ToString()!,
                Categoria = dr["Categoria"].ToString()!,
                Marca = dr["Marca"].ToString()!,
                Stock = Convert.ToInt32(dr["Stock"]),
                StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
                Faltante = Convert.ToInt32(dr["Faltante"])
            });
        }

        return lista;
    }

    public async Task<List<GarantiaPorProducto>> Garantias(DateTime? desde, DateTime? hasta)
    {
        List<GarantiaPorProducto> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Reporte_Garantias", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = Valor(desde);
        cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = Valor(hasta);

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            lista.Add(new GarantiaPorProducto
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Producto = dr["Producto"].ToString()!,
                Categoria = dr["Categoria"].ToString()!,
                TotalReclamos = Convert.ToInt32(dr["TotalReclamos"]),
                Aprobadas = Convert.ToInt32(dr["Aprobadas"]),
                Rechazadas = Convert.ToInt32(dr["Rechazadas"]),
                Pendientes = Convert.ToInt32(dr["Pendientes"])
            });
        }

        return lista;
    }

    public async Task<Dashboard> Dashboard()
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Dashboard_Resumen", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return new Dashboard
        {
            PedidosHoy = Convert.ToInt32(dr["PedidosHoy"]),
            PedidosPendientes = Convert.ToInt32(dr["PedidosPendientes"]),
            GarantiasPendientes = Convert.ToInt32(dr["GarantiasPendientes"]),
            ProductosStockBajo = Convert.ToInt32(dr["ProductosStockBajo"]),
            VentasMes = Convert.ToDecimal(dr["VentasMes"])
        };
    }
}
