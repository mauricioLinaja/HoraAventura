# Tablero de tareas

Estados válidos: `PENDING`, `IN_PROGRESS`, `BLOCKED`, `IN_REVIEW`, `CHANGES_REQUESTED`, `APPROVED` y `DONE`. `DONE` requiere pruebas documentadas y revisión aprobada. Cada registro desarrollado incluye objetivo, dependencias, archivos, implementación, pruebas, resultados, problemas y revisión.

## TAREA 00 · DONE

- **Objetivo.** Auditar Unity, Git, GitHub y Blender, proponer arquitectura y preparar una revisión reproducible.
- **Dependencias.** Editor del proyecto, fuentes Blender, copia de recuperación, acceso al remoto y Unity MCP.
- **Archivos.** Los ocho documentos del plan y [SKILLS_INVENTORY.md](SKILLS_INVENTORY.md). La rama de revisión añade el proyecto Unity base con sus `.meta` y amplía `.gitignore`. El único ajuste en la copia del proyecto elimina los identificadores locales de Unity Cloud.
- **Implementación.** Inspección de la escena, paquetes, scripts y consola, inventario de fuentes Blender, propuestas de arquitectura y expediente de revisión.
- **Pruebas y resultados.** [TEST_RESULTS.md](TEST_RESULTS.md). Se verificaron la lectura MCP, el arranque y la salida de Play Mode y la integridad de los archivos. El Test Framework carece de suites de juego que ejecutar.
- **Problemas.** La carpeta activa pertenecía al repositorio del perfil de Windows. La rama se preparó en un clon separado del remoto indicado. El CLI publica nombres MCP ambiguos para algunos comandos. Las formas faltantes y los puntos de exportación figuran en el inventario.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Informe completo, hallazgos, dictámenes sobre decisiones `D-005`/`D-006` y condiciones para TAREA 01 registrados en [REVIEW_LOG.md](REVIEW_LOG.md). Rama `feature/tarea-00-auditoria`. Autorizada la transición a **TAREA 01**.

## TAREA 01 · DONE

- **Objetivo.** Preparar desde Blender los FBX de mapas, jugables y NPC con las formas verificadas. Registrar texturas, materiales, rigs, clips y faltantes.
- **Dependencias.** TAREA 00 aprobada, fuentes de `PfinalBlender`, Blender 5.2.3 y Git LFS. Rama `feature/tarea-01-exportacion-blender` basada en `590647b`.
- **Archivos.** Entrega fuera de `Assets/` en `Exports/TAREA01/`, reglas `.gitattributes` y documentos de trazabilidad.
- **Implementación.** Cuatro mapas, cinco jugables y 32 entregas de NPC por variante. 43 FBX principales, 16 alternativas de malla con morfos y 14 PNG con [trazabilidad de fuentes](EXPORT_MANIFEST.md).
- **Pruebas y resultados.** [TEST_RESULTS.md](TEST_RESULTS.md) registra la lectura binaria de todos los FBX, comprobación de PNG, reimportaciones de muestra y verificación de la raíz MCP.
- **Problemas.** Queda validar en Unity el uso de las mallas alternativas con morfos y adaptar materiales y transiciones. Dos NPC carecen de fuentes verificables y algunas formas corrompidas dedicadas siguen pendientes.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 24 `.blend` de origen, 43 FBX principales, 16 `Modelo_Morfos.fbx`, 14 PNG y 561 clips en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-01--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 02**.

## TAREA 02 · DONE

- **Objetivo.** Importar los cinco jugables y las variantes NPC, preparar sus prefabs y verificar la escena `CharacterShowcase`.
- **Dependencias.** TAREA 01 aprobada en `10d5f23`, Unity `6000.5.6f1`, URP y Unity MCP en `HoraAventura-Revision`.
- **Condiciones.** Centrar las ocho Gomitas, cotejar 16 alternativas con morfos, usar avatares Generic y comprobar materiales y consola.
- **Archivos.** Prefabs, animaciones, materiales URP y escena CharacterShowcase bajo `Assets/_HoraAventura/`.
- **Pruebas y resultados.** 37 entradas y ocho cambios de forma comprobados en Play Mode, cero materiales rosados y cero errores de consola. [Guía de CharacterShowcase](CHARACTER_SHOWCASE.md) · [Resultados](TEST_RESULTS.md#tarea-02--27-de-noviembre-de-2026).
- **Problemas.** Unity descarta dos polígonos autointersectados en BMO durante la importación.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 996 `.meta`, 54 importadores Generic, 564 materiales URP, 37 Prefabs, pivotes de Gomitas, comparativa de morfos y Play Mode en vivo en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-02--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 03**.

## TAREA 03 · DONE

- **Objetivo.** Integrar Reino Dulce, Reino Helado, Reino de Fuego y Nocheosfera.
- **Dependencias.** TAREA 02 aprobada en `41040a4`, exportaciones de TAREA 01, Unity `6000.5.6f1`, URP, AI Navigation y Unity MCP.
- **Archivos.** Cuatro escenas con geometría, materiales, iluminación, colisiones, NavMesh y puntos de aparición. Los destinos se registran en la lista de escenas de compilación.
- **Pruebas y resultados.** 36 spawns y ocho viajes verificados en Play Mode. [Recorrido](MAP_INTEGRATION.md) · [Pruebas](TEST_RESULTS.md#tarea-03--27-de-noviembre-de-2026).
- **Problemas.** Unity descarta polígonos autointersectados al importar Nocheosfera.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 1.064 `.meta`, 5 FBX de mapas, 168 materiales URP, 4 escenas y NavMesh, 36 spawns, 8 cruces de portal y Play Mode en vivo en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-03--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 04**.

## TAREA 04 · DONE

- **Objetivo.** Locomoción y cámara en tercera persona con interacción base.
- **Dependencias.** TAREA 03 aprobada en `8f7cc30`, prefabs Generic, Input System y Unity MCP.
- **Implementación.** Controlador de jugador y cámara en los cuatro reinos, cinco controladores Animator y portales con interacción y spawn por personaje.
- **Pruebas.** Cinco jugables, colisión en pendientes y escalones de prueba, puente central, cámara contra un muro y viajes entre reinos. [Guía y pruebas](PLAYER_CONTROLLER.md).
- **Observación.** Dulce Princesa tiene una pose provisional de salto hasta disponer del clip de origen.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 1.084 `.meta`, 5 `Locomotion.controller`, `PlayerMotor`, `RealmPlayer`, `ThirdPersonCamera`, `WorldInteractable`, 7 colisionadores de puentes reparados y consola limpia en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-04--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 05**.

## TAREA 05 · DONE

- **Objetivo.** Combate, impacto, estados corrompidos, purificación y VFX.
- **Dependencias.** TAREA 04 aprobada en `e4c27d1`, prefabs Generic, Input System y Unity MCP.
- **Implementación.** Cinco perfiles y cuatro encuentros de prueba. El motor cede el Animator al combate durante ataques, reacciones y derrota.
- **Pruebas.** Cinco jugables y cuatro represalias de enemigos verificados en Play Mode. [Recorrido y resultados](COMBAT.md).
- **Observación.** Cuatro jugables reutilizan clips de su propio banco entre algunos movimientos de combate.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 1.099 `.meta`, 5 `CombatProfile`, 5 `Locomotion.controller` con 14 estados, `PlayerCombat`, `CombatTarget`, `CombatHealth`, `CombatEffects` desacoplado de daño y consola limpia en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-05--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 06**.

## TAREA 06 · DONE

- **Objetivo.** Estados, navegación, detección y reclutamiento de NPC.
- **Dependencias.** TAREA 05 aprobada en `5554ea8`, Animators Generic y AI Navigation 2.0.14.
- **Implementación.** 16 NPC en cuatro reinos, cinco con desplazamiento flotante. Diálogo local, huida, persecución, purificación y seguimiento de aliados.
- **Pruebas.** Play Mode en los cuatro reinos y perfilado de decisiones con 4 y 16 NPC. [Recorrido y pruebas](NPC.md).
- **Cobertura.** El aliado sigue al jugador durante la sesión del reino. Su registro de campaña y sincronización se integrarán en sus hitos.
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 1.101 `.meta`, `RealmNpc` (11 estados, vuelo con techo y hurtbox, `thinkOffset`, modo `dormant`), 16 NPC en los 4 reinos, `OverlapSphereNonAlloc`, selección dinámica de objetivo, perfilado (`p95 = 0.023 ms` con 16 NPC) y consola limpia en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-06--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 07**.

## TAREA 07 · DONE

- **Objetivo.** Diálogos estructurados, misiones, objetivos, condiciones, recompensas y guardado local.
- **Dependencias.** TAREA 06 aprobada en `0b92d70`, NPC, combate, navegación y Unity MCP.
- **Implementación.** Dos misiones principales, una secundaria, registro compartido entre reinos y respaldo versionado en disco. Criatura de Nieve reproduce `Base Layer.Walk`.
- **Pruebas.** Dos entregas completas, recarga del guardado, recuperación desde respaldo y continuidad entre reinos. [Guía y evidencia](QUESTS.md).
- **Revisión de Antigravity.** `APPROVED` (27 de noviembre de 2026). Verificados los 1.112 `.meta`, `QuestDefinition`, `QuestCampaign`, `CampaignSave` con escritura atómica `.tmp` y recuperación `.bak`, `QuestMarker`, 16 `npcId` en las 4 escenas, `Base Layer.Walk` en Criatura de Nieve y consola limpia en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-07--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 08**.

## TAREA 08 · DONE

- **Objetivo.** Cooperativo para 1 a 5 jugadores con salas por código, viajes y progreso compartido.
- **Dependencias.** TAREA 07 aprobada en `4697b5a`, Unity MCP y decisión D-005. Unity Cloud vinculado a la copia local de revisión.
- **Archivos.** Escena `SalaMultijugador`, paquetes oficiales y scripts de red, jugador, NPC, combate y campaña. [Guía de la entrega](MULTIPLAYER.md).
- **Implementación.** Un Host controla la simulación, la IA y el guardado. Los participantes reciben el estado de jugadores, NPC y campañas. El Host coordina el viaje del grupo.
- **Pruebas y resultados.** De 1 a 5 procesos Windows por conexión local y por Relay. Se verificaron los cuatro reinos, el ingreso tardío, la autoridad del Host y la salida de sala. [Resultados](TEST_RESULTS.md#tarea-08--30-de-noviembre-de-2026).
- **Cobertura pendiente.** Revisión visual con gráficos en el Editor y prueba en equipos y conexiones diferentes. La compilación en modo batch emitió un aviso del SDK sobre la sesión o el vínculo del Editor. Las salas de Relay funcionaron en los ejecutables.
- **Revisión de Antigravity.** `APPROVED` (30 de noviembre de 2026). Verificados los 1.118 `.meta`, NGO `2.14.0` + Multiplayer Services `2.5.0`, autoridad del Host en `RealmSession`, `RealmPlayer`, `RealmNpc`, `CombatTarget` y `QuestCampaign`, y las pruebas progresivas de 1 a 5 jugadores en `loopback` y `unity-relay` en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-08--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 09**.

## TAREA 09 · DONE

- **Objetivo.** Lobby 3D cooperativo con cinco plataformas, cuatro portales y cinemática de inicio, alineado visualmente con la referencia conceptual de `Fractured Realms`.
- **Dependencias.** TAREA 08 aprobada por Antigravity, Unity 6000.5.6f1, Unity MCP, uGUI 2.5.0, Cinemachine 3.1.8 y Timeline 1.8.12.
- **Implementación.** Escenario 3D del Santuario de los Portales (cinco pedestales escalonados con anillos emisivos y círculo rúnico central, cuatro arcos arquitectónicos 3D con gema superior y vórtices animados, pavimento pulido reflectante, columnas con estandartes, braseros, cristales y horizonte), interfaz `uGUI`/TMP con los 5 retratos renderizados desde los modelos del juego, panel derecho `ESCUADRA (1/5)` sincronizado, etiquetas compactas, sub-barra auto-ocultable en sala y cinemática de salida con Cinemachine y Timeline.
- **Pruebas.** Capturas reales a `1920 × 1080` en pre-sala y sala activa (`146.9 FPS`, CPU `6.74 ms`, GPU `5.17 ms`, `341 draw calls`, `0` warnings de fuentes TMP) y pasadas progresivas Windows de 1 a 5 jugadores por LAN y Unity Relay (`0` errores en 10 logs). [Guía](LOBBY.md) · [Especificación](LOBBY_REDESIGN_SPEC.md) · [Resultados](TEST_RESULTS.md#tarea-09--verificación-del-rediseño) · [Evidencia](evidence/tarea09/results.json).
- **Revisión de Antigravity.** `APPROVED` (30 de noviembre de 2026). Verificados en `ea776ee` los 890 assets con `.meta`, las capturas reales `pre-sala-1920x1080.png` y `sala-lista-1920x1080.png`, la resolución de los 5 hallazgos `HIGH`, el rendimiento a 1080p y las pruebas multijugador de 1 a 5 jugadores en LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-09--verificación-final-de-rediseño-y-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 10**.
## TAREA 10 · DONE

- **Objetivo.** Campaña de los cuatro reinos con cuatro misiones principales, cuatro rescates secundarios y diálogos en español.
- **Dependencias.** TAREA 09 aprobada en `db05853`, sistema de misiones (`TAREA 07`), multijugador (`TAREA 08`) y cuatro reinos (`TAREA 03`).
- **Implementación.** Ocho `QuestDefinition` conectadas a través de Reino Dulce, Reino Helado, Reino de Fuego y Nocheosfera (`12` Sellos de Luz), nuevos `QuestMarker` (`fuego.faro`, `noche.eco`), prioridad de diálogos en `QuestCampaign.DialogueFor()`, protección de reclutamiento tras purificación, diario con desplazamiento y sincronización cooperativa Host-Authoritative con respaldo `progress.json.bak`.
- **Pruebas.** Ocho entregas, doce sellos, cuatro aliados purificados y reclutados, recuperación desde respaldo en Play Mode y recorrido cooperativo LAN en los cuatro reinos con `0` errores de compilación ni runtime. [Guía](CAMPAIGN.md) · [Resultados](TEST_RESULTS.md#tarea-10--campaña-de-los-cuatro-reinos) · [Evidencia](evidence/tarea10/results.json).
- **Revisión de Antigravity.** `APPROVED` (30 de noviembre de 2026). Verificados en `c6c0ce9` el grafo completo de las 8 misiones contra los 16 NPC y 4 `QuestMarker`, `895` assets con `0` `.meta` faltantes, autoridad del Host en `QuestCampaign.cs` y las pruebas locales y LAN en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-10--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 11**.

## TAREA 11 · DONE

- **Objetivo.** Cinco jefes cooperativos con fases, ataques de área anunciados y purificación de campaña.
- **Dependencias.** TAREA 10 aprobada en `bd9a58e`, combate (`TAREA 05`), NPC (`TAREA 06`) y multijugador (`TAREA 08`).
- **Implementación.** `RealmBoss` Host-Authoritative con escalado de salud para 1 a 5 jugadores, avisos circulares URP (`LineRenderer` + `Chispas.mat`), transición al `50%` a Fase 2 (mayor radio/daño, menor tiempo de aviso y cambio de rig a `murcielago` en Marceline y `monstruosa` en Hunson), integración del Pingüino corrompido en Reino Helado, Guardián de Chicle en Reino Dulce y retorno a diálogo de campaña tras purificar a Princesa Flama y Hunson (`ProtocolVersion = 3`).
- **Pruebas.** Los cinco encuentros verificados en Play Mode y el Guardián de Chicle en cooperativo LAN progresivo de 1 a 5 procesos Windows (`650` HP, replicación en 4 clientes de aviso, Fase 2 y purificación, `0` errores de compilación ni runtime). [Guía](BOSSES.md) · [Resultados](TEST_RESULTS.md#tarea-11--jefes-cooperativos) · [Evidencia](evidence/tarea11/results.json).
- **Revisión de Antigravity.** `APPROVED` (30 de noviembre de 2026). Verificados en `633ace0` los `896` assets con `0` `.meta` faltantes, los 10 estados de ataque en `AnimatorController`, la compatibilidad con la campaña de `TAREA 10` y las pruebas locales y cooperativas de 1 a 5 procesos en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-11--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 12**.

## TAREA 12 · DONE

- **Objetivo.** Reunión de aliados, cuatro fases cooperativas, purificación y cierre persistente de la Fractura.
- **Dependencias.** TAREA 11 aprobada en `e46969d`, campaña (`TAREA 10`), jefes (`TAREA 11`), Timeline 1.8.12 y Cinemachine 3.1.8.
- **Implementación.** Escena `SantuarioFractura.unity` con `Navegacion.asset` y materiales URP, desbloqueada desde `Nocheosfera` tras entregar `noche.eco`; `FinalBattle.cs` Host-Authoritative con reunión de los 5 aliados reclutados (`roster` replicado y curación periódica), secuencias `Reunión en el Santuario.playable` y `El cierre de la Fractura.playable`, cuatro fases con tope de daño por umbral (`LimitPhaseDamage`), purificación persistente (`finalCompleted`) y `SendWorld` ampliado a `8192 B` con fragmentación fiable automática por encima de `1024 B` (`ProtocolVersion = 4`).
- **Pruebas.** Secuencia completa y persistencia verificadas en Play Mode, cinco partidas cooperativas LAN independientes de 1 a 5 procesos Windows (`cinematicsObserved == players`, `0` errores de runtime) y prueba de estrés de red con 5 jugadores y 24 NPC. [Guía](FINAL_BATTLE.md) · [Resultados](TEST_RESULTS.md#tarea-12--batalla-final) · [Evidencia](evidence/tarea12/results.json).
- **Revisión de Antigravity.** `APPROVED` (1 de diciembre de 2026). Verificados en `d4d8b1f` los `905` assets con `0` `.meta` faltantes, materiales URP de `Art/Final/`, las 4 poses en `AnimatorController`, la persistencia en `CampaignSave`, el crecimiento/fragmentación de `FastBufferWriter` y las pruebas locales y LAN de 1 a 5 procesos en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-12--informe-de-supervisión-técnica-antigravity). Autorizada la transición a **TAREA 13**.

## TAREA 13 · DONE

- **Objetivo.** Optimización y QA del lobby, los cuatro reinos, el Santuario y el recorrido cooperativo.
- **Dependencias.** TAREA 12 aprobada en `046fb28` y sistemas integrados de `TAREAS 00–12`.
- **Implementación.** Eliminación de asignaciones LINQ/cadenas por cuadro en `RealmLobbyView`, `RealmSessionLobby` y `RealmSession.Publish()` (`GC` en Lobby reducido de `1386` a `556 B/cuadro`), registro diferido en `NavMesh` de los 8 NPC de Helado y Fuego (`navmesh_log_messages: 8 → 0`) y grosor reforzado (`0.14 m`) en Fases 2–4 del Eco final.
- **Pruebas.** Perfilado antes/después en las 6 escenas (`80.4` a `204.5 FPS` en GTX 1650, `p95 <= 14.79 ms`), comprobación de suelo, cámara, colisión y `NavMesh` en Play Mode (`0` errores) y 4 recorridos cooperativos completos (`LAN` y `Unity Relay` con `2` y `5` jugadores, incluyendo desconexión y reingreso por código) desde el Lobby 3D hasta la victoria y regreso (`0` errores). [Matriz y método](OPTIMIZACION_QA.md) · [Métricas](evidence/tarea13/rendimiento.csv) · [Resultados](TEST_RESULTS.md#tarea-13--optimización-y-qa) · [Evidencia](evidence/tarea13/resultados.json).
- **Revisión de Antigravity.** `APPROVED` (1 de diciembre de 2026). Verificados en `0af5215` los `905` assets con `0` `.meta` faltantes, las optimizaciones de `GC`/red, la eliminación de los 8 avisos de `NavMesh`, las métricas de las 6 escenas y las 4 suites cooperativas completas en LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-13--informe-de-supervisión-técnica-y-qa-antigravity). Autorizada la transición al hito final **TAREA 14**.

## TAREA 14 · DONE

- **Objetivo.** Cuatro reinos unidos en `MundoOoo.unity`, aparición regional simultánea y fronteras físicas bloqueadas por misiones.
- **Dependencias.** TAREA 13 aprobada en `32d470e` y especificación [`EXPANSION_WORLD_GAMEPLAY_SPEC.md`](EXPANSION_WORLD_GAMEPLAY_SPEC.md).
- **Implementación.** Escena continua `MundoOoo.unity` (`FirstRealm = "MundoOoo"`) con los 4 reinos sin solapamiento en torno al Cruce Central, 8 puentes físicos transitables con `PuentesNavMesh.asset` (`34` tableros y `12` enlaces válidos), spawns cooperativos por reino, 4 actos regionales autónomos (`acto.dulce`, `acto.helado`, `acto.fuego`, `acto.noche`), 9 fronteras `RealmFrontierGate` con centinelas `FG_BlockPassage`/`FG_OpenPassage`, `RegionalStreamer` (celdas de `48 m` a `260 m` + niebla/ambiente por sector) y filtrado espacial a `95 m` en `RealmSession` (`ProtocolVersion = 5`).
- **Pruebas.** Verificación local (cruce físico sin carga de escena, persistencia de los 4 sellos e ida/vuelta a `SantuarioFractura`), cooperativo LAN y Unity Relay con 5 procesos simultáneos (`0` errores) y perfilado en GTX 1650 (`65.5` a `149.9 FPS` medios). [Guía y resultados](MUNDO_CONECTADO.md) · [Resultados](TEST_RESULTS.md#tarea-14--mundo-conectado) · [Evidencia](evidence/tarea14/results.json).
- **Revisión de Antigravity.** `APPROVED` (2 de diciembre de 2026). Verificados en `561eb83` los `920` assets con `0` `.meta` faltantes, las 8 rutas de puentes, la ausencia de deadlocks, el rendimiento por sector y las pruebas de 5 procesos en LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-14--informe-de-supervisión-técnica-y-arquitectura-de-mundo-antigravity). Autorizada la transición a **TAREA 15**.

## TAREA 15 · DONE

- **Objetivo.** Poblar `MundoOoo` con el 100 % de los modelos de Blender, dar vida animada a sus NPC y añadir aliados combatientes y reanimación cooperativa.
- **Dependencias.** TAREA 14 aprobada en `acf6172` y especificación [`EXPANSION_WORLD_GAMEPLAY_SPEC.md`](EXPANSION_WORLD_GAMEPLAY_SPEC.md).
- **Implementación.** `37 / 37` prefabs activos en `MundoOoo.unity` y `55` instancias de `RealmNpc` con IDs únicos; bancos contextuales `ambientClips`/`normalAmbientClips`, saludos, celebraciones, combos enemigos multi-clip, transiciones animadas de jefes (`secondForm` replicado), ataque real de aliados reclutados (`SupportLeader`), 5 hechizos de hielo en `Rey Helado` (incluido `Escudo de hielo`), gesto de victoria (`V`) y estado cooperativo `Abatido`/`Reanimar` al `40 %` de salud (`ProtocolVersion = 6`).
- **Pruebas.** Validación local de rutinas, combos y daño de aliado, y pruebas cooperativas con 5 procesos simultáneos en LAN y Unity Relay verificando caída y reanimación con `0` errores. [Guía](VIDA_ANIMADA.md) · [Resultados](TEST_RESULTS.md#tarea-15--vida-animada) · [Evidencia](evidence/tarea15/results.json).
- **Revisión de Antigravity.** `APPROVED` (3 de diciembre de 2026). Verificados independientemente en `b5578c5` los `37 / 37` prefabs en `MundoOoo.unity`, los `55` `npcId` únicos, `920` assets con `0` `.meta` faltantes y las pruebas de 5 procesos en LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-15--informe-de-supervisión-técnica-y-sistemas-de-animaciónia-antigravity). Autorizada la transición a **TAREA 16**.

## TAREA 16 · DONE

- **Objetivo.** Actividades rejugables, progresión RPG, exploración y datos reales para el HUD Premium.
- **Dependencias.** TAREA 15 aprobada en `70d991a` y especificación [`EXPANSION_WORLD_GAMEPLAY_SPEC.md`](EXPANSION_WORLD_GAMEPLAY_SPEC.md).
- **Implementación.** `12` arenas `FractureRift` (3 oleadas + Campeón de Élite y modo desafío, `48` combatientes instanciados bajo demanda), `Niveles 1–20`, `12` reliquias `OooRelic` con efectos activos de combate/movilidad/aliados, energía de esquiva (`3` segmentos), cargas curativas (`x3` con `H`), `84` nodos `WorldActivity` (`4` balizas condicionadas por sellos, `4` puzles, `4` circuitos contrarreloj con medallas, `20` fragmentos del Enchiridión, `16` cofres y `12` pedestales de reliquia), migración automática `CampaignSave.Schema = 2` y propiedades listas para el HUD en `ProtocolVersion = 7`.
- **Pruebas.** Compilación `Succeeded:0:0` (`0` errores, `0` advertencias), migración `Schema 1 → 2` verificada y pruebas en Windows local, LAN y Unity Relay con `0` errores de ejecución. [Guía](MECANICAS_PROGRESION.md) · [Resultados](TEST_RESULTS.md#tarea-16--mecánicas-y-progresión-rpg) · [Evidencia](evidence/tarea16/results.json).
- **Revisión de Antigravity.** `APPROVED` (3 de diciembre de 2026). Verificados independientemente en `aa994bb` las `12` grietas, los `84` nodos `WorldActivity`, los `103` `npcId` únicos, `929` assets con `0` `.meta` faltantes, los 12 efectos de reliquias y las pruebas locales, LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-16--informe-de-supervisión-técnica-y-sistemas-rpgmundo-abierto-antigravity). Autorizada la transición a **TAREA 17**.

## TAREA 17 · DONE

- **Objetivo.** Gran campaña expandida de 28+ misiones multi-etapa en español conectando los 4 reinos, las grietas, los puzles y las barreras fronterizas, más contratos de datos reales para el HUD Premium.
- **Dependencias.** TAREA 16 aprobada en `3782c59` y especificación [`EXPANSION_WORLD_GAMEPLAY_SPEC.md`](EXPANSION_WORLD_GAMEPLAY_SPEC.md).
- **Implementación.** `28` misiones en español (`16` capítulos regionales + `12` encargos secundarios, `67` objetivos sobre `12` tipos de evento, `0` ciclos y `0` dependencias cruzadas con fronteras cerradas), `4` defensas de ritual en grietas, escoltas por `NavMesh`, animaciones de cierre (concierto `MAR_Bass_Play` de Marceline), `CampaignTracking.cs` (`Title`, `Summary`, `Objectives` `(Current/Required)` y `ActivePosition` 3D) y `DodgeEnergy` mantenida en memoria del Host sin escrituras síncronas a disco por esquiva (`ProtocolVersion = 8`).
- **Pruebas.** Compilación `Succeeded:0:0`, recorrido completo de las 28 misiones y 4 sellos con reapertura de guardado en local, y validación cooperativa en LAN y Unity Relay verificando contadores `1/2`, posiciones 3D y apertura de fronteras con `0` errores. [Guía](GRAN_CAMPANA.md) · [Resultados](TEST_RESULTS.md#tarea-17--gran-campaña-expandida) · [Evidencia](evidence/tarea17/results.json).
- **Revisión de Antigravity.** `APPROVED` (3 de diciembre de 2026). Verificados independientemente en `a1ba5e8` los `28` assets `hist.*`/`enc.*`, `958` archivos con `0` `.meta` faltantes, `CampaignTracking.cs`, la eliminación de escrituras a disco por esquiva y las pruebas en Local, LAN y Relay en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-17--informe-de-supervisión-técnica-y-arquitectura-de-campaña-antigravity). Autorizada la transición a **TAREA 18**.

## Tareas siguientes (Expansión Pre-Ejecutable v3 — [`PRE_RELEASE_POLISH_SPEC.md`](PRE_RELEASE_POLISH_SPEC.md) · [`BLENDER_PROPS_REPLACEMENT_LIST.md`](BLENDER_PROPS_REPLACEMENT_LIST.md))

La dependencia de cada tarea es la aprobación de la anterior según el orden actualizado. Por solicitud directa del usuario, el ejecutable final de Windows se pospone a `TAREA 24` para poblar masivamente todo el mapa con NPCs buenos y malos (`TAREA 20`), rediseñar la Pantalla de Inicio y Sala Cooperativa con la estética del HUD Premium (`TAREA 21`), **modelar en Blender por parte de Codex los 16 props/estructuras tal cual están en las 3 láminas oficiales adjuntadas (`TAREA 22`)** y reemplazar con ellos todas las primitivas en Unity (`TAREA 23`).

- **TAREA 18 · DONE.** HUD Premium en `uGUI` y `TextMeshPro` en las seis escenas jugables. Pulido aplicado en `37df2e7`: Finn con `Finn_Idle_Lobby`, retratos reencuadrados, aros de `512 px`, barra violeta de definitiva y márgenes corregidos. `HUD.Update` `0.163 ms`, `0` errores y `0` avisos TMP en Local, LAN 5p y Relay 2p. **Revisión de Antigravity: `APPROVED`** en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-18--re-auditoría-y-aprobación-antigravity). [Guía](HUD_PREMIUM.md) · [Evidencia](evidence/tarea18/results.json).
- **TAREA 19 · DONE.** Optimización integral (`15/15` puntos con `p95 < 16.67 ms` a 1080p en GTX 1650; `Reino de Fuego` a `124.92 FPS` y `9.48 ms` p95), ancho de banda (`~186 KiB/s` con 55 NPC y 5p), modal `[M]` limpio, matriz cooperativa completa (`LOCAL-1`, `LAN 1–5`, `RELAY 2/5` con `0` errores), `10` clips corregidos de brazos de Finn (`Locomotion` y `Showcase`), colisión sólida en las 12 grietas y banner completo `"Santuario de la Fractura"`. **Revisión de Antigravity: `APPROVED`** en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-19--re-auditoría-y-aprobación-final-pre-release-antigravity). [Métricas](evidence/tarea19/rendimiento.csv) · [Matriz](evidence/tarea19/results.json) · [Pulido](evidence/tarea19/pulido-visual.json).
- **TAREA 20 · DONE.** `MundoOoo.unity` poblado con **`226` NPCs residentes únicos** (`106` amistosos + `120` corrompidos en los 4 reinos, los 11 sectores de Nocheosfera, los 8 puentes y el Cruce Central) + `48` de grieta (`274` totales), LOD de simulación/sombras/renderizado (`82.8–125.4 FPS`, `p95` `9.43–14.79 ms` a 1080p en GTX 1650) y `ProtocolVersion = 10` (`ushort`, `83.2–83.4 KiB/s` con 5p en LAN y Relay, `0` errores). **Revisión de Antigravity: `APPROVED`** en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-20--informe-de-supervisión-técnica-población-de-mundo-abierto-red-y-rendimiento-antigravity). Autorizada la **TAREA 21**. [Distribución](evidence/tarea20/distribucion.csv) · [Métricas](evidence/tarea20/rendimiento.csv) · [Verificación](evidence/tarea20/resultados.json).
- **TAREA 21 · DONE.** Pantalla de Inicio y Sala Cooperativa 3D rediseñadas con `HUDTheme` (*Fractured Realms*): emblema imperial con los 4 sellos, progreso real de campaña, modales limpios (`Crear`, `Unirse`, `Guía`), ficha de héroe con los 4 medallones de habilidades, escuadra `1–5` y selector inferior. Pulido aprobado en `4dc74e0` con `0` errores y `0` avisos TMP en Local, LAN 5p y Relay 2p. **Revisión de Antigravity: `APPROVED`** en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-21--re-auditoría-y-aprobación-oficial-antigravity). Autorizada la **TAREA 22**. [Evidencia](evidence/tarea21/resultados.json) · [Pulido](evidence/tarea21/pulido-visual.json).
- **TAREA 22 · DONE.** Los **16 modelos 3D** (`6` props de mundo, `5` tótems/pistas y `5` estructuras/estados arquitectónicos) fueron modelados y validados en **Blender 5.2.3** (`PfinalBlender/Props_FracturedRealms/`) con `groundZ = 0`, escala `(1,1,1)`, `0` normales invertidas, tapa `Chest_Open` (`102°`), paso libre de `12.33 m` en `SM_Porton_Frontera` y sub-mallas funcionales independientes (`Cristales_Flotantes`, `Lid`, `Halo`, `Rombo_Flotante`, `Sello_Energia`, `Vortice_Portal`). **Revisión de Antigravity: `APPROVED`** en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-22--informe-de-dirección-de-arte-3d-geometría-blender-52-y-aprobación-antigravity). Autorizada la **TAREA 23**. [Láminas y QA](evidence/tarea22/README.md).
- **TAREA 23 · CHANGES_REQUESTED.** Integrados los 16 modelos y 32 materiales URP (`130` instancias, `0` mallas `Indicador`, `0` errores en Local, LAN 5p y Relay 2p). Pendientes 2 cierres puntuales detallados en [REVIEW_LOG.md](REVIEW_LOG.md#tarea-23--informe-de-supervisión-técnica-materiales-urp-colocación-3d-y-rendimiento-antigravity): bajar `Campanas de almas` en Nocheosfera de `17.06 ms` a `< 16.67 ms` p95 (`CullCompletely` en NPCs fuera de cámara con gráficos + GPU Instancing en materiales de props) y corregir colocación de aros sobre barandilla, altura/captura de fragmentos del Enchiridión y poste pegado a la grieta Dulce. [Evidencia](evidence/tarea23/README.md).
- **TAREA 24 · PENDING.** Cielo panorámico ilustrado `360°` con las 4 texturas oficiales (`docs/evidence/vfx/skies/`), clima regional por reino (lluvia/brisa en Dulce, nevada en Helado, lluvia de gotas de fuego/brasas en Fuego y clima espectral en Nocheosfera) y sistema completo de VFX de pelea anime/action-RPG fiel a [`combat_vfx_reference.jpg`](evidence/vfx/combat_vfx_reference.jpg) (arcos curvos 3D cian/magenta con núcleo blanco, destello estrellado, haz diagonal luminoso, Bloom URP y contador de combo en el HUD) manteniendo `p95 < 16.67 ms` a 1080p. Ver [`SKY_WEATHER_AND_COMBAT_VFX_SPEC.md`](SKY_WEATHER_AND_COMBAT_VFX_SPEC.md).
- **TAREA 25 · PENDING.** Audio dinámico completo (música adaptativa por reino + jefes + bajo de Marceline + SFX de combate/clima/UI), espada 3D real de Finn (`Finn_Sword.fbx`) y poderes visuales icónicos de los 5 héroes (estiramiento gigante de Jake, píxeles de BMO, cristales de Dulce Princesa, picos de hielo de Rey Helado), números de daño flotantes + Esquiva Perfecta con silueta cian + remate cinematográfico de jefes, y globitos de diálogo en ciudadanos + Pings cooperativos sincronizados en red (`p95 < 16.67 ms` a 1080p, `0` errores). Ver [`GAME_FEEL_AUDIO_HERO_POWERS_SPEC.md`](GAME_FEEL_AUDIO_HERO_POWERS_SPEC.md).
- **TAREA 26 · PENDING.** Build Final Release para Windows x64 (`StandaloneWindows64`, sin `Development Build`) en `Builds/Windows64/`, prueba de humo real en el `.exe` (Local, LAN y Unity Relay) y documentación de entrega (`README.md` y `docs/RELEASE_NOTES.md`).
