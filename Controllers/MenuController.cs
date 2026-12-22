using MenuHu04.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuHu04.Controllers;

public class MenuController : Controller
{
    private readonly IProductoRepository _repo;
    public MenuController(IProductoRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index() => View(_repo.ObtenerActivos());
}
