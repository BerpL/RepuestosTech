using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class ModeloEquipoRepository(IConfiguration configuration) : Conexion(configuration)
{
    public async Task<List<ModeloEquipo>> Listar(int? idMarca)
    {
        List<ModeloEquipo> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("ModeloEquipo_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = Valor(idMarca);

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync()) lista.Add(Mapear(dr));

        return lista;
    }

    public async Task<ModeloEquipo?> Obtener(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("ModeloEquipo_Obtener", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        return await dr.ReadAsync() ? Mapear(dr) : null;
    }

    public async Task<int> Registrar(ModeloEquipo m)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("ModeloEquipo_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = m.IdMarca;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = m.Nombre;
        cmd.Parameters.Add("@Tipo", SqlDbType.NVarChar, 10).Value = m.Tipo;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Convert.ToInt32(dr["IdModelo"]);
    }

    public async Task<int> Actualizar(int id, ModeloEquipo m)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("ModeloEquipo_Actualizar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = m.IdMarca;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 80).Value = m.Nombre;
        cmd.Parameters.Add("@Tipo", SqlDbType.NVarChar, 10).Value = m.Tipo;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<int> Eliminar(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("ModeloEquipo_Eliminar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdModelo", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static ModeloEquipo Mapear(SqlDataReader dr) => new()
    {
        IdModelo = Convert.ToInt32(dr["IdModelo"]),
        IdMarca = Convert.ToInt32(dr["IdMarca"]),
        Marca = dr["Marca"].ToString(),
        Nombre = dr["Nombre"].ToString()!,
        Tipo = dr["Tipo"].ToString()!,
        NombreCompleto = dr["NombreCompleto"].ToString()
    };
}
