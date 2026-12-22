using MenuHu04.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuHu04.Controllers;

public class MenuAdminController : Controller
{
    private readonly IProductoRepository _repo;
    public MenuAdminController(IProductoRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index() => View(_repo.ObtenerTodos());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        _repo.CambiarEstado(id);
        return RedirectToAction(nameof(Index));
    }
}
