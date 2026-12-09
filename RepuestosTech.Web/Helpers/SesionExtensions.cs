using System.Text.Json;

namespace RepuestosTech.Web.Helpers;

//La sesion solo guarda texto, por eso los objetos se guardan como JSON
public static class SesionExtensions
{
    public static void SetObjeto<T>(this ISession session, string clave, T valor) =>
        session.SetString(clave, JsonSerializer.Serialize(valor));

    public static T? GetObjeto<T>(this ISession session, string clave)
    {
        string? json = session.GetString(clave);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
