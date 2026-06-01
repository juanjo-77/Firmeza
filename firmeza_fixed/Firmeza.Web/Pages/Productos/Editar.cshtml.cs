using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Productos;

public class EditarModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditarModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Producto Producto { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var p = _db.Productos.Find(id);
        if (p == null) return NotFound();
        Producto = p;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        _db.Productos.Update(Producto);
        _db.SaveChanges();
        TempData["Exito"] = "Producto actualizado correctamente.";
        return RedirectToPage("Index");
    }
}