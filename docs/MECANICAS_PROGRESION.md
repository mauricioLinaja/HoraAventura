# TAREA 16 · Mecánicas y progresión RPG

## Cómo jugar

- Interactúa con un cristal violeta. Los grupos tienen dos, tres y tres adversarios, seguidos de un campeón. El primer cierre da 125 XP, 12 de Esencia y la reliquia de esa grieta. El desafío rejugable aumenta la salud de los rivales y da 70 XP y 6 de Esencia.
- Usa un pedestal junto a la baliza para equipar o retirar la reliquia que desbloqueaste. Hay dos ranuras por héroe y una tercera desde nivel 10. La XP y los desbloqueos se comparten con la campaña del Host. Las cargas y el equipo se guardan por héroe seleccionado.
- Pulsa **H** o **cruceta arriba** para curar 35 HP si tienes una carga. Las balizas recuperan las tres. Una esquiva consume un segmento de energía. Los tres segmentos se recargan de forma gradual.
- Interactúa con los elementos numerados de cada puzle dentro del plazo. El de braseros tiene un plazo más corto. Inicia cada contrarreloj en la primera marca y atraviesa las siguientes en orden para ganar una medalla. Los fragmentos y cofres forman el porcentaje de exploración de su reino.
- Sintoniza las balizas al visitarlas. Si el origen y un destino sintonizado tienen sus sellos, interactuar otra vez viaja al siguiente destino elegible en el circuito Dulce, Helado, Fuego y Nocheosfera.

## Datos de juego

Hasta el nivel 20 se gana un nivel por cada 100 XP, con +5 HP máximos y +1 de daño base por nivel. Las reliquias modifican daño, mitigación, curación, enfriamientos, movilidad, ralentización, quemadura, reanimación y daño de aliados según la pieza. El Esquema 2 migra los guardados del Esquema 1 conservando misiones, purificaciones, reclutas, sellos y cierre final.

El HUD puede leer `RealmPlayer.Progress`, `CurrentHealth`, `MaximumHealth`, `HealingCharges`, `DodgeEnergy`, `EnergySegments` y `UltimateCharge`. `QuestCampaign` expone reliquias, exploración, actividades y medallas. Se envían salud actual y máxima de 16 bits, energía y cargas por jugador en el protocolo 7. Los pesos, efectos y recompensas se aplican en el Host. Mundo Ooo contiene 55 NPC permanentes y 48 plazas de enemigos de grieta con IDs propios. Las plazas inactivas dejan de simularse y conservan sus índices para replicación. Los modelos de esas plazas usan instancias de prefab. El cambio redujo el archivo de escena generado de 29,65 MB a 6,21 MB.

Las pruebas automatizadas colocan a los héroes en los puntos de interés e invocan entradas de juego. La pasada de combate reduce la salud con golpes de prueba. El recorrido manual de las doce arenas y el ajuste de sus tiempos quedan abiertos para revisión.

## Resultados

- **Windows local.** PASS con 1 participantes en el build compacto. Cero errores de juego registrados.
- **LAN.** PASS con 2 participantes en el build compacto. Cero errores de juego registrados.
- **Unity Relay.** PASS con 2 participantes en el build compacto. Cero errores de juego registrados.
- **Compilación.** `Succeeded:0:0` en build-compact.txt.
- **Compilación.** `Succeeded:0:0` en build-final.txt.
- **Migración.** La sonda buscó JSON compacto y el guardado usa formato indentado. El análisis estructurado verificó el esquema 2, la purificación anterior, nuevos sellos y todos los registros de exploración.

[Resultados y coordenadas](evidence/tarea16/results.json).
