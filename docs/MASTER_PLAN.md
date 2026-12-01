# Plan maestro de Hora Aventura: Fractured Realms

Este documento registra el plan indicado por el equipo. El estado, las pruebas y las revisiones se llevan en [TASK_BOARD.md](TASK_BOARD.md), [TEST_RESULTS.md](TEST_RESULTS.md) y [REVIEW_LOG.md](REVIEW_LOG.md).

## Juego

Aventura 3D cartoon en español para Windows PC, en tercera persona y con cooperativo online de uno a cinco jugadores. La Fractura corrompe a habitantes y gobernantes de Ooo. El grupo explora, conversa, resuelve misiones, combate, purifica enemigos, rescata aliados y abre portales. Los NPC liberados se reúnen para la batalla final de cuatro fases y la purificación de los gobernantes.

- **Reino Dulce.** Rescate, exploración y defensa.
- **Reino Helado.** Puzles, plataformas y recuperación de aliados.
- **Reino de Fuego.** Combate, desafíos volcánicos y protección.
- **Nocheosfera.** Misterio, demonios, portales y puzles.

Las fuentes de personajes y sus variantes están en [ASSET_INVENTORY.md](ASSET_INVENTORY.md). El movimiento combina caminata, carrera, salto, esquiva e interacción. La cámara inicial se ajustará alrededor de 4,5 m y 65° de campo visual, con ratón, seguimiento suave y colisión. Los ataques añaden especiales, definitivas, combos y efectos de energía que permitan leer al enemigo. Las cinemáticas cubren descenso inicial, llegadas, portales, jefes, reunión de aliados, batalla final y victoria.

## Secuencia de tareas

0. **TAREA 00 · Auditoría.** Verificar Unity, repositorio y recursos, proponer arquitectura y entregar la evidencia a Antigravity.
1. **TAREA 01 · Exportación.** Comprobar modelos, rigs, materiales y Actions. Conservar los originales y exportar FBX y texturas con manifiesto.
2. **TAREA 02 · Personajes.** Importar FBX, configurar rigs, clips, materiales y prefabs, y verificar la escena CharacterShowcase.
3. **TAREA 03 · Mapas.** Integrar los cuatro reinos, terreno, colisiones, iluminación, spawns y portales.
4. **TAREA 04 · Controlador.** Movimiento, carrera, salto, esquiva, cámara, animación e interacción.
5. **TAREA 05 · Combate.** Salud, impactos, ataques, habilidades, combos, efectos y purificación de enemigos.
6. **TAREA 06 · NPC.** NavMesh, patrulla, diálogo, amenaza, huida, persecución, corrupción y reclutamiento.
7. **TAREA 07 · Misiones.** Objetivos, progreso, recompensas e interacciones para misiones principales y secundarias.
8. **TAREA 08 · Multijugador.** Host y clientes, salas privadas por código, selección de personaje, preparación, spawn, sincronización, viajes, guardado y misiones compartidas.
9. **TAREA 09 · Lobby 3D.** Presentación original con cinco plataformas y personajes en Idle, selección, código de sala, botones JUGAR y LISTO, estados, cuatro portales decorativos y cinemática de inicio.
10. **TAREA 10 · Campaña.** Integrar las misiones de los cuatro reinos.
11. **TAREA 11 · Jefes.** Crear los enfrentamientos cooperativos con los gobernantes corrompidos.
12. **TAREA 12 · Batalla final.** Reunir los aliados rescatados, integrar la cinemática, cuatro fases y purificación.
13. **TAREA 13 · Optimización y QA (Base).** Revisar rendimiento, errores, red y estabilidad del prototipo por escenas.
14. **TAREA 14 · Mundo conectado y barreras.** Unir los cuatro reinos en una sola escena continua (`MundoOoo.unity`) con puentes transitables, aparición simultánea por reino para los jugadores, barreras fronterizas desbloqueables por misiones, atmósfera regional y culling/interés espacial (`docs/EXPANSION_WORLD_GAMEPLAY_SPEC.md`).
15. **TAREA 15 · Todos los modelos y vida animada.** Integrar el 100 % de los 37 prefabs de Blender (incluidos los 9 prefabs aún sin usar), rutinas vivas con el repertorio completo de los 561 clips exportados, combos enemigos multi-ataque, aliados reclutados que combaten activamente y sistema cooperativo Abatido/Reanimar.
16. **TAREA 16 · Mecánicas rejugables y progresión RPG.** Grietas de la Fractura por oleadas, niveles de héroe (1–20), 12 Reliquias de Ooo equipables, puzles ambientales por reino, desafíos contrarreloj de anillos, balizas de viaje rápido entre reinos abiertos y coleccionables del Enchiridión.
17. **TAREA 17 · Gran campaña expandida.** Ampliar a 28+ misiones principales y secundarias multi-etapa en español a través del continente conectado.
18. **TAREA 18 · Rediseño completo del HUD Premium.** Reemplazar todos los paneles `OnGUI` de partida por `Assets/_HoraAventura/UI/GameplayHUD/` siguiendo con fidelidad [`docs/GAMEPLAY_HUD_REDESIGN_SPEC.md`](GAMEPLAY_HUD_REDESIGN_SPEC.md) y [`docs/evidence/hud/gameplay_hud_reference.jpg`](evidence/hud/gameplay_hud_reference.jpg) (banner del reino y distancia real, retrato y barras del héroe, brújula dinámica, minimapa circular funcional con retrato del jugador y mapas por reino, misión activa con casillas, barras de salud de hasta 4 compañeros, 4 habilidades con cooldown radial, controles ocultables e indicador contextual `[E]`, validado en 1080p, 1440p y 768p).
19. **TAREA 19 · Optimización y QA del mundo conectado + HUD.** Perfilar FPS, CPU, GPU, draw calls, memoria, GC y ancho de banda en `MundoOoo.unity` con el HUD Premium activo y 1 a 5 jugadores repartidos en distintos reinos simultáneamente por LAN y Unity Relay.
20. **TAREA 20 · Build Windows.** Preparar el ejecutable Release final para Windows x64 y la documentación integral de entrega únicamente tras aprobar `TAREAS 14–19`.

## Flujo de desarrollo

Codex desarrolla, prepara pruebas y documenta. Antigravity revisa arquitectura, código, integración Blender–Unity y evidencia. Cada tarea usa una rama `feature/*` y un punto de recuperación. Codex publica la rama para revisión, atiende hallazgos y registra la siguiente revisión. La integración y el inicio de la siguiente fase esperan la aprobación registrada de Antigravity.

Unity MCP es la vía de edición del Editor. Se usarán componentes, prefabs y herramientas del motor para evitar scripts innecesarios. El C# se reserva para reglas y sistemas que requieran lógica propia. Git, documentación y Blender usan sus herramientas correspondientes. Una edición de Unity fuera de MCP se acuerda cuando la herramienta necesaria no está expuesta.
