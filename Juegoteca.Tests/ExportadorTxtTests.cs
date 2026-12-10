using Juegoteca.Biblioteca.Exportadores; // Verifica el namespace de tu Exportador
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;
using System.IO;
using Xunit;

namespace Juegoteca.Tests;

public class ExportadorTxtTests
{
    [Fact]
    public void Exportar_CatalogoValido_CreaArchivoConContenido()
    {
        var catalogo = DatosPrueba.Catalogo();
        var exportador = new ExportadorTxt();
        string rutaTemporal = Path.Combine(Path.GetTempPath(), $"test_juegoteca_{Guid.NewGuid()}.txt");

        try
        {
            exportador.Exportar(catalogo, rutaTemporal);

            Assert.True(File.Exists(rutaTemporal));
            string contenido = File.ReadAllText(rutaTemporal);
            Assert.Contains("Celeste", contenido);
            Assert.Contains("Zelda: BOTW", contenido);
        }
        finally
        {
            if (File.Exists(rutaTemporal))
                File.Delete(rutaTemporal);
        }
    }

    [Fact]
    public void Exportar_ListaVacia_CreaArchivoSinRomperse()
    {
        var exportador = new ExportadorTxt();
        string rutaTemporal = Path.Combine(Path.GetTempPath(), $"test_vacio_{Guid.NewGuid()}.txt");

        try
        {
            exportador.Exportar(new List<Juegoteca.Biblioteca.Modelos.Videojuego>(), rutaTemporal);

            Assert.True(File.Exists(rutaTemporal));
        }
        finally
        {
            if (File.Exists(rutaTemporal))
                File.Delete(rutaTemporal);
        }
    }
}