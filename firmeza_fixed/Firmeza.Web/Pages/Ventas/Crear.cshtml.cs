using System.Text.Json;
using Firmeza.Web.Data;
using Firmeza.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Firmeza.Web.Pages.Ventas;

public class CrearModel : PageModel
{
    private readonly ApplicationDbContext _db;
    public CrearModel(ApplicationDbContext db) => _db = db;

    [BindProperty] public Venta Venta { get; set; } = new();
    [BindProperty] public string DetallesJson { get; set; } = "";
    public List<SelectListItem> ClientesSelect { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();

    public void OnGet()
    {
        CargarListas();
    }

    public IActionResult OnPost()
    {
        CargarListas();
        if (Venta.ClienteId == 0) { ModelState.AddModelError("", "Debes seleccionar un cliente."); return Page(); }

        var detalles = JsonSerializer.Deserialize<List<DetalleDto>>(DetallesJson ?? "[]") ?? new();
        if (!detalles.Any()) { ModelState.AddModelError("", "Agrega al menos un producto."); return Page(); }

        decimal subtotal = detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
        Venta.IVA = Math.Round(subtotal * 0.19m, 2);
        Venta.Total = Math.Round(subtotal + Venta.IVA, 2);
        Venta.Fecha = DateTime.UtcNow;
        Venta.Detalles = detalles.Select(d => new DetalleVenta
        {
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario
        }).ToList();

        _db.Ventas.Add(Venta);
        _db.SaveChanges();
        TempData["Exito"] = "Venta registrada correctamente.";
        return RedirectToPage("Index");
    }

    private void CargarListas()
    {
        ClientesSelect = _db.Clientes.OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem(c.Nombre, c.Id.ToString())).ToList();
        Productos = _db.Productos.OrderBy(p => p.Nombre).ToList();
    }

    public class DetalleDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}