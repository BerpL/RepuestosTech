using Microsoft.Data.SqlClient;

namespace RepuestosTech.Api.Data;

//Base de todos los repositorios: lee la cadena de conexion una sola vez
public abstract class Conexion
{
    protected readonly string cadena;

    protected Conexion(IConfiguration configuration)
    {
        cadena = configuration.GetConnectionString("RepuestosTech")
            ?? throw new InvalidOperationException("No existe la cadena de conexion");
    }

    //Para los parametros opcionales que llegan nulos
    protected static object Valor(object? valor) => valor ?? DBNull.Value;

    protected static string? Texto(SqlDataReader dr, string columna) =>
        dr[columna] == DBNull.Value ? null : dr[columna].ToString();

    protected static DateTime? Fecha(SqlDataReader dr, string columna) =>
        dr[columna] == DBNull.Value ? null : Convert.ToDateTime(dr[columna]);
}
