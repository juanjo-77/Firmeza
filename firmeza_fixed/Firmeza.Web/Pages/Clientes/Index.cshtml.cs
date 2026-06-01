using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Firmeza.Web.Pages.Clientes;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<Cliente> Clientes { get; set; } = new();
    public IndexModel(ApplicationDbContext db) => _db = db;

    public void OnGet() => Clientes = _db.Clientes.OrderBy(c => c.Nombre).ToList();

    public IActionResult OnPostEliminar(int id)
    {
        var c = _db.Clientes.Find(id);
        if (c != null) { _db.Clientes.Remove(c); _db.SaveChanges(); }
        TempData["Exito"] = "Cliente eliminado correctamente.";
        return RedirectToPage();
    }
}