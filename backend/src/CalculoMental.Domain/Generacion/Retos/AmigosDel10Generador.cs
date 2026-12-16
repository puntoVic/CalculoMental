using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Amigos del 10 (complementos a 10): la base de "pasar por la decena" en sumas y restas.
/// <list type="number">
/// <item>Parejas fáciles: 5+5, 9+1, 8+2 → <c>8 + ? = 10</c></item>
/// <item>Todas las parejas → <c>7 + ? = 10</c></item>
/// <item>Incógnita en cualquier sumando → <c>? + 3 = 10</c></item>
/// <item>También como resta → <c>10 - 3 = ?</c></item>
/// <item>Todas las formas → <c>10 - ? = 7</c></item>
/// </list>
/// </summary>
public sealed class AmigosDel10Generador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.AmigosDel10;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        var a = nivel.Valor == 1 ? azar.Elegir(1, 2, 5, 8, 9) : azar.Next(1, 10);
        var forma = nivel.Valor switch
        {
            1 or 2 => 0,
            3 => azar.Next(2),
            4 => azar.Next(3),
            _ => azar.Next(4),
        };

        return forma switch
        {
            0 => Problema.Suma(a, 10 - a, nivel, Incognita.SegundoTermino),   // a + ? = 10
            1 => Problema.Suma(10 - a, a, nivel, Incognita.PrimerTermino),    // ? + a = 10
            2 => Problema.Resta(10, a, nivel),                                // 10 - a = ?
            _ => Problema.Resta(10, 10 - a, nivel, Incognita.SegundoTermino), // 10 - ? = a
        };
    }
}
