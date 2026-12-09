using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Web.Models;

public class Garantia
{
    public int IdGarantia { get; set; }
    public int IdPedido { get; set; }
    public int IdProducto { get; set; }
    public string Producto { get; set; } = "";
    public string Cliente { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = "";
    public string Estado { get; set; } = "";
    public string? Observacion { get; set; }
    public DateTime? FechaEvaluacion { get; set; }
    public int Stock { get; set; }
}

public class GarantiaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione el pedido.")]
    public int IdPedido { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione el producto.")]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Falta el cliente.")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "Describa la falla.")]
    [StringLength(300, MinimumLength = 10, ErrorMessage = "Describa la falla con al menos 10 caracteres.")]
    public string Motivo { get; set; } = "";
}

public class EvaluacionRequest
{
    [RegularExpression("Aprobada|Rechazada", ErrorMessage = "El resultado debe ser Aprobada o Rechazada.")]
    public string Estado { get; set; } = "";

    [StringLength(300)]
    public string? Observacion { get; set; }
}
