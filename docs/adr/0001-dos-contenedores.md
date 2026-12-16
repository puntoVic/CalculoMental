# ADR 0001 · Dos contenedores en lugar de un microservicio por caja del diagrama

- **Estado:** aceptada (2026-12-15)
- **Contexto:** el diagrama inicial muestra cuatro servicios detrás de YARP (Autenticación/Perfiles,
  Progreso/Logros, Gestión de Juego y Generador). Hay un único usuario y el objetivo es coste $0
  en Azure Container Apps, lo que obliga a escalar a cero. Cada contenedor apagado tiene su propio
  arranque en frío, y en una cadena de servicios esas esperas se suman delante de un niño de 6 años.

## Decisión

Dos contenedores:

| Contenedor | Contenido | Estado | Ingress |
|---|---|---|---|
| `api` | Gateway YARP + módulos Perfiles, Sesiones y Progreso (Minimal APIs) | Con estado (Cosmos DB) | Externo |
| `motor` | Generador dinámico de problemas + dificultad adaptativa | Sin estado | Solo interno (`http://motor`) |

Los límites de los servicios del diagrama se mantienen como módulos dentro de `api`.

## Consecuencias

- Como mucho, dos arranques en frío. La PWA llamará a `/health` y a `/api/motor/health` al abrirse
  para despertar ambos contenedores antes de que el niño elija un reto.
- Separar un módulo en su propio contenedor solo exige añadir una ruta y un cluster en la sección
  `ReverseProxy` de `appsettings.json`; los clientes no cambian.
- Mantener una réplica siempre encendida (≈650 000 vCPU·s al mes con 0,25 vCPU) superaría la
  concesión gratuita de Container Apps (180 000 vCPU·s al mes), así que se descarta.
