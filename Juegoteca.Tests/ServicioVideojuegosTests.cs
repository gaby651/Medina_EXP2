using Xunit;
using Juegoteca.Biblioteca.Servicios; // Verifica el namespace de tu Servicio
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class ServicioVideojuegosTests
{
    [Fact]
    public void CalcularTotalHoras_GestorPoblado_SumaTodasLasHoras()
    {
        var gestor = DatosPrueba.GestorPoblado();
        var servicio = new ServicioVideojuegos(gestor);

        // 8 + 40 + 100 + 5 + 10 + 60 + 25 + 120 = 368
        var total = servicio.CalcularTotalHoras();

        Assert.Equal(368, total);
    }

    [Fact]
    public void FiltrarPorDesarrollador_Valve_RetornaSoloPortal2()
    {
        var gestor = DatosPrueba.GestorPoblado();
        var servicio = new ServicioVideojuegos(gestor);

        var resultado = servicio.FiltrarPorDesarrollador("Valve");

        Assert.Single(resultado);
        Assert.Equal("Portal 2", resultado[0].Titulo);
    }

    [Fact]
    public void ObtenerJuegoMasLargo_GestorPoblado_RetornaZeldaBOTW()
    {
        var gestor = DatosPrueba.GestorPoblado();
        var servicio = new ServicioVideojuegos(gestor);

        var masLargo = servicio.ObtenerJuegoMasLargo();

        Assert.NotNull(masLargo);
        Assert.Equal("Zelda: BOTW", masLargo.Titulo);
    }
}