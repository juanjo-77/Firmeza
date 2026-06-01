using Firmeza.API.Controllers;
using Firmeza.API.Data;
using Firmeza.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Firmeza.Tests;

public class ClientesControllerTests
{
    private ApiDbContext CrearContextoEnMemoria()
    {
        var options = new DbContextOptionsBuilder<ApiDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApiDbContext(options);
    }

    [Fact]
    public async Task GetAll_SinClientes_RetornaListaVacia()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ClientesController(context);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Cliente>>(ok.Value);
        Assert.Empty(lista);
    }

    [Fact]
    public async Task Create_ClienteValido_RetornaCreated()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ClientesController(context);
        var cliente = new Cliente
        {
            Nombre = "María García",
            Documento = "987654321",
            Correo = "maria@test.com",
            Telefono = "3001234567",
            Direccion = "Calle 10 #20-30"
        };

        var result = await controller.Create(cliente);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var clienteCreado = Assert.IsType<Cliente>(created.Value);
        Assert.Equal("María García", clienteCreado.Nombre);
        Assert.True(clienteCreado.Id > 0);
    }

    [Fact]
    public async Task GetById_ClienteExistente_RetornaCliente()
    {
        using var context = CrearContextoEnMemoria();
        var cliente = new Cliente { Nombre = "Test", Documento = "111" };
        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        var controller = new ClientesController(context);
        var result = await controller.GetById(cliente.Id);

        var ok = Assert.IsType<OkObjectResult>(result);
        var encontrado = Assert.IsType<Cliente>(ok.Value);
        Assert.Equal("Test", encontrado.Nombre);
    }

    [Fact]
    public async Task GetById_ClienteInexistente_RetornaNotFound()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ClientesController(context);

        var result = await controller.GetById(9999);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ClienteExistente_RetornaNoContent()
    {
        using var context = CrearContextoEnMemoria();
        var cliente = new Cliente { Nombre = "Eliminar", Documento = "222" };
        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        var controller = new ClientesController(context);
        var result = await controller.Delete(cliente.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(0, await context.Clientes.CountAsync());
    }

    [Fact]
    public async Task Update_IdNoCoincide_RetornaBadRequest()
    {
        using var context = CrearContextoEnMemoria();
        var controller = new ClientesController(context);
        var cliente = new Cliente { Id = 5, Nombre = "Test" };

        var result = await controller.Update(99, cliente);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task GetAll_ConVariosClientes_RetornaOrdenadosPorNombre()
    {
        using var context = CrearContextoEnMemoria();
        context.Clientes.AddRange(
            new Cliente { Nombre = "Zulma", Documento = "1" },
            new Cliente { Nombre = "Ana", Documento = "2" },
            new Cliente { Nombre = "Miguel", Documento = "3" }
        );
        await context.SaveChangesAsync();

        var controller = new ClientesController(context);
        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Cliente>>(ok.Value).ToList();
        Assert.Equal("Ana", lista[0].Nombre);
        Assert.Equal("Miguel", lista[1].Nombre);
        Assert.Equal("Zulma", lista[2].Nombre);
    }
}
