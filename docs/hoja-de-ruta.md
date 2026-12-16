# Hoja de ruta

Documento vivo: se actualiza al cerrar cada iteración.

## Hecho

- **Backend .NET 10:** gateway YARP + Minimal APIs (`api`) y servicio interno `motor` ([ADR 0001](adr/0001-dos-contenedores.md)).
- **Motor de problemas:** 6 retos × 5 niveles generados en memoria y dificultad adaptativa.
- **PWA (React + Vite):** menú de retos, partida de 10 problemas y resultado con estrellas. El progreso se guarda en la tablet.

## Siguiente, por orden

### 1. Ayudas visuales · ✅ *hecho*
- Tras un fallo, la estrategia se ve dibujada con marcos de 10 y contada paso a paso:
  pasar por la decena (8 + 5 = 8 + 2 + 3), casi dobles (7 + 6 = 6 + 6 + 1) y restas
  tachando desde el final (14 − 6 = 14 − 4 − 2).
- Tras un fallo la partida ya no avanza sola: espera a que el niño mire y pulse «Seguir».
- El motor deja de repetir problemas entre un lote y el siguiente.

### 2. Modo «Números fugaces» (sumas encadenadas) · *nueva propuesta*
1. Antes de jugar se eligen **cuántos números** aparecerán y **cuánto dura** cada uno en pantalla.
2. Los números aparecen uno tras otro en ventanas emergentes y cada una se desvanece en el tiempo elegido.
3. El niño teclea la suma **antes de que desaparezca el último número**.

Supuestos iniciales (pendientes de confirmar):

| Decisión | Propuesta |
|---|---|
| Números | De una cifra (1-9), nunca el mismo dos veces seguidas |
| Cantidad | De 2 a 10 |
| Duración de cada número | Tortuga 3 s · Conejo 2 s · Guepardo 1 s |
| Aparición | Uno cada vez y en distinta posición; el siguiente sale cuando se apaga el anterior |
| Teclado | Activo desde el primer número |
| Si se acaba el tiempo | Se muestran todos los números y la suma correcta, sin castigo |
| Partida | 5 rondas con estrellas al final |
| Generación | En el motor, igual que el resto de retos (nunca en la PWA) |
| Dificultad | La elige el jugador; más adelante el motor podrá sugerirla |

### 3. Despliegue
Cosmos DB, los dos contenedores en Azure Container Apps y la PWA en Cloudflare Pages, para jugar instalada en la tablet.

### 4. Perfil, sesiones y recompensas
- Guardar perfil y sesiones en Cosmos DB.
- Logros, pegatinas, racha de días y récords personales.
- Repaso de los cálculos que más le cuestan.

### 5. Más modos y panel para padres
- Cinco dinámicas nuevas basadas en investigación: Puntos relámpago, La balanza, Duelo de cantidades, La máquina misteriosa y Carrera por la recta. Detalle y orden en [dinamicas.md](dinamicas.md).
- Contrarreloj, parejas del 10 y elegir entre 3 respuestas.
- Vista de evolución y de los cálculos en los que más falla.
