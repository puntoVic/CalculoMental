using CalculoMental.Domain.Comun;
using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Tests.Sesiones;

public sealed class SesionCalculoTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 15, 17, 0, 0, TimeSpan.Zero);
    private static readonly NivelDificultad Nivel = NivelDificultad.Inicial;

    [Fact]
    public void Finalizar_calcula_la_metrica_de_la_sesion()
    {
        var sesion = SesionCon(true, true, true, false, true, true, false, true, true, true);

        Assert.Equal(3, sesion.RachaActual);

        var metrica = sesion.Finalizar(T0.AddMinutes(1));

        Assert.Equal(EstadoSesion.Completada, sesion.Estado);
        Assert.Same(metrica, sesion.Metrica);
        Assert.Equal(10, metrica.TotalProblemas);
        Assert.Equal(8, metrica.Aciertos);
        Assert.Equal(2, metrica.Errores);
        Assert.Equal(3, metrica.RachaMaxima);
        Assert.Equal(0.8, metrica.Precision, precision: 3);
        Assert.Equal(2, metrica.Estrellas);
        Assert.Equal(10, metrica.ProblemasPorMinuto, precision: 3);
        Assert.Equal(TimeSpan.FromSeconds(3), metrica.TiempoMedioRespuesta);
    }

    [Fact]
    public void No_admite_respuestas_despues_de_cerrar()
    {
        var sesion = SesionCon(true);
        sesion.Finalizar(T0.AddMinutes(1));

        Assert.Throws<ExcepcionDeDominio>(() =>
            sesion.RegistrarIntento(Problema.Suma(3, 7, Nivel), 10, TimeSpan.FromSeconds(1), T0.AddMinutes(2)));
    }

    [Fact]
    public void No_se_completa_una_sesion_sin_respuestas()
    {
        Assert.Throws<ExcepcionDeDominio>(() => SesionCon().Finalizar(T0.AddMinutes(1)));
    }

    [Fact]
    public void Abandonar_conserva_lo_respondido()
    {
        var conRespuestas = SesionCon(true, false);
        var sinRespuestas = SesionCon();

        conRespuestas.Abandonar(T0.AddMinutes(1));
        sinRespuestas.Abandonar(T0.AddMinutes(1));

        Assert.Equal(EstadoSesion.Abandonada, conRespuestas.Estado);
        Assert.Equal(2, conRespuestas.Metrica?.TotalProblemas);
        Assert.Null(sinRespuestas.Metrica);
    }

    [Fact]
    public void El_id_es_un_guid_v7_ordenado_por_tiempo()
    {
        Assert.Equal(7, SesionCon().Id.Version);
    }

    [Theory]
    [InlineData(10, 3)]
    [InlineData(9, 3)]
    [InlineData(8, 2)]
    [InlineData(7, 2)]
    [InlineData(6, 1)]
    [InlineData(0, 1)] // terminar siempre da al menos una estrella
    public void Las_estrellas_dependen_de_la_precision(int aciertos, int estrellasEsperadas)
    {
        var metrica = new Metrica(10, aciertos, 0, TimeSpan.FromSeconds(3), TimeSpan.FromMinutes(1));

        Assert.Equal(estrellasEsperadas, metrica.Estrellas);
    }

    [Theory]
    [InlineData(7, Operador.Suma, 3, Incognita.SegundoTermino, "7 + ? = 10", 3)]
    [InlineData(14, Operador.Resta, 6, Incognita.Resultado, "14 - 6 = ?", 8)]
    [InlineData(10, Operador.Resta, 3, Incognita.PrimerTermino, "? - 3 = 7", 10)]
    public void El_enunciado_oculta_la_incognita(int a, Operador operador, int b, Incognita incognita, string enunciado, int respuesta)
    {
        var problema = new Problema(a, operador, b, incognita, Nivel);

        Assert.Equal(enunciado, problema.Enunciado);
        Assert.Equal(respuesta, problema.RespuestaCorrecta);
    }

    [Fact]
    public void No_hay_restas_con_resultado_negativo()
    {
        Assert.Throws<ExcepcionDeDominio>(() => Problema.Resta(3, 5, Nivel));
    }

    private static SesionCalculo SesionCon(params bool[] aciertos)
    {
        var sesion = SesionCalculo.Iniciar(Guid.NewGuid(), TipoReto.AmigosDel10, Nivel, T0);

        for (var i = 0; i < aciertos.Length; i++)
        {
            var problema = Problema.Suma(3, 7, Nivel, Incognita.SegundoTermino);
            var respuesta = aciertos[i] ? problema.RespuestaCorrecta : problema.RespuestaCorrecta + 1;
            sesion.RegistrarIntento(problema, respuesta, TimeSpan.FromSeconds(3), T0.AddSeconds(5 * (i + 1)));
        }

        return sesion;
    }
}
