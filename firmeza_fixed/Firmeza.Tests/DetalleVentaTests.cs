using Firmeza.API.Models;
using Xunit;

namespace Firmeza.Tests;

public class DetalleVentaTests
{
    [Fact]
    public void DetalleVenta_Subtotal_EsCantidadPorPrecio()
    {
        var detalle = new DetalleVenta
        {
            Cantidad = 3,
            PrecioUnitario = 15.50m
        };

        Assert.Equal(46.50m, detalle.Subtotal);
    }

    [Fact]
    public void DetalleVenta_SubtotalCero_CuandoCantidadEsCero()
    {
        var detalle = new DetalleVenta
        {
            Cantidad = 0,
            PrecioUnitario = 100m
        };

        Assert.Equal(0m, detalle.Subtotal);
    }

    [Theory]
    [InlineData(1, 10.00, 10.00)]
    [InlineData(5, 20.00, 100.00)]
    [InlineData(10, 99.99, 999.90)]
    public void DetalleVenta_Subtotal_CalculaCorrectamente(int cantidad, double precio, double esperado)
    {
        var detalle = new DetalleVenta
        {
            Cantidad = cantidad,
            PrecioUnitario = (decimal)precio
        };

        Assert.Equal((decimal)esperado, detalle.Subtotal);
    }

    [Fact]
    public void DetalleVenta_ValoresPorDefecto_SonCero()
    {
        var detalle = new DetalleVenta();

        Assert.Equal(0, detalle.Id);
        Assert.Equal(0, detalle.VentaId);
        Assert.Equal(0, detalle.ProductoId);
        Assert.Equal(0, detalle.Cantidad);
        Assert.Equal(0m, detalle.PrecioUnitario);
    }
}
