using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Clientes;

public class EditarModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public EditarModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var c = _db.Clientes.Find(id);
        if (c == null) return NotFound();
        Cliente = c;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        _db.Clientes.Update(Cliente);
        _db.SaveChanges();
        TempData["Exito"] = "Cliente actualizado correctamente.";
        return RedirectToPage("Index");
    }
}