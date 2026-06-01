using Firmeza.API.Models;
using Xunit;

namespace Firmeza.Tests;

public class ProductoTests
{
    [Fact]
    public void Producto_ValoresPorDefecto_SonCorretos()
    {
        var producto = new Producto();

        Assert.Equal(string.Empty, producto.Nombre);
        Assert.Equal(string.Empty, producto.Descripcion);
        Assert.Equal(string.Empty, producto.Categoria);
        Assert.Equal(0m, producto.Precio);
        Assert.Equal(0, producto.Stock);
    }

    [Fact]
    public void Producto_AsignarPrecio_GuardaCorrectamente()
    {
        var producto = new Producto { Precio = 99.99m };
        Assert.Equal(99.99m, producto.Precio);
    }

    [Fact]
    public void Producto_StockNegativo_EsValorAsignado()
    {
        // Valida que el modelo acepta el valor; la validación de negocio va en el controlador
        var producto = new Producto { Stock = -5 };
        Assert.Equal(-5, producto.Stock);
    }

    [Theory]
    [InlineData("Electrónica")]
    [InlineData("Ropa")]
    [InlineData("Alimentos")]
    public void Producto_Categorias_SeAsignanCorrectamente(string categoria)
    {
        var producto = new Producto { Categoria = categoria };
        Assert.Equal(categoria, producto.Categoria);
    }

    [Fact]
    public void Producto_PrecioDecimal_MantienePrecision()
    {
        var producto = new Producto { Precio = 1234567.89m };
        Assert.Equal(1234567.89m, producto.Precio);
    }
}
