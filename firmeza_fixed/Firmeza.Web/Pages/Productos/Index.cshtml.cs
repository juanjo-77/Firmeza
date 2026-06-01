using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Productos;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<Producto> Productos { get; set; } = new();
    public IndexModel(ApplicationDbContext db) => _db = db;

    public void OnGet() => Productos = _db.Productos.OrderBy(p => p.Nombre).ToList();

    public IActionResult OnPostEliminar(int id)
    {
        var p = _db.Productos.Find(id);
        if (p != null) { _db.Productos.Remove(p); _db.SaveChanges(); }
        TempData["Exito"] = "Producto eliminado correctamente.";
        return RedirectToPage();
    }
}