using CalculoMental.Domain.Generacion;
using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Tests.Generacion;

/// <summary>
/// Pruebas por propiedades: para cada reto y nivel se generan cientos de problemas
/// y se comprueba que todos cumplen las reglas pedagógicas de ese reto.
/// </summary>
public sealed class GeneradoresTests
{
    private const int Lotes = 25;

    private static readonly MotorProblemas Motor = MotorProblemas.ConTodosLosRetos();

    public static TheoryData<TipoReto, int> TodosLosRetosYNiveles()
    {
        var datos = new TheoryData<TipoReto, int>();
        foreach (var reto in Enum.GetValues<TipoReto>())
        {
            for (var nivel = NivelDificultad.Minimo; nivel <= NivelDificultad.Maximo; nivel++)
            {
                datos.Add(reto, nivel);
            }
        }

        return datos;
    }

    [Theory]
    [MemberData(nameof(TodosLosRetosYNiveles))]
    public void Cada_problema_cumple_las_reglas_de_su_reto_y_nivel(TipoReto reto, int valorNivel)
    {
        var nivel = new NivelDificultad(valorNivel);

        foreach (var problema in Generar(reto, nivel))
        {
            Assert.Equal(nivel, problema.Nivel);
            Assert.True(
                CumpleReglas(reto, problema),
                $"{reto} nivel {valorNivel}: '{problema.Enunciado}' (respuesta {problema.RespuestaCorrecta}) incumple las reglas.");
        }
    }

    [Theory]
    [MemberData(nameof(TodosLosRetosYNiveles))]
    public void Cada_nivel_ofrece_variedad(TipoReto reto, int valorNivel)
    {
        var distintos = Generar(reto, new NivelDificultad(valorNivel)).Distinct().Count();

        Assert.True(distintos >= 5, $"{reto} nivel {valorNivel} solo produce {distintos} problemas distintos.");
    }

    [Theory]
    [InlineData(TipoReto.AmigosDel10)]
    [InlineData(TipoReto.Dobles)]
    [InlineData(TipoReto.SumasHasta10)]
    [InlineData(TipoReto.SumasHasta20)]
    [InlineData(TipoReto.RestasHasta10)]
    [InlineData(TipoReto.RestasHasta20)]
    public void El_nivel_maximo_incluye_problemas_con_un_termino_desconocido(TipoReto reto)
    {
        var problemas = Generar(reto, new NivelDificultad(NivelDificultad.Maximo));

        Assert.Contains(problemas, p => p.Incognita != Incognita.Resultado);
    }

    private static List<Problema> Generar(TipoReto reto, NivelDificultad nivel)
    {
        var azar = new Random(((int)reto * 100) + nivel.Valor);
        return Enumerable.Range(0, Lotes)
            .SelectMany(_ => Motor.GenerarLote(reto, nivel, MotorProblemas.MaximoPorLote, azar))
            .ToList();
    }

    private static bool CumpleReglas(TipoReto reto, Problema p)
    {
        var n = p.Nivel.Valor;
        var esSuma = p.Operador == Operador.Suma;

        return reto switch
        {
            TipoReto.AmigosDel10 => esSuma
                ? p.Resultado == 10 && p.A >= 1 && p.B >= 1
                : p.A == 10 && p.B is >= 1 and <= 9,

            TipoReto.Dobles => esSuma && p.A >= 1 && p.B >= 1
                && Math.Abs(p.A - p.B) <= 1
                && (n > 1 || p.A <= 5)                          // nivel 1: dobles hasta 5
                && (n > 2 || p.A == p.B)                        // niveles 1-2: dobles exactos
                && (n is not (3 or 4) || Math.Abs(p.A - p.B) == 1), // niveles 3-4: casi dobles

            TipoReto.SumasHasta10 => esSuma && p.A >= 1 && p.B >= 1 && p.Resultado <= 10,

            TipoReto.SumasHasta20 => esSuma && p.Resultado is >= 11 and <= 19
                && (n == 1 || (p.A <= 9 && p.B <= 9)),          // desde el nivel 2 siempre cruza la decena

            TipoReto.RestasHasta10 => !esSuma && p.A <= 10 && p.B >= 1 && p.Resultado >= 1,

            TipoReto.RestasHasta20 => !esSuma && p.A is >= 11 and <= 19
                && (n <= 2 ? p.Resultado >= 10 : p.Resultado < 10), // desde el nivel 3 cruza la decena

            _ => false,
        };
    }
}
