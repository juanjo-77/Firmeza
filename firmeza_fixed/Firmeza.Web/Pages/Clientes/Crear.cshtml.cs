using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Clientes;

public class CrearModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CrearModel(ApplicationDbContext db) => _db = db;

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        _db.Clientes.Add(Cliente);
        _db.SaveChanges();
        TempData["Exito"] = "Cliente creado correctamente.";
        return RedirectToPage("Index");
    }
}