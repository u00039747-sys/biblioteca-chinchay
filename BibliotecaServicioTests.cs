using Xunit;
using Biblioteca.Web.Services;
namespace Biblioteca.Tests;
public class BibliotecaServicioTests
{
    private static BibliotecaServicio Nuevo() => new();
    private static int Libro(BibliotecaServicio s, int cantidad = 2) => s.RegistrarLibro("El principito", "Antoine de Saint-Exupéry", cantidad).Id;

    [Fact] public void RegistrarLibro_DatosValidos_GuardaLibro() { var s=Nuevo(); var l=s.RegistrarLibro("Cien años de soledad","Gabriel García Márquez",3); Assert.Equal(3,l.EjemplaresDisponibles); }
    [Theory][InlineData(0)][InlineData(51)] public void RegistrarLibro_EjemplaresFueraDeRango_Falla(int n) { var s=Nuevo(); Assert.Throws<ArgumentOutOfRangeException>(()=>s.RegistrarLibro("Libro","Autor",n)); }
    [Fact] public void RegistrarLibro_TituloDuplicado_Falla() { var s=Nuevo(); Libro(s); Assert.Throws<InvalidOperationException>(()=>s.RegistrarLibro("EL PRINCIPITO","Otro",2)); }
    [Fact] public void RegistrarPrestamo_DescuentaEjemplar() { var s=Nuevo(); var id=Libro(s); s.RegistrarPrestamo("Ana",id,7); Assert.Equal(1,s.ListarLibros().Single().EjemplaresDisponibles); }
    [Fact] public void RegistrarPrestamo_SinEjemplares_Falla() { var s=Nuevo(); var id=Libro(s,1); s.RegistrarPrestamo("Ana",id,7); Assert.Throws<InvalidOperationException>(()=>s.RegistrarPrestamo("Luis",id,5)); }
    [Fact] public void RegistrarPrestamo_CuartoActivoDelLector_Falla() { var s=Nuevo(); var ids=Enumerable.Range(1,4).Select(i=>s.RegistrarLibro($"Libro {i}","Autor",1).Id).ToArray(); for(int i=0;i<3;i++)s.RegistrarPrestamo("Ana",ids[i],7); Assert.Throws<InvalidOperationException>(()=>s.RegistrarPrestamo("Ana",ids[3],7)); }
    [Fact] public void RegistrarPrestamo_PlazoDe15Dias_Falla() { var s=Nuevo(); var id=Libro(s); Assert.Throws<ArgumentOutOfRangeException>(()=>s.RegistrarPrestamo("Ana",id,15)); }
    [Fact] public void RegistrarDevolucion_RecuperaEjemplar() { var s=Nuevo(); var id=Libro(s,1); var p=s.RegistrarPrestamo("Ana",id,7); s.RegistrarDevolucion(p.Id); Assert.Equal(1,s.ListarLibros().Single().EjemplaresDisponibles); Assert.True(p.Devuelto); }
    [Fact] public void CalcularMulta_SinRetraso_Cero() { Assert.Equal(0m,BibliotecaServicio.CalcularMulta(new DateTime(2026,1,10),new DateTime(2026,1,10))); }
    [Fact] public void CalcularMulta_ConTresDiasRetraso_CuatroConCincuenta() { Assert.Equal(4.50m,BibliotecaServicio.CalcularMulta(new DateTime(2026,1,10),new DateTime(2026,1,13))); }
}
