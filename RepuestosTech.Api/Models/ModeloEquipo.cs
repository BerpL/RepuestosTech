using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Api.Models;

public class ModeloEquipo
{
    public int IdModelo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione la marca.")]
    public int IdMarca { get; set; }

    public string? Marca { get; set; }

    [Required(ErrorMessage = "Ingrese el modelo.")]
    [StringLength(80)]
    public string Nombre { get; set; } = "";

    [RegularExpression("Laptop|Celular|PC|Tablet", ErrorMessage = "El tipo debe ser Laptop, Celular, PC o Tablet.")]
    public string Tipo { get; set; } = "Laptop";

    public string? NombreCompleto { get; set; }
}
