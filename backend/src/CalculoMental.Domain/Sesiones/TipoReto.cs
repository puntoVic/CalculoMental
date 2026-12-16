namespace CalculoMental.Domain.Sesiones;

/// <summary>
/// Estrategia de cálculo mental que practica una sesión.
/// Catálogo inicial para 1.º de primaria; las reglas de generación de cada reto
/// se definirán en el motor de problemas (siguiente iteración).
/// </summary>
public enum TipoReto
{
    AmigosDel10,   // complementos a 10:          7 + ? = 10
    Dobles,        // dobles:                      6 + 6
    SumasHasta10,  // sumas con resultado ≤ 10:    4 + 3
    SumasHasta20,  // pasar la decena por el 10:   8 + 5 = 8 + 2 + 3
    RestasHasta10, // restas dentro del 10:        9 - 4
    RestasHasta20, // restas apoyándose en el 10: 14 - 6 = 14 - 4 - 2
}
