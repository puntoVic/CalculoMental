namespace CalculoMental.Domain.Sesiones;

/// <summary>Casilla del enunciado que el niño tiene que rellenar.</summary>
public enum Incognita
{
    Resultado,      // 7 + 3 = ?
    PrimerTermino,  // ? + 3 = 10
    SegundoTermino, // 7 + ? = 10
}
