using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Web.Models;

public class Marca
{
    public int IdMarca { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre de la marca.")]
    [StringLength(60)]
    public string Nombre { get; set; } = "";
}
