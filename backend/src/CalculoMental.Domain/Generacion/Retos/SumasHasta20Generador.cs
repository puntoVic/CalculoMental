using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion.Retos;

/// <summary>
/// Sumas hasta 20 pasando por la decena: 8 + 5 = 8 + 2 + 3 (se apoya en los amigos del 10).
/// <list type="number">
/// <item>La decena más unidades → <c>10 + 4 = ?</c></item>
/// <item>Sumar a 9, al que solo le falta 1 → <c>9 + 6 = ?</c></item>
/// <item>Sumar a 8 o 9 cruzando la decena → <c>8 + 5 = ?</c></item>
/// <item>Cualquier sumando de 6 a 9 cruzando la decena → <c>7 + 6 = ?</c></item>
/// <item>Cualquier orden y a veces sumando que falta → <c>5 + ? = 13</c></item>
/// </list>
/// </summary>
public sealed class SumasHasta20Generador : IGeneradorReto
{
    public TipoReto Reto => TipoReto.SumasHasta20;

    public Problema Generar(NivelDificultad nivel, Random azar)
    {
        ArgumentNullException.ThrowIfNull(nivel);
        ArgumentNullException.ThrowIfNull(azar);

        switch (nivel.Valor)
        {
            case 1:
                return Problema.Suma(10, azar.Next(1, 10), nivel);
            case 2:
                return Problema.Suma(9, azar.Next(2, 10), nivel);
            case 3:
            {
                var a = azar.Elegir(8, 9);
                return Problema.Suma(a, azar.Next(11 - a, 10), nivel);
            }
            default:
            {
                var a = azar.Next(6, 10);
                var b = azar.Next(11 - a, 10); // garantiza a + b > 10
                if (nivel.Valor == 4)
                {
                    return Problema.Suma(a, b, nivel);
                }

                var incognita = azar.Next(3) == 0 ? Incognita.SegundoTermino : Incognita.Resultado;
                return azar.CaraOCruz() ? Problema.Suma(a, b, nivel, incognita) : Problema.Suma(b, a, nivel, incognita);
            }
        }
    }
}
