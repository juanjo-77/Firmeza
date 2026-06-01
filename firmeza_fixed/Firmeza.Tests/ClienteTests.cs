using Firmeza.API.Models;
using Xunit;

namespace Firmeza.Tests;

public class ClienteTests
{
    [Fact]
    public void Cliente_ValoresPorDefecto_SonCadenasVacias()
    {
        var cliente = new Cliente();

        Assert.Equal(string.Empty, cliente.Nombre);
        Assert.Equal(string.Empty, cliente.Documento);
        Assert.Equal(string.Empty, cliente.Correo);
        Assert.Equal(string.Empty, cliente.Telefono);
        Assert.Equal(string.Empty, cliente.Direccion);
    }

    [Fact]
    public void Cliente_AsignarNombre_GuardaCorrectamente()
    {
        var cliente = new Cliente { Nombre = "Juan Pérez" };
        Assert.Equal("Juan Pérez", cliente.Nombre);
    }

    [Fact]
    public void Cliente_AsignarDocumento_GuardaCorrectamente()
    {
        var cliente = new Cliente { Documento = "1234567890" };
        Assert.Equal("1234567890", cliente.Documento);
    }

    [Theory]
    [InlineData("juan@email.com")]
    [InlineData("maria@empresa.co")]
    [InlineData("test@test.org")]
    public void Cliente_CorreosValidos_SeAsignanCorrectamente(string correo)
    {
        var cliente = new Cliente { Correo = correo };
        Assert.Equal(correo, cliente.Correo);
    }

    [Fact]
    public void Cliente_IdPorDefecto_EsCero()
    {
        var cliente = new Cliente();
        Assert.Equal(0, cliente.Id);
    }
}
