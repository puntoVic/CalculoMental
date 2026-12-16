namespace CalculoMental.Domain.Generacion;

internal static class AzarExtensiones
{
    public static T Elegir<T>(this Random azar, params ReadOnlySpan<T> opciones) => opciones[azar.Next(opciones.Length)];

    public static bool CaraOCruz(this Random azar) => azar.Next(2) == 0;
}
