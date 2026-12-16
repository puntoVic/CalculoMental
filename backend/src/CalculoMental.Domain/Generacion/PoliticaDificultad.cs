using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion;

/// <summary>Respuesta reciente que la tablet envía para que el motor ajuste el nivel.</summary>
public sealed record ResultadoReciente(NivelDificultad Nivel, bool Correcto, TimeSpan TiempoRespuesta);

/// <summary>Umbrales de la dificultad adaptativa; se pueden ajustar en appsettings sin recompilar.</summary>
public sealed record ReglasDificultad
{
    /// <summary>Aciertos seguidos en el nivel actual necesarios para subir.</summary>
    public int AciertosParaSubir { get; init; } = 5;

    /// <summary>Cada uno de esos aciertos debe ser así de rápido: subir exige fluidez, no solo acertar.</summary>
    public TimeSpan TiempoMaximoParaSubir { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>Se baja si hay <see cref="FallosParaBajar"/> fallos entre las últimas <see cref="VentanaParaBajar"/> respuestas.</summary>
    public int VentanaParaBajar { get; init; } = 3;

    public int FallosParaBajar { get; init; } = 2;
}

/// <summary>
/// Decide el nivel del siguiente lote a partir de las respuestas recientes.
/// Solo cuentan las respuestas dadas en el nivel actual: tras un cambio de nivel se empieza
/// de cero, lo que evita que el nivel rebote arriba y abajo.
/// </summary>
public sealed class PoliticaDificultad
{
    private readonly ReglasDificultad _reglas;

    public PoliticaDificultad(ReglasDificultad reglas)
    {
        ArgumentNullException.ThrowIfNull(reglas);

        if (reglas.AciertosParaSubir < 1
            || reglas.TiempoMaximoParaSubir <= TimeSpan.Zero
            || reglas.FallosParaBajar < 1
            || reglas.VentanaParaBajar < reglas.FallosParaBajar)
        {
            throw new ArgumentException("Reglas de dificultad incoherentes.", nameof(reglas));
        }

        _reglas = reglas;
    }

    /// <param name="recientes">Respuestas en orden cronológico (la última es la más reciente).</param>
    public NivelDificultad SiguienteNivel(NivelDificultad actual, IReadOnlyList<ResultadoReciente> recientes)
    {
        ArgumentNullException.ThrowIfNull(actual);
        ArgumentNullException.ThrowIfNull(recientes);

        var enNivelActual = recientes.Where(r => r.Nivel == actual).ToList();

        // Bajar pronto protege la motivación: a los 6 años, varios fallos seguidos frustran.
        var ultimas = enNivelActual.TakeLast(_reglas.VentanaParaBajar);
        if (ultimas.Count(r => !r.Correcto) >= _reglas.FallosParaBajar)
        {
            return actual.Bajar();
        }

        var candidatas = enNivelActual.TakeLast(_reglas.AciertosParaSubir).ToList();
        var dominaElNivel = candidatas.Count == _reglas.AciertosParaSubir
            && candidatas.All(r => r.Correcto && r.TiempoRespuesta <= _reglas.TiempoMaximoParaSubir);

        return dominaElNivel ? actual.Subir() : actual;
    }
}
