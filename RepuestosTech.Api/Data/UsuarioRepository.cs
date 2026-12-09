using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class UsuarioRepository(IConfiguration configuration) : Conexion(configuration)
{
    //Valida correo y clave, devuelve null si no coinciden
    public async Task<UsuarioSesion?> Validar(LoginRequest login)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Validar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = login.Correo;
        cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = login.Clave;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        return await dr.ReadAsync() ? MapearSesion(dr) : null;
    }

    public async Task<UsuarioSesion> RegistrarCliente(RegistroClienteRequest r)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Cliente_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = r.Nombres;
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = r.Correo;
        cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = r.Clave;
        cmd.Parameters.Add("@Dni", SqlDbType.Char, 8).Value = r.Dni;
        cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 15).Value = Valor(r.Telefono);
        cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200).Value = r.Direccion;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return MapearSesion(dr);
    }

    public async Task<Cliente?> ObtenerCliente(int idCliente)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Cliente_Obtener", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        if (!await dr.ReadAsync()) return null;

        return new Cliente
        {
            IdCliente = Convert.ToInt32(dr["IdCliente"]),
            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
            Nombres = dr["Nombres"].ToString()!,
            Correo = dr["Correo"].ToString()!,
            Dni = dr["Dni"].ToString()!,
            Telefono = Texto(dr, "Telefono"),
            Direccion = dr["Direccion"].ToString()!
        };
    }

    public async Task<List<Usuario>> Listar()
    {
        List<Usuario> lista = new();
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync()) lista.Add(Mapear(dr));

        return lista;
    }

    public async Task<Usuario?> Obtener(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Obtener", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        return await dr.ReadAsync() ? Mapear(dr) : null;
    }

    public async Task<Usuario> Registrar(UsuarioRequest u)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = u.Nombres;
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = u.Correo;
        cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = u.Clave;
        cmd.Parameters.Add("@Rol", SqlDbType.NVarChar, 15).Value = u.Rol;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Mapear(dr);
    }

    public async Task<int> Actualizar(int id, UsuarioRequest u)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Actualizar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = u.Nombres;
        cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 100).Value = u.Correo;
        cmd.Parameters.Add("@Clave", SqlDbType.NVarChar, 100).Value = Valor(u.Clave);

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<int> Eliminar(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Usuario_Eliminar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static UsuarioSesion MapearSesion(SqlDataReader dr) => new()
    {
        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
        Nombres = dr["Nombres"].ToString()!,
        Correo = dr["Correo"].ToString()!,
        Rol = dr["Rol"].ToString()!,
        IdCliente = dr["IdCliente"] == DBNull.Value ? null : Convert.ToInt32(dr["IdCliente"])
    };

    private static Usuario Mapear(SqlDataReader dr) => new()
    {
        IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
        Nombres = dr["Nombres"].ToString()!,
        Correo = dr["Correo"].ToString()!,
        Rol = dr["Rol"].ToString()!,
        FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
    };
}
