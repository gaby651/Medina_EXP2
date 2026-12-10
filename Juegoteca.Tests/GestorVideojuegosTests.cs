using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

uusing Xunit;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests;

public class GestorVideojuegosTests
{
    [Fact]
    public void GestorPoblado_ContieneOchoVideojuegos()
    {
        var gestor = DatosPrueba.GestorPoblado();

        var todos = gestor.ObtenerTodos(); // Ajusta si tu método se llama Listar() o Juegos

        Assert.Equal(8, todos.Count);
    }

    [Fact]
    public void AgregarJuego_JuegoNuevo_IncrementaCantidad()
    {
        var gestor = DatosPrueba.GestorPoblado();
        var nuevo = new Videojuego("Cuphead", "Studio MDHR", 15);

        gestor.AgregarJuego(nuevo);

        Assert.Equal(9, gestor.ObtenerTodos().Count);
    }

    [Fact]
    public void BuscarPorTitulo_TituloExistente_RetornaElJuego()
    {
        var gestor = DatosPrueba.GestorPoblado();

        var encontrado = gestor.BuscarPorTitulo("Hollow Knight");

        Assert.NotNull(encontrado);
        Assert.Equal("Team Cherry", encontrado.Desarrollador);
    }

    [Fact]
    public void EliminarJuego_TituloExistente_LoQuitaDelGestor()
    {
        var gestor = DatosPrueba.GestorPoblado();

        var eliminado = gestor.EliminarJuego("Tetris");

        Assert.True(eliminado);
        Assert.Equal(7, gestor.ObtenerTodos().Count);
    }
}