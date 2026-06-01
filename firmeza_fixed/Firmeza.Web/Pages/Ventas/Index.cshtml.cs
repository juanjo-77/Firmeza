using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Firmeza.Web.Pages.Ventas;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public List<Venta> Ventas { get; set; } = new();
    public IndexModel(ApplicationDbContext db) => _db = db;

    public void OnGet() =>
        Ventas = _db.Ventas.Include(v => v.Cliente).OrderByDescending(v => v.Fecha).ToList();
}