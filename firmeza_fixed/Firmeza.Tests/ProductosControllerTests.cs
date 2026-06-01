using Firmeza.API.Controllers;
using Firmeza.API.Data;
using Firmeza.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Firmeza.Tests;

public class ProductosControllerTests
{
    private ApiDbContext CrearContextoEnMemoria()
    {
        var options = new DbContextOptionsBuilder<ApiDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApiDbContext(options);
    }

    [Fact]
    public async Task GetAll_SinProductos_RetornaListaVacia()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ProductosController(context);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Producto>>(ok.Value);
        Assert.Empty(lista);
    }

    [Fact]
    public async Task Create_ProductoValido_RetornaCreated()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ProductosController(context);
        var producto = new Producto
        {
            Nombre = "Laptop",
            Descripcion = "Laptop de prueba",
            Categoria = "Electrónica",
            Precio = 1500.00m,
            Stock = 10
        };

        var result = await controller.Create(producto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var productoCreado = Assert.IsType<Producto>(created.Value);
        Assert.Equal("Laptop", productoCreado.Nombre);
        Assert.Equal(1500.00m, productoCreado.Precio);
    }

    [Fact]
    public async Task GetById_ProductoInexistente_RetornaNotFound()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ProductosController(context);

        var result = await controller.GetById(9999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ProductoExistente_EliminaCorrectamente()
    {
        using var context = CrearContextoEnMemoria();
        var producto = new Producto { Nombre = "Eliminar", Precio = 10m, Stock = 1 };
        context.Productos.Add(producto);
        await context.SaveChangesAsync();

        var controller = new ProductosController(context);
        var result = await controller.Delete(producto.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(0, await context.Productos.CountAsync());
    }

    [Fact]
    public async Task GetAll_ConProductos_RetornaOrdenadosPorNombre()
    {
        using var context = CrearContextoEnMemoria();
        context.Productos.AddRange(
            new Producto { Nombre = "Zapatos", Precio = 80m, Stock = 5 },
            new Producto { Nombre = "Camisa", Precio = 30m, Stock = 20 },
            new Producto { Nombre = "Pantalón", Precio = 50m, Stock = 15 }
        );
        await context.SaveChangesAsync();

        var controller = new ProductosController(context);
        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Producto>>(ok.Value).ToList();
        Assert.Equal("Camisa", lista[0].Nombre);
        Assert.Equal("Pantalón", lista[1].Nombre);
        Assert.Equal("Zapatos", lista[2].Nombre);
    }

    [Fact]
    public async Task Update_IdNoCoincide_RetornaBadRequest()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ProductosController(context);
        var producto = new Producto { Id = 1, Nombre = "Test", Precio = 10m };

        var result = await controller.Update(99, producto);

        Assert.IsType<BadRequestResult>(result);
    }
}
