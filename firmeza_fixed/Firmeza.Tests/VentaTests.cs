using Firmeza.API.Models;
using Xunit;

namespace Firmeza.Tests;

public class VentaTests
{
    [Fact]
    public void Venta_ListaDetalles_InicializaVacia()
    {
        var venta = new Venta();
        Assert.NotNull(venta.Detalles);
        Assert.Empty(venta.Detalles);
    }

    [Fact]
    public void Venta_FechaPorDefecto_EsUtcNow()
    {
        var antes = DateTime.UtcNow.AddSeconds(-1);
        var venta = new Venta();
        var despues = DateTime.UtcNow.AddSeconds(1);

        Assert.True(venta.Fecha >= antes && venta.Fecha <= despues);
    }

    [Fact]
    public void Venta_AgregarDetalle_IncrementaLista()
    {
        var venta = new Venta();
        venta.Detalles.Add(new DetalleVenta { Cantidad = 2, PrecioUnitario = 10m });

        Assert.Single(venta.Detalles);
    }

    [Fact]
    public void Venta_Total_SeAsignaCorrectamente()
    {
        var venta = new Venta { Total = 250.75m };
        Assert.Equal(250.75m, venta.Total);
    }

    [Fact]
    public void Venta_IVA_SeAsignaCorrectamente()
    {
        var venta = new Venta { IVA = 47.64m };
        Assert.Equal(47.64m, venta.IVA);
    }

    [Fact]
    public void Venta_ClienteId_SeAsignaCorrectamente()
    {
        var venta = new Venta { ClienteId = 42 };
        Assert.Equal(42, venta.ClienteId);
    }
}
