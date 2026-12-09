using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class CategoriaRepository(IConfiguration configuration) : Conexion(configuration)
{
    public async Task<List<Categoria>> Listar()
    {
        List<Categoria> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Categoria_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync()) lista.Add(Mapear(dr));

        return lista;
    }

    public async Task<Categoria?> Obtener(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Categoria_Obtener", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        return await dr.ReadAsync() ? Mapear(dr) : null;
    }

    public async Task<Categoria> Registrar(Categoria c)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Categoria_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = c.Nombre;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Mapear(dr);
    }

    public async Task<int> Actualizar(int id, Categoria c)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Categoria_Actualizar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = c.Nombre;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<int> Eliminar(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Categoria_Eliminar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static Categoria Mapear(SqlDataReader dr) => new()
    {
        IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
        Nombre = dr["Nombre"].ToString()!
    };
}
