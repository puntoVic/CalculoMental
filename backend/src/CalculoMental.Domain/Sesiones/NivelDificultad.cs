using System.Globalization;
using CalculoMental.Domain.Comun;

namespace CalculoMental.Domain.Sesiones;

/// <summary>
/// Objeto de valor: nivel de dificultad dentro de un reto (1 = introducción, 5 = dominio).
/// Es la palanca del motor adaptativo: sube con rachas de aciertos rápidos y baja con errores.
/// </summary>
public sealed record NivelDificultad
{
    public const int Minimo = 1;
    public const int Maximo = 5;

    public NivelDificultad(int valor)
    {
        if (valor is < Minimo or > Maximo)
        {
            throw new ExcepcionDeDominio($"El nivel de dificultad debe estar entre {Minimo} y {Maximo}.");
        }

        Valor = valor;
    }

    public int Valor { get; }

    public static NivelDificultad Inicial { get; } = new(Minimo);

    public NivelDificultad Subir() => Valor < Maximo ? new(Valor + 1) : this;

    public NivelDificultad Bajar() => Valor > Minimo ? new(Valor - 1) : this;

    public override string ToString() => Valor.ToString(CultureInfo.InvariantCulture);
}
