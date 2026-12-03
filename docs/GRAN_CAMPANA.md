
# Gran campaña de Mundo Ooo

En cada reino se puede comenzar con sus fronteras cerradas. Hay cuatro capítulos principales encadenados por reino y tres encargos secundarios. Al completar el reconocimiento, el equipo alinea los pedestales y cierra dos grietas. La tercera aloja la defensa del ritual. La purificación del gobernante completa el sello y abre la salida hacia el Cruce Central. El portal del Santuario requiere los cuatro sellos.

## Capítulos y encargos

### Reino Dulce

- La plaza en silencio, Azúcar bajo la grieta, La guardia de Canela y El juramento de caramelo.
- Cuatro colores en casa, La última ronda Banana y Los apuntes de Menta.

### Reino Helado

- Huellas sin regreso, El hielo resuena, Contra la ventisca y El Alfa vuelve a casa.
- Un paso sobre el hielo, Al filo del deslizamiento y El juramento de nieve.

### Reino de Fuego

- El faro se apaga, El ritmo de la fragua, Una llama en el puente y La corona entre brasas.
- Los aullidos de la manada, La carrera de los hermanos y Centinelas del puente.

### Nocheosfera

- Una voz al otro lado, Las llaves de la sombra, El círculo de vigilia y Romper el pacto.
- Las cuerdas del bajo, Ecos del Enchiridión y El juicio de las sombras. El juicio se ofrece con Hunson ya liberado y el sello reclamado.

## Reglas de progresión

- Cada defensa usa el conjunto de enemigos de la tercera grieta del reino. Los enemigos sin un jugador como objetivo se dirigen al PNJ del ritual y pueden interrumpirlo al agotar su resistencia. La defensa puede volver a empezar si el equipo cae, se aleja o pierde al PNJ. La grieta conserva su recompensa de exploración para una limpieza ordinaria posterior.
- Los PNJ de escolta recorren una ruta válida de NavMesh y esperan si quien los acompaña se aleja. La misión registra la llegada con el acompañante dentro del alcance.
- Puzles, medallas, grietas, cofres, fragmentos, purificaciones y reclutamientos ya registrados cuentan al llegar a su etapa. Los capítulos otorgan XP y Esencia de Luz al entregarse.
- El guardado conserva los actos previos, aliados, sellos y progreso RPG. Las defensas y escoltas finalizadas se guardan en un campo aditivo de la versión 2. El protocolo de sala pasa a 8 y requiere la misma versión en Host y clientes.
- Esquivar y regenerar la energía actualizan la simulación del Host, incluida su réplica a clientes. Una transacción de campaña copia la energía activa al guardado. Gastar o reponer una carga guarda los suministros inmediatamente.

## Contrato para el HUD de la TAREA 18

`QuestCampaign.QuestIds` enumera las misiones visibles del contexto activo. `TryGetQuestProgress(id, out progress)` entrega `Title`, `Summary`, `Secondary`, `Status`, `ObjectiveIndex`, `Objectives` y `ActivePosition`. Cada elemento de `Objectives` expone `Description`, `Current`, `Required` y `Position`.

`ActivePosition` señala al PNJ que ofrece o recibe la misión, o al componente real del objetivo en curso. En objetivos con varias grietas o piezas elegibles, apunta a la primera pendiente. Las ubicaciones de PNJ se consultan en vivo. Para la distancia en metros, utiliza `Vector3.Distance` desde la posición del jugador local. Los cambios de progreso se anuncian mediante `QuestCampaign.Changed`. Actualiza el vector de posición mientras se muestre un objetivo móvil.
