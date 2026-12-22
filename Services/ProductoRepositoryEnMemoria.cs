using MenuHu04.Models;

namespace MenuHu04.Services;

public class ProductoRepositoryEnMemoria : IProductoRepository
{
    private readonly List<Producto> _productos =
    [
        new Producto { Id = 1, Nombre = "Desayuno chapín", Precio = 25.00m, Activo = true },
        new Producto { Id = 2, Nombre = "Refacción de chuchitos", Precio = 15.00m, Activo = true },
        new Producto { Id = 3, Nombre = "Licuado de fresa", Precio = 12.00m, Activo = false },
        new Producto { Id = 4, Nombre = "Hamburguesa clásica", Precio = 30.00m, Activo = true }
    ];

    public List<Producto> ObtenerTodos() => _productos;
    public List<Producto> ObtenerActivos() => _productos.Where(p => p.Activo).ToList();
    public void CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
        {
            producto.Activo = !producto.Activo;
        }
    }
}
