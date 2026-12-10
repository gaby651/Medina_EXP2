using Xunit;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class UsuarioTests
{
    [Fact]
    public void Constructor_ConNombreValido_CreaUsuarioSinColecciones()
    {
        // Arrange & Act
        var usuario = new Usuario("Ana");

        // Assert
        Assert.Equal("Ana", usuario.Nombre);
        Assert.Empty(usuario.Colecciones);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ConNombreVacio_LanzaArgumentException(string nombreInvalido)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Usuario(nombreInvalido));
    }

    [Fact]
    public void CrearColeccion_ConNombreValido_AgregaColeccionAlUsuario()
    {
        // Arrange
        var usuario = new Usuario("Ana");

        // Act
        usuario.CrearColeccion("Favoritos");

        // Assert
        Assert.True(usuario.Colecciones.ContainsKey("Favoritos"));
        Assert.Empty(usuario.Colecciones["Favoritos"]);
    }

    [Fact]
    public void UsuarioConColecciones_DatosPrueba_TienePendientesConCeleste()
    {
        // Arrange & Act
        var usuario = DatosPrueba.UsuarioConColecciones();

        // Assert
        Assert.Equal("Ana", usuario.Nombre);
        Assert.True(usuario.Colecciones.ContainsKey("Pendientes"));
        Assert.Single(usuario.Colecciones["Pendientes"]);
        Assert.Equal("Celeste", usuario.Colecciones["Pendientes"][0].Titulo);
    }

    [Fact]
    public void AgregarJuegoAColeccion_ColeccionInexistente_LanzaExcepcion()
    {
        // Arrange
        var usuario = new Usuario("Ana");
        var juego = DatosPrueba.Catalogo()[1]; // Hollow Knight

        // Act & Assert
        Assert.ThrowsAny<Exception>(() =>
            usuario.AgregarJuegoAColeccion("NoExiste", juego));
    }
}