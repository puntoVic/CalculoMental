namespace CalculoMental.Domain.Comun;

/// <summary>
/// Se lanza cuando una operación violaría una regla del dominio.
/// La API la traducirá a una respuesta 409/422 con ProblemDetails.
/// </summary>
public sealed class ExcepcionDeDominio(string mensaje) : Exception(mensaje);
