namespace RepuestosTech.Web.Models;

//Producto dentro del carrito, se guarda en la sesion
public class CarritoItem
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public int Stock { get; set; }
    public decimal Subtotal => Precio * Cantidad;
}

//Datos para el partial de paginacion
public class Paginacion
{
    public int Pagina { get; set; }
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }
    public string Accion { get; set; } = "Index";
    public Dictionary<string, string> Filtros { get; set; } = new();
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

//El formulario de producto necesita el id para editar
public class ProductoForm : ProductoRequest
{
    public int IdProducto { get; set; }
}

public class UsuarioForm : UsuarioRequest
{
    public int IdUsuario { get; set; }
}
