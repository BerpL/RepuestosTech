using Microsoft.Data.SqlClient;
using RepuestosTech.Contracts;
using System.Data;

namespace RepuestosTech.Grpc.Data;

public class InventarioRepository(IConfiguration config)
{
    private readonly string cadena = config.GetConnectionString("RepuestosTech")
        ?? throw new InvalidOperationException("No existe la cadena de conexion");

    private static Stock MapearStock(SqlDataReader dr) => new()
    {
        IdProducto = dr.GetInt32(0),
        Codigo = dr.GetString(1),
        Nombre = dr.GetString(2),
        Categoria = dr.GetString(3),
        Marca = dr.GetString(4),
        StockActual = dr.GetInt32(5),
        StockMinimo = dr.GetInt32(6)
    };

    private static Movimiento MapearMovimiento(SqlDataReader dr) => new()
    {
        Id = dr.GetInt32(0),
        IdProducto = dr.GetInt32(1),
        Fecha = dr.GetDateTime(2).ToString("dd/MM/yyyy HH:mm"),
        Tipo = dr.GetString(3),
        Cantidad = dr.GetInt32(4),
        StockAnterior = dr.GetInt32(5),
        StockNuevo = dr.GetInt32(6),
        Motivo = dr.GetString(7),
        Usuario = dr.GetString(8)
    };

    //Ejecuta el procedimiento y lee cada fila con el mapeo que le pasen
    private async Task<List<T>> Ejecutar<T>(string procedimiento, CancellationToken ct,
        Func<SqlDataReader, T> mapear, Action<SqlParameterCollection>? parametros = null)
    {
        await using var cn = new SqlConnection(cadena);
        await using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
        parametros?.Invoke(cmd.Parameters);

        await cn.OpenAsync(ct);
        await using var dr = await cmd.ExecuteReaderAsync(ct);

        var lista = new List<T>();
        while (await dr.ReadAsync(ct))
            lista.Add(mapear(dr));
        return lista;
    }

    public Task<List<Stock>> Listar(Filtro f, CancellationToken ct) =>
        Ejecutar("dbo.Inventario_Listar", ct, MapearStock, p =>
        {
            p.Add("@Texto", SqlDbType.NVarChar, 60).Value = string.IsNullOrWhiteSpace(f.Texto) ? DBNull.Value : f.Texto.Trim();
            p.Add("@SoloBajo", SqlDbType.Bit).Value = f.SoloBajo;
        });

    public Task<List<Stock>> Obtener(int id, CancellationToken ct) =>
        Ejecutar("dbo.Inventario_Obtener", ct, MapearStock, p => p.Add("@IdProducto", SqlDbType.Int).Value = id);

    public Task<List<Movimiento>> Kardex(int id, CancellationToken ct) =>
        Ejecutar("dbo.Inventario_Kardex", ct, MapearMovimiento, p => p.Add("@IdProducto", SqlDbType.Int).Value = id);

    public Task<List<Movimiento>> Registrar(Movimiento m, CancellationToken ct) =>
        Ejecutar("dbo.Inventario_Registrar", ct, MapearMovimiento, p =>
        {
            p.Add("@IdProducto", SqlDbType.Int).Value = m.IdProducto;
            p.Add("@Tipo", SqlDbType.NVarChar, 7).Value = m.Tipo;
            p.Add("@Cantidad", SqlDbType.Int).Value = m.Cantidad;
            p.Add("@Motivo", SqlDbType.NVarChar, 150).Value = m.Motivo.Trim();
            p.Add("@Usuario", SqlDbType.NVarChar, 100).Value = m.Usuario;
        });
}
