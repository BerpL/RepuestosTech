using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Api.Models;

public class Pedido
{
    public int IdPedido { get; set; }
    public int IdCliente { get; set; }
    public string Cliente { get; set; } = "";
    public string Dni { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public string DireccionEnvio { get; set; } = "";
    public DateTime? FechaEntrega { get; set; }
    public List<PedidoDetalle> Detalle { get; set; } = new();
}

public class PedidoDetalle
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Producto { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public int MesesGarantia { get; set; }
    public DateTime? GarantiaHasta { get; set; }
}

//Fila del listado de pedidos (gestion y reporte)
public class PedidoResumen
{
    public int IdPedido { get; set; }
    public string Cliente { get; set; } = "";
    public string Dni { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public string DireccionEnvio { get; set; } = "";
    public DateTime? FechaEntrega { get; set; }
    public int Items { get; set; }
}

public class PedidoRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Falta el cliente.")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "Ingrese la direccion de envio.")]
    [StringLength(200)]
    public string DireccionEnvio { get; set; } = "";

    [MinLength(1, ErrorMessage = "El pedido no tiene productos.")]
    public List<ItemPedido> Detalle { get; set; } = new();
}

public class ItemPedido
{
    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, 100, ErrorMessage = "La cantidad va de 1 a 100.")]
    public int Cantidad { get; set; }
}

public class CambioEstadoRequest
{
    [RegularExpression("Confirmado|Despachado|Entregado|Anulado",
        ErrorMessage = "El estado debe ser Confirmado, Despachado, Entregado o Anulado.")]
    public string Estado { get; set; } = "";
}

public class AnularRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Falta el cliente.")]
    public int IdCliente { get; set; }
}
