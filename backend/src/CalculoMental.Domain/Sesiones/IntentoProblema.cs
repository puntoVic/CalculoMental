namespace CalculoMental.Domain.Sesiones;

/// <summary>
/// Una respuesta del niño a un problema.
/// </summary>
/// <param name="Orden">Posición dentro de la sesión, empezando en 1.</param>
/// <param name="Problema">Problema que se le planteó.</param>
/// <param name="RespuestaDada">Número que tecleó.</param>
/// <param name="TiempoRespuesta">Medido en la tablet, para que la latencia de red no lo distorsione.</param>
/// <param name="RespondidoEn">Momento en que el servidor registró la respuesta.</param>
public sealed record IntentoProblema(
    int Orden,
    Problema Problema,
    int RespuestaDada,
    TimeSpan TiempoRespuesta,
    DateTimeOffset RespondidoEn)
{
    public bool EsCorrecto => RespuestaDada == Problema.RespuestaCorrecta;
}
