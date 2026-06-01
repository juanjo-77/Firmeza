using Firmeza.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public int TotalClientes { get; set; }
    public int TotalProductos { get; set; }
    public int TotalVentas { get; set; }

    public IndexModel(ApplicationDbContext db) => _db = db;

    public void OnGet()
    {
        TotalClientes = _db.Clientes.Count();
        TotalProductos = _db.Productos.Count();
        TotalVentas = _db.Ventas.Count();
    }
}