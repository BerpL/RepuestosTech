using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace RepuestosTech.Web.Controllers;

//Todos los controladores consumen el mismo API
public abstract class BaseController(IHttpClientFactory factory) : Controller
{
    protected readonly HttpClient _client = factory.CreateClient("ApiRepuestos");

    protected int IdUsuario => HttpContext.Session.GetInt32("IdUsuario") ?? 0;
    protected int IdCliente => HttpContext.Session.GetInt32("IdCliente") ?? 0;

    //El API devuelve los errores como { "mensaje": "..." }
    protected static async Task<string> LeerMensaje(HttpResponseMessage respuesta)
    {
        string texto = await respuesta.Content.ReadAsStringAsync();

        try
        {
            using var json = JsonDocument.Parse(texto);
            if (json.RootElement.TryGetProperty("mensaje", out var mensaje))
                return mensaje.GetString() ?? "";
        }
        catch (JsonException)
        {
        }

        return respuesta.IsSuccessStatusCode ? "Operacion realizada." : "No se pudo completar la operacion.";
    }
}
