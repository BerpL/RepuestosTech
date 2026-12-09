using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Web.Models;

public class Categoria
{
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre de la categoria.")]
    [StringLength(60)]
    public string Nombre { get; set; } = "";
}
