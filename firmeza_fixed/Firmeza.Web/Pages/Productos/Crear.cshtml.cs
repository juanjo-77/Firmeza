using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Productos;

public class CrearModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CrearModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Producto Producto { get; set; } = new();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        _db.Productos.Add(Producto);
        _db.SaveChanges();
        TempData["Exito"] = "Producto creado correctamente.";
        return RedirectToPage("Index");
    }
}