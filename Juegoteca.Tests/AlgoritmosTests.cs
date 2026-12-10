using Xunit;
using Juegoteca.Biblioteca.Algoritmos; // Verifica el namespace de tu clase Algoritmos
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class AlgoritmosTests
{
    [Fact]
    public void OrdenarPorTitulo_CatalogoDesordenado_OrdenaAlfabeticamente()
    {
        var catalogo = DatosPrueba.Catalogo();

        var ordenados = Algoritmos.OrdenarPorTitulo(catalogo);

        Assert.Equal("Celeste", ordenados[0].Titulo);
        Assert.Equal("Zelda: BOTW", ordenados[^1].Titulo);
    }

    [Fact]
    public void OrdenarPorHoras_Catalogo_OrdenaDeMenorAMayor()
    {
        var catalogo = DatosPrueba.Catalogo();

        var ordenados = Algoritmos.OrdenarPorHoras(catalogo);

        Assert.Equal("Tetris", ordenados[0].Titulo); // 5 horas
        Assert.Equal("Zelda: BOTW", ordenados[^1].Titulo); // 120 horas
    }

    [Fact]
    public void BusquedaBinaria_TituloExistente_EncuentraIndiceCorrecto()
    {
        var ordenados = Algoritmos.OrdenarPorTitulo(DatosPrueba.Catalogo());

        int indice = Algoritmos.BusquedaBinaria(ordenados, "Minecraft");

        Assert.True(indice >= 0);
        Assert.Equal("Minecraft", ordenados[indice].Titulo);
    }

    [Fact]
    public void BusquedaBinaria_TituloInexistente_RetornaMenosUno()
    {
        var ordenados = Algoritmos.OrdenarPorTitulo(DatosPrueba.Catalogo());

        int indice = Algoritmos.BusquedaBinaria(ordenados, "Juego Que No Existe");

        Assert.Equal(-1, indice);
    }
}