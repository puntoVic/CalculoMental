using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Restas hasta 20 apoyándose en el 10: 14 - 6 = 14 - 4 - 2.
/// <list type="number">
/// <item>Quitar las unidades → <c>14 - 4 = ?</c></item>
/// <item>Sin cruzar la decena → <c>15 - 3 = ?</c></item>
/// <item>Cruzando la decena por poco → <c>13 - 4 = ?</c></item>
/// <item>Cruzando la decena → <c>14 - 6 = ?</c></item>
/// <item>Como el 4, a veces con el sustraendo como incógnita → <c>13 - ? = 7</c></item>
/// </list>
/// </summary>
public sealed class RestasHasta20Generador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.RestasHasta20;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        switch (nivel.Valor)
        {
            case 1:
            {
                var unidades = azar.Next(1, 10);
                return Problema.Resta(10 + unidades, unidades, nivel);
            }
            case 2:
            {
                var unidades = azar.Next(1, 10);
                return Problema.Resta(10 + unidades, azar.Next(1, unidades + 1), nivel);
            }
            case 3:
            {
                var unidades = azar.Next(1, 9);
                var exceso = azar.Next(1, Math.Min(2, 9 - unidades) + 1); // cuánto se pasa de las unidades: 1 o 2
                return Problema.Resta(10 + unidades, unidades + exceso, nivel);
            }
            default:
            {
                var unidades = azar.Next(1, 9);
                var b = azar.Next(unidades + 1, 10); // b > unidades: obliga a cruzar el 10
                var incognita = nivel.Valor == 5 && azar.Next(3) == 0 ? Incognita.SegundoTermino : Incognita.Resultado;
                return Problema.Resta(10 + unidades, b, nivel, incognita);
            }
        }
    }
}
