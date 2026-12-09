using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Api.Models;

//Lo que la Web guarda en sesion despues del login
public class UsuarioSesion
{
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public int? IdCliente { get; set; }
}

public class LoginRequest
{
    [Required(ErrorMessage = "Ingrese el correo.")]
    [EmailAddress(ErrorMessage = "El correo no es valido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese la clave.")]
    public string Clave { get; set; } = "";
}

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
}

public class UsuarioRequest
{
    [Required(ErrorMessage = "Ingrese los nombres.")]
    [StringLength(100)]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el correo.")]
    [EmailAddress(ErrorMessage = "El correo no es valido.")]
    public string Correo { get; set; } = "";

    //Obligatoria al registrar, opcional al actualizar
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La clave debe tener al menos 6 caracteres.")]
    public string? Clave { get; set; }

    [RegularExpression("Administrador|Almacen", ErrorMessage = "El rol debe ser Administrador o Almacen.")]
    public string Rol { get; set; } = "Almacen";
}
