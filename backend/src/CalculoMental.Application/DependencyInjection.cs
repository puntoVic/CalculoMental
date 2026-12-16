using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CalculoMental.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Reloj inyectable: los casos de uso pasan "ahora" al dominio y los tests lo pueden congelar.
        services.TryAddSingleton(TimeProvider.System);

        // Aquí se registrarán los casos de uso (IniciarSesion, RegistrarRespuesta, FinalizarSesion).
        return services;
    }
}
