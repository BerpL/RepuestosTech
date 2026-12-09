using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class MarcaRepository(IConfiguration configuration) : Conexion(configuration)
{
    public async Task<List<Marca>> Listar()
    {
        List<Marca> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Marca_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync()) lista.Add(Mapear(dr));

        return lista;
    }

    public async Task<Marca?> Obtener(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Marca_Obtener", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        return await dr.ReadAsync() ? Mapear(dr) : null;
    }

    public async Task<Marca> Registrar(Marca c)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Marca_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = c.Nombre;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Mapear(dr);
    }

    public async Task<int> Actualizar(int id, Marca c)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Marca_Actualizar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = c.Nombre;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<int> Eliminar(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Marca_Eliminar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static Marca Mapear(SqlDataReader dr) => new()
    {
        IdMarca = Convert.ToInt32(dr["IdMarca"]),
        Nombre = dr["Nombre"].ToString()!
    };
}
