using MenuHu04.Models;

namespace MenuHu04.Services;

public interface IProductoRepository
{
    List<Producto> ObtenerTodos();
    List<Producto> ObtenerActivos();
    void CambiarEstado(int id);
}
