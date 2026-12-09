using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Api.Models;

public class Cliente
{
    public int IdCliente { get; set; }
    public int IdUsuario { get; set; }
    public string Nombres { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Dni { get; set; } = "";
    public string? Telefono { get; set; }
    public string Direccion { get; set; } = "";
}

public class RegistroClienteRequest
{
    [Required(ErrorMessage = "Ingrese sus nombres.")]
    [StringLength(100)]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Ingrese su correo.")]
    [EmailAddress(ErrorMessage = "El correo no es valido.")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese una clave.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La clave debe tener al menos 6 caracteres.")]
    public string Clave { get; set; } = "";

    [Required(ErrorMessage = "Ingrese su DNI.")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener 8 digitos.")]
    public string Dni { get; set; } = "";

    [RegularExpression(@"^\d{9}$", ErrorMessage = "El telefono debe tener 9 digitos.")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "Ingrese su direccion.")]
    [StringLength(200)]
    public string Direccion { get; set; } = "";
}
