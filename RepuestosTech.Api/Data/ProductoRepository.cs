using Microsoft.Data.SqlClient;
using RepuestosTech.Api.Models;
using System.Data;

namespace RepuestosTech.Api.Data;

public class ProductoRepository(IConfiguration configuration) : Conexion(configuration)
{
    //Listado del mantenimiento con filtro y paginacion
    public async Task<Paginado<Producto>> Listar(string? texto, int? idCategoria, int pagina, int tamPagina)
    {
        Paginado<Producto> resultado = new() { Pagina = pagina, TamPagina = tamPagina };
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Producto_Listar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 100).Value = Valor(texto);
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = Valor(idCategoria);
        cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        cmd.Parameters.Add("@TamPagina", SqlDbType.Int).Value = tamPagina;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            resultado.TotalRegistros = Convert.ToInt32(dr["TotalRegistros"]);
            resultado.Items.Add(Mapear(dr));
        }

        return resultado;
    }

    //Catalogo del cliente, se puede filtrar por el modelo de su equipo
    public async Task<Paginado<ProductoCatalogo>> Catalogo(string? texto, int? idCategoria, int? idModelo, int pagina, int tamPagina)
    {
        Paginado<ProductoCatalogo> resultado = new() { Pagina = pagina, TamPagina = tamPagina };
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Producto_Catalogo", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@Texto", SqlDbType.NVarChar, 100).Value = Valor(texto);
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = Valor(idCategoria);
        cmd.Parameters.Add("@IdModelo", SqlDbType.Int).Value = Valor(idModelo);
        cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        cmd.Parameters.Add("@TamPagina", SqlDbType.Int).Value = tamPagina;

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            resultado.TotalRegistros = Convert.ToInt32(dr["TotalRegistros"]);
            resultado.Items.Add(new ProductoCatalogo
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Codigo = dr["Codigo"].ToString()!,
                Nombre = dr["Nombre"].ToString()!,
                Categoria = dr["Categoria"].ToString()!,
                Marca = dr["Marca"].ToString()!,
                Precio = Convert.ToDecimal(dr["Precio"]),
                Stock = Convert.ToInt32(dr["Stock"]),
                MesesGarantia = Convert.ToInt32(dr["MesesGarantia"]),
                ImagenUrl = Texto(dr, "ImagenUrl"),
                Disponible = Convert.ToBoolean(dr["Disponible"])
            });
        }

        return resultado;
    }

    //Producto con la lista de modelos compatibles
    public async Task<Producto?> Obtener(int id)
    {
        Producto? producto = null;
        await using SqlConnection cn = new(cadena);
        await cn.OpenAsync();

        await using (SqlCommand cmd = new("Producto_Obtener", cn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = id;

            await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync()) producto = Mapear(dr);
        }

        if (producto is null) return null;

        await using (SqlCommand cmd = new("Producto_ListarCompatibilidad", cn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = id;

            await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
            while (await dr.ReadAsync())
            {
                producto.Compatibles.Add(new ModeloCompatible
                {
                    IdModelo = Convert.ToInt32(dr["IdModelo"]),
                    NombreCompleto = dr["NombreCompleto"].ToString()!,
                    Tipo = dr["Tipo"].ToString()!
                });
            }
        }

        return producto;
    }

    public async Task<int> Registrar(ProductoRequest p)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Producto_Registrar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        AgregarParametros(cmd, p);

        await cn.OpenAsync();
        await using SqlDataReader dr = await cmd.ExecuteReaderAsync();
        await dr.ReadAsync();

        return Convert.ToInt32(dr["IdProducto"]);
    }

    public async Task<int> Actualizar(int id, ProductoRequest p)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Producto_Actualizar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = id;
        AgregarParametros(cmd, p);

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<int> Eliminar(int id)
    {
        await using SqlConnection cn = new(cadena);
        await using SqlCommand cmd = new("Producto_Eliminar", cn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = id;

        await cn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    //Registrar y actualizar usan los mismos parametros
    private static void AgregarParametros(SqlCommand cmd, ProductoRequest p)
    {
        cmd.Parameters.Add("@Codigo", SqlDbType.NVarChar, 20).Value = p.Codigo;
        cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = p.Nombre;
        cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value = p.IdCategoria;
        cmd.Parameters.Add("@IdMarca", SqlDbType.Int).Value = p.IdMarca;
        SqlParameter precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
        precio.Precision = 10;
        precio.Scale = 2;
        precio.Value = p.Precio;
        cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = p.Stock;
        cmd.Parameters.Add("@StockMinimo", SqlDbType.Int).Value = p.StockMinimo;
        cmd.Parameters.Add("@MesesGarantia", SqlDbType.Int).Value = p.MesesGarantia;
        cmd.Parameters.Add("@ImagenUrl", SqlDbType.NVarChar, 300).Value = Valor(p.ImagenUrl);
        //El SP recibe los modelos como '1,2,9'
        cmd.Parameters.Add("@Modelos", SqlDbType.NVarChar, -1).Value = string.Join(",", p.Modelos);
    }

    private static Producto Mapear(SqlDataReader dr) => new()
    {
        IdProducto = Convert.ToInt32(dr["IdProducto"]),
        Codigo = dr["Codigo"].ToString()!,
        Nombre = dr["Nombre"].ToString()!,
        IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
        Categoria = dr["Categoria"].ToString()!,
        IdMarca = Convert.ToInt32(dr["IdMarca"]),
        Marca = dr["Marca"].ToString()!,
        Precio = Convert.ToDecimal(dr["Precio"]),
        Stock = Convert.ToInt32(dr["Stock"]),
        StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
        MesesGarantia = Convert.ToInt32(dr["MesesGarantia"]),
        ImagenUrl = Texto(dr, "ImagenUrl")
    };
}
