using CalculoMental.Domain.Sesiones;

namespace CalculoMental.Domain.Generacion;

/// <summary>
/// Estrategia de generación de un tipo de reto. Añadir un reto nuevo es añadir una clase
/// que implemente esta interfaz, sin tocar el motor (principio abierto/cerrado).
/// </summary>
public interface IGeneradorReto
{
    TipoReto Reto { get; }

    /// <param name="azar">Inyectado para que las pruebas sean reproducibles con una semilla fija.</param>
    Problema Generar(NivelDificultad nivel, Random azar);
}
