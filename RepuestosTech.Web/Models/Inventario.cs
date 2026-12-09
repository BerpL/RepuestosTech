using System.ComponentModel.DataAnnotations;
using RepuestosTech.Contracts;

namespace RepuestosTech.Web.Models;

public class StockVm
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Marca { get; set; } = "";
    public int Stock { get; set; }
    public int StockMinimo { get; set; }

    public string Estado => Stock == 0 ? "Sin stock" : Stock <= StockMinimo ? "Stock bajo" : "Normal";

    public static StockVm FromGrpc(Stock s) => new()
    {
        IdProducto = s.IdProducto, Codigo = s.Codigo, Nombre = s.Nombre, Categoria = s.Categoria,
        Marca = s.Marca, Stock = s.StockActual, StockMinimo = s.StockMinimo
    };
}

public class MovimientoVm
{
    public int Id { get; set; }
    public string Fecha { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Cantidad { get; set; }
    public int StockAnterior { get; set; }
    public int StockNuevo { get; set; }
    public string Motivo { get; set; } = "";
    public string Usuario { get; set; } = "";

    public static MovimientoVm FromGrpc(Movimiento m) => new()
    {
        Id = m.Id, Fecha = m.Fecha, Tipo = m.Tipo, Cantidad = m.Cantidad, StockAnterior = m.StockAnterior,
        StockNuevo = m.StockNuevo, Motivo = m.Motivo, Usuario = m.Usuario
    };
}

//Lo que llena el formulario del kardex para registrar un ingreso o una salida
public class MovimientoForm
{
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "Elige si es ingreso o salida")]
    [RegularExpression("Ingreso|Salida", ErrorMessage = "Elige si es ingreso o salida")]
    public string Tipo { get; set; } = "Ingreso";

    [Range(1, 10000, ErrorMessage = "La cantidad va de 1 a 10000")]
    public int Cantidad { get; set; } = 1;

    [Required(ErrorMessage = "Escribe el motivo")]
    [StringLength(150, ErrorMessage = "El motivo tiene maximo 150 caracteres")]
    public string Motivo { get; set; } = "";

    public Movimiento ToGrpc(string usuario) => new()
    {
        IdProducto = IdProducto, Tipo = Tipo, Cantidad = Cantidad, Motivo = Motivo, Usuario = usuario
    };
}

public class KardexVm
{
    public StockVm Producto { get; set; } = new();
    public List<MovimientoVm> Movimientos { get; set; } = new();
    public MovimientoForm Form { get; set; } = new();
}
