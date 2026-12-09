namespace RepuestosTech.Api.Models;

//Respuesta de los listados paginados
public class Paginado<T>
{
    public List<T> Items { get; set; } = new();
    public int Pagina { get; set; }
    public int TamPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas => TamPagina == 0 ? 0 : (int)Math.Ceiling(TotalRegistros / (double)TamPagina);
}

public class PedidosPaginado : Paginado<PedidoResumen>
{
    //Suma de los pedidos filtrados que no estan anulados
    public decimal MontoTotal { get; set; }
}

public class StockBajo
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Marca { get; set; } = "";
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public int Faltante { get; set; }
}

public class GarantiaPorProducto
{
    public int IdProducto { get; set; }
    public string Producto { get; set; } = "";
    public string Categoria { get; set; } = "";
    public int TotalReclamos { get; set; }
    public int Aprobadas { get; set; }
    public int Rechazadas { get; set; }
    public int Pendientes { get; set; }
}

public class Dashboard
{
    public int PedidosHoy { get; set; }
    public int PedidosPendientes { get; set; }
    public int GarantiasPendientes { get; set; }
    public int ProductosStockBajo { get; set; }
    public decimal VentasMes { get; set; }
}
