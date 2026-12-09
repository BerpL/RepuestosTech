using System.ComponentModel.DataAnnotations;

namespace RepuestosTech.Api.Models;

public class Producto
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int IdCategoria { get; set; }
    public string Categoria { get; set; } = "";
    public int IdMarca { get; set; }
    public string Marca { get; set; } = "";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public int MesesGarantia { get; set; }
    public string? ImagenUrl { get; set; }
    public List<ModeloCompatible> Compatibles { get; set; } = new();
}

public class ModeloCompatible
{
    public int IdModelo { get; set; }
    public string NombreCompleto { get; set; } = "";
    public string Tipo { get; set; } = "";
}

//Lo que ve el cliente en el catalogo
public class ProductoCatalogo
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public string Marca { get; set; } = "";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int MesesGarantia { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Disponible { get; set; }
}

public class ProductoRequest
{
    [Required(ErrorMessage = "Ingrese el codigo.")]
    [StringLength(20)]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Ingrese el nombre.")]
    [StringLength(120)]
    public string Nombre { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione la categoria.")]
    public int IdCategoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione la marca.")]
    public int IdMarca { get; set; }

    [Range(typeof(decimal), "0.01", "99999", ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Precio { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock minimo no puede ser negativo.")]
    public int StockMinimo { get; set; }

    [Range(0, 60, ErrorMessage = "La garantia va de 0 a 60 meses.")]
    public int MesesGarantia { get; set; }

    [StringLength(300)]
    public string? ImagenUrl { get; set; }

    //Ids de los modelos de equipo con los que es compatible
    public List<int> Modelos { get; set; } = new();
}
