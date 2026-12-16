using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Sumas con resultado hasta 10.
/// <list type="number">
/// <item>Sumar 1 o 2 (contar hacia delante) → <c>6 + 2 = ?</c></item>
/// <item>Sumar hasta 3 → <c>5 + 3 = ?</c></item>
/// <item>Cualquier suma hasta 10 → <c>4 + 5 = ?</c></item>
/// <item>Sumando que falta → <c>4 + ? = 9</c></item>
/// <item>Incógnita en cualquier casilla → <c>? + 5 = 9</c></item>
/// </list>
/// </summary>
public sealed class SumasHasta10Generador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.SumasHasta10;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        int a, b;
        if (nivel.Valor <= 2)
        {
            b = nivel.Valor == 1 ? azar.Elegir(1, 2) : azar.Next(1, 4);
            a = azar.Next(1, 11 - b);
        }
        else
        {
            var suma = azar.Next(2, 11);
            a = azar.Next(1, suma);
            b = suma - a;
        }

        var incognita = nivel.Valor switch
        {
            4 => Incognita.SegundoTermino,
            5 => azar.Elegir(Incognita.Resultado, Incognita.PrimerTermino, Incognita.SegundoTermino),
            _ => Incognita.Resultado,
        };

        return Problema.Suma(a, b, nivel, incognita);
    }
}
