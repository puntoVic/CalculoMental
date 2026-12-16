using CalculoMental.Domain.Comun;
using CalculoMental.Domain.Generacion.Retos;
using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion;

/// <summary>
/// Genera lotes de problemas en memoria delegando en el generador de cada reto.
/// Se piden lotes pequeños para que la tablet tenga siempre el siguiente problema listo,
/// sin esperar a la red entre un problema y otro.
/// </summary>
public sealed class MotorProblemas
{
    public const int MaximoPorLote = 20;

    private const int ReintentosAntiRepeticion = 20;

    private readonly Dictionary<TipoReto, IGeneradorReto> _generadores;

    public MotorProblemas(IEnumerable<IGeneradorReto> generadores)
    {
        ArgumentNullException.ThrowIfNull(generadores);

        _generadores = generadores.ToDictionary(g => g.Reto);

        var sinGenerador = Enum.GetValues<TipoReto>().Where(r => !_generadores.ContainsKey(r)).ToList();
        if (sinGenerador.Count > 0)
        {
            throw new InvalidOperationException($"Faltan generadores para: {string.Join(", ", sinGenerador)}.");
        }
    }

    public static MotorProblemas ConTodosLosRetos() => new(
    [
        new AmigosDel10Generador(),
        new DoblesGenerador(),
        new SumasHasta10Generador(),
        new SumasHasta20Generador(),
        new RestasHasta10Generador(),
        new RestasHasta20Generador(),
    ]);

    public IReadOnlyList<Problema> GenerarLote(TipoReto reto, NivelDificultad nivel, int cantidad, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        if (cantidad is < 1 or > MaximoPorLote)
        {
            throw new ExcepcionDeDominio($"Un lote tiene entre 1 y {MaximoPorLote} problemas.");
        }

        if (!_generadores.TryGetValue(reto, out var generador))
        {
            throw new ExcepcionDeDominio($"El reto '{reto}' no existe.");
        }

        var lote = new List<Problema>(cantidad);
        for (var i = 0; i < cantidad; i++)
        {
            lote.Add(SiguienteSinRepetir(generador, nivel, azar, lote));
        }

        return lote;
    }

    /// <summary>
    /// Evita repetir problemas dentro del lote. En niveles con pocos hechos posibles
    /// (p. ej. dobles hasta 5) se acaba repitiendo, pero nunca dos veces seguidas.
    /// </summary>
    private static Problema SiguienteSinRepetir(IGeneradorReto generador, NivelDificultad nivel, Random azar, List<Problema> lote)
    {
        var candidato = generador.Generar(nivel, azar);

        for (var i = 0; i < ReintentosAntiRepeticion && lote.Contains(candidato); i++)
        {
            candidato = generador.Generar(nivel, azar);
        }

        for (var i = 0; i < ReintentosAntiRepeticion && lote.Count > 0 && lote[^1] == candidato; i++)
        {
            candidato = generador.Generar(nivel, azar);
        }

        return candidato;
    }
}
