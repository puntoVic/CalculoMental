using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Dobles y casi dobles: 6 + 7 se resuelve como 6 + 6 + 1.
/// <list type="number">
/// <item>Dobles hasta 5 → <c>4 + 4 = ?</c></item>
/// <item>Dobles hasta 10 → <c>8 + 8 = ?</c></item>
/// <item>Casi dobles → <c>6 + 7 = ?</c></item>
/// <item>Casi dobles en cualquier orden → <c>7 + 6 = ?</c></item>
/// <item>Mezcla, incluido el doble inverso → <c>6 + ? = 12</c></item>
/// </list>
/// </summary>
public sealed class DoblesGenerador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.Dobles;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        var n = azar.Next(1, nivel.Valor switch { 1 => 6, 2 => 11, _ => 10 });

        return nivel.Valor switch
        {
            1 or 2 => Problema.Suma(n, n, nivel),
            3 => Problema.Suma(n, n + 1, nivel),
            4 => azar.CaraOCruz() ? Problema.Suma(n, n + 1, nivel) : Problema.Suma(n + 1, n, nivel),
            _ => azar.Next(3) switch
            {
                0 => Problema.Suma(n, n, nivel, Incognita.SegundoTermino),
                1 => Problema.Suma(n, n + 1, nivel),
                _ => Problema.Suma(n + 1, n, nivel),
            },
        };
    }
}
