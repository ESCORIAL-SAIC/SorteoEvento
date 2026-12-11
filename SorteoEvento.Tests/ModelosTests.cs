using SorteoEvento;

namespace SorteoEvento.Tests;

public class ModelosTests
{
    [Fact]
    public void Premio_ToString_MuestraDisponibles()
        => Assert.Equal("Tele (quedan 2/3)", new Premio { Descripcion = "Tele", Cantidad = 3, Disponibles = 2 }.ToString());

    [Fact]
    public void Premio_Inactivo_Lo_Indica()
        => Assert.EndsWith("[inactivo]", new Premio { Descripcion = "X", Activo = false }.ToString());

    [Fact]
    public void Evento_ToString_EsLaDescripcion()
        => Assert.Equal("Fiesta", new Evento { Descripcion = "Fiesta" }.ToString());
}
