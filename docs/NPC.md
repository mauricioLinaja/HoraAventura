# TAREA 06 · NPC e inteligencia artificial

## Recorrido en Unity

Abre `ReinoDulce.unity` en Unity 6000.5.6f1 y entra en Play Mode.

- Quédate cerca de la llegada para ver a los residentes alternar reposo y patrulla. Acércate a uno y pulsa **E** para hablar. Pulsa **E** de nuevo para confirmar el diálogo.
- Acércate al Guardia Banana corrompido. Al tenerte a la vista, se alerta, te persigue y avisa antes de atacar. Los residentes cercanos huyen. Una pared interrumpe la detección y al salir del alcance, el guardia vuelve a su puesto.
- Usa los controles de combate para debilitarlo. Pulsa **E** para purificarlo y de nuevo para reclutarlo. El aliado te sigue dentro del reino.
- En Reino de Fuego, observa a Flambo y Princesa Flama. En Nocheosfera, observa a Hunson, Flambo y Marceline corrompida. Los flotantes siguen rutas sobre terreno navegable, con altura variable y comprobación de espacio encima.

## Estados y movimiento

Cada reino tiene un encuentro corrompido y tres NPC residentes. Los marcadores de aparición de la TAREA 03 siguen disponibles. Las patrullas nuevas tienen dos puntos comprobados sobre la NavMesh horneada. `NavMeshAgent` controla el desplazamiento y el Animator Generic reproduce los clips con Root Motion apagado. Cuando falta un clip dedicado, el NPC usa el clip compatible más cercano de su banco.

`Idle` y `Patrol` alternan por llegada y espera. `Talk` y `Interact` se activan con E. Ante una amenaza local, los residentes entran en `Flee`. Los hostiles pasan de `Corrupted` a `Alert` y `Combat` si detectan a un jugador vivo y visible. El golpe conserva el objetivo que vio al comenzar el aviso. Fuera de rango, el hostil intenta volver al puesto. `Weakened`, `Purified` y `Ally` conservan el mismo objeto e intercambian su presentación.

Las decisiones cercanas se escalonan por NPC. Lejos de los jugadores se reduce la frecuencia y se suspende la patrulla. El perfilado mide el tiempo de la marca `HoraAventura.NPC.Decisions` en el hilo principal del Editor. Las mediciones cubren decisiones de IA. El presupuesto total de renderizado, animación y navegación se evaluará en la TAREA 13.

El reclutamiento de esta entrega vive en la escena actual. El guardado de campaña, las misiones y la sincronización cooperativa pertenecen a sus hitos.

[Resultados de Play Mode](TEST_RESULTS.md#tarea-06--27-de-noviembre-de-2026).
