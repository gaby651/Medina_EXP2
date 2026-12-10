using Xunit;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests.Modelos;

public class VideojuegoTests
{
    [Fact]
    public void Constructor_ConDatosValidos_AsignaPropiedadesCorrectamente()
    {
        // Arrange & Act
        var juego = new Videojuego("Celeste", "Maddy Makes Games", 8);

        // Assert
        Assert.Equal("Celeste", juego.Titulo);
        Assert.Equal("Maddy Makes Games", juego.Desarrollador);
        Assert.Equal(8, juego.HorasJuego);
    }

    [Fact]
    public void CatalogoDePrueba_ContieneOchoVideojuegosValidos()
    {
        // Arrange
        var catalogo = DatosPrueba.Catalogo();

        // Act
        var primerJuego = catalogo[0];

        // Assert
        Assert.Equal(8, catalogo.Count);
        Assert.Equal("Celeste", primerJuego.Titulo);
    }

    [Theory]
    [InlineData("", "Team Cherry", 40)]
    [InlineData("   ", "Team Cherry", 40)]
    [InlineData("Hollow Knight", "", 40)]
    public void Constructor_ConTextosVacios_LanzaArgumentException(string titulo, string desarrollador, int horas)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Videojuego(titulo, desarrollador, horas));
    }

    [Fact]
    public void Constructor_ConHorasNegativas_LanzaArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Videojuego("Minecraft", "Mojang Studios", -5));
    }

    [Fact]
    public void ToString_RetornaInformacionDelVideojuego()
    {
        // Arrange
        var juego = DatosPrueba.Catalogo()[0]; // Celeste

        // Act
        var texto = juego.ToString();

        // Assert
        Assert.Contains("Celeste", texto);
    }
}