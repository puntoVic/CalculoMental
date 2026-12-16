using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Restas dentro del 10.
/// <list type="number">
/// <item>Restar 1 o 2 (contar hacia atrás) → <c>7 - 2 = ?</c></item>
/// <item>Restar al 10 (amigos del 10 al revés) → <c>10 - 4 = ?</c></item>
/// <item>Cualquier resta dentro del 10 → <c>9 - 5 = ?</c></item>
/// <item>Sustraendo que falta → <c>9 - ? = 4</c></item>
/// <item>Incógnita en cualquier casilla → <c>? - 5 = 4</c></item>
/// </list>
/// </summary>
public sealed class RestasHasta10Generador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.RestasHasta10;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        switch (nivel.Valor)
        {
            case 1:
            {
                var b = azar.Elegir(1, 2);
                return Problema.Resta(azar.Next(b + 1, 11), b, nivel);
            }
            case 2:
                return Problema.Resta(10, azar.Next(1, 10), nivel);
            default:
            {
                var a = azar.Next(2, 11);
                var b = azar.Next(1, a); // resultado ≥ 1
                var incognita = nivel.Valor switch
                {
                    4 => Incognita.SegundoTermino,
                    5 => azar.Elegir(Incognita.Resultado, Incognita.PrimerTermino, Incognita.SegundoTermino),
                    _ => Incognita.Resultado,
                };
                return Problema.Resta(a, b, nivel, incognita);
            }
        }
    }
}
