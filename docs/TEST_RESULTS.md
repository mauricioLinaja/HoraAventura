# Resultados de verificación

**TAREA 00 · 26 de noviembre de 2026 · Ejecutor: Codex.** Unity Editor `6000.5.6f1`, Pipeline `1.0.1`, Windows. La inspección se hizo en el proyecto de trabajo. La copia Git se comprobó por hash y validaciones de archivos.

## Comprobaciones ejecutadas

- **Conexión MCP · Aprobada.** `unity status --json` informó un Editor `ready`. El cliente MCP por stdio inicializó `unity-mcp` y obtuvo 184 entradas con `tools/list`. `tools/call` a `get_hierarchy` devolvió `Assets/Scenes/SampleScene.unity` activa, con tres objetos raíz y `isDirty=false`.
- **Compilación y consola · Compilación sin fallos.** `unity command --project-path . console status --json` registró `compilationFailed=false`, cero errores iniciales y una advertencia `Shutdown worker was forced killed because it kept running. Worker 0`. Las llamadas de prueba con nombres ambiguos `list` y `get` generaron dos entradas posteriores de resolución de comandos. Las llamadas MCP con nombres completos `console status` y `test list` llegaron al grupo correcto.
- **Test Framework · Sin suites de juego.** La llamada MCP `test list` devolvió `null`. `test run` en EditMode informó `No EditMode tests found`. Para PlayMode se solicitó `test run` asíncrono y `test status` informó `No selected tests found`. Ninguna suite automatizada se contó como aprobada.
- **Arranque básico en Play Mode · Verificado.** Desde `stopped`, se llamó por MCP a `editor.playmode start` con `run-in-background=false`. La recarga del dominio interrumpió temporalmente la conexión. Tras recuperarla, `editor status` confirmó `playing` con dos fotogramas y `get_hierarchy` devolvió los tres objetos de la escena. `editor.playmode stop` devolvió el Editor a `stopped`. La escena conservó su hash. El player quedó pausado al perder foco, por lo que la prueba acredita el arranque y la salida, con cobertura limitada de ejecución.
- **Consola al volver a Edit Mode · Observaciones abiertas.** La compilación siguió con `compilationFailed=false`. El contador del Editor registró cuatro errores. El búfer de Pipeline devolvió dos entradas de error, ambas de resolución de nombres MCP de esta auditoría. Quedan dos entradas del contador sin detalle en ese búfer.
- **Metadatos y paquetes · Aprobada.** Se comprobaron los `.meta` de los archivos y carpetas de `Assets/`, las dos referencias GUID de Build Settings para la escena y el asset de Input System, y las 46 dependencias directas frente al lockfile.
- **Inspección de fuentes Blender · Aprobada dentro del alcance.** 59 candidatos abiertos, cero errores de lectura, cero imágenes externas de archivo faltantes y cero bibliotecas enlazadas en la muestra. [Inventario](ASSET_INVENTORY.md).
- **Publicación · Validaciones previas.** `git check-ignore` confirmó exclusiones de archivos generados y sensibles. `SampleScene.unity.meta` queda incluido. Los archivos Unity de la copia coincidieron con el original salvo `ProjectSettings.asset`, donde se vaciaron los identificadores de Cloud.

## Cobertura pendiente

Las pruebas de jugabilidad, rendimiento, importación de modelos, primera experiencia de jugador, build distribuible y multijugador siguen pendientes de sus respectivos hitos. La escena disponible corresponde al proyecto base y esta tarea no introdujo comportamiento de juego.

## TAREA 01 · 27 de noviembre de 2026

- **Fuentes y archivos.** Se cotejaron SHA-256 de los másteres originales y de los archivos entregados. Las variantes del Guardia Banana se exportaron desde las combinaciones de materiales registradas en el máster.
- **FBX.** Se leyeron 43 archivos binarios. Se comprobaron escala, eje vertical, coordenadas finitas, normales, rigs y 561 stacks de animación con al menos un canal variable. Los clips de cada color de Gomita cuentan en su propio archivo. La comparación de recuentos de mallas y shape keys queda en el manifiesto.
- **Morfos.** Las 16 alternativas de malla base se comprobaron por firma FBX, normales, geometría finita, huesos y presencia de morfos. La equivalencia visual entre malla base y evaluada, y los clips faciales en Unity, quedan pendientes.
- **Reimportación en Blender.** 19 FBX reabiertos. Cinco jugables, cuatro mapas, las colisiones separadas del Reino Dulce y una muestra de variantes de Guardia Banana, Pingüino, Marceline y Hunson. Hunson normal reimportó tanto su modelo como el FBX de clips.
- **Texturas.** Se verificaron los 14 PNG por firma, dimensiones y CRC de sus bloques. Se identifican por material y por archivo en el manifiesto.
- **Unity MCP.** El Editor `6000.5.6f1` del checkout `HoraAventura-Revision` respondió a la lectura de la jerarquía tras iniciar. En esta tarea la prueba se limitó a la conexión. Los nuevos archivos se mantuvieron fuera de `Assets/`.

[Manifiesto de la TAREA 01](../Exports/TAREA01/manifest.json).

## TAREA 02 · 27 de noviembre de 2026

- **Importación.** Unity MCP configuró 54 importadores FBX como Generic. Se verificaron 561 clips en 37 controladores y la integridad SHA-256 de los 68 FBX y PNG copiados desde TAREA 01.
- **Gomitas.** Los ocho prefabs tienen el apoyo a 0 en el plano del GameObject raíz y el rig centrado en X/Z en reposo. En Play Mode, el desfase horizontal máximo del rig tras un giro de 90° fue 0.000000 m.
- **Morfos.** 16 comparaciones con muestras a 0°, 45° y 90°. Siete alternativas cumplieron el criterio de silueta y rutas y comparten su Avatar Generic con el FBX de clips. Nueve conservan el modelo evaluado.
- **Reproducción.** Los cinco jugables y las 32 variantes NPC avanzaron desde el estado de reposo y entraron en la acción esperada. En los 37 casos se observó cambio de transformaciones o pesos de morfos en la acción muestreada.
- **Transiciones.** Ocho recorridos de Marceline y Hunson conservaron el rig de salida mientras comenzaba su clip, activaron el efecto y cargaron el rig destino.
- **URP y consola.** 548 materiales del manifiesto convertidos, incluidas las adaptaciones de 26 activos. Se usaron los 14 PNG originales y ocho mapas de emisión derivados. El recorrido comprobó cero ranuras sin material o con shader de error y el Editor registró cero errores y ninguna compilación fallida.
- **Advertencias.** Unity omitió dos polígonos autointersectados de `BMO_GameMesh` al importar. BMO pasó las pruebas de reposo y acción. El Editor también registró avisos de integración UDP y uno de un recurso URP en caché. Los archivos versionados de `Packages` se conservan.
- **Cobertura.** El Editor validó el catálogo. Las pruebas de integración de mapas, rendimiento, jugabilidad y multijugador corresponden a tareas posteriores.

[Informe y controles de revisión](CHARACTER_SHOWCASE.md) · [Evidencia de Play Mode](evidence/tarea02/character-showcase.jpg) · [Resultados detallados](evidence/tarea02/results.json).

## TAREA 03 · 27 de noviembre de 2026

- **Fuentes.** Verificados por SHA-256 los cinco FBX importados frente a `Exports/TAREA01/Mapas/`. Los cuatro entornos remapean 160 materiales a URP Lit. Dos materiales del manifiesto quedan como recursos sin asignación en los FBX.
- **Colisión y aparición.** En Play Mode, los cuatro CharacterController aterrizaron sobre la geometría. Los 20 puntos de jugador y 16 de NPC tenían suelo, espacio para una cápsula y una ruta de navegación completa al punto inicial.
- **NavMesh.** Datos horneados persistentes por reino. Las cuatro sondas `NavMeshAgent` calcularon una ruta completa entre dos marcadores NPC.
- **Viajes.** Ocho entradas físicas al vano con `CharacterController.Move` activaron el trigger, cargaron la escena destino y dejaron un marcador apoyado en suelo sólido. Se completó el circuito en los dos sentidos.
- **Entrada local.** La sonda de Input System envió W y el marcador se desplazó 2.21 m. Con R volvió al punto de aparición y quedó en suelo.
- **URP y consola.** Las escenas cargadas registraron cero ranuras con material inválido o shader de error, cero errores de juego durante el recorrido y ninguna compilación fallida. Por separado, la sesión conservó errores históricos de transporte del paquete Unity Pipeline de las importaciones iniciales (cuatro eventos, dos entradas agrupadas).
- **Advertencias de importación.** Unity avisó de polígonos autointersectados descartados en 89 mallas del FBX de Nocheosfera. El FBX coincide con la revisión aprobada y las rutas verificadas de ese reino pasaron.
- **Cobertura.** La prueba cubre las zonas de aparición y los trayectos a los portales. La exploración exhaustiva, el rendimiento, el build Windows y la carga multijugador quedan para sus hitos.

Verificación mediante Unity MCP `script eval` en Play Mode y `console status`. [Recorrido de auditoría](MAP_INTEGRATION.md) · [Resultados detallados](evidence/tarea03/results.json).

## TAREA 04 · 27 de noviembre de 2026

- **Cinco jugables.** Se verificaron Avatar Generic, reposo, caminata, carrera, salto, aterrizaje y esquiva con eventos de teclado de Input System. El salto sostenido se ejecutó una vez. Jake, BMO y Rey Helado reprodujeron las tres fases. Finn usó su clip único y Dulce Princesa la inclinación provisional.
- **Física.** Un escalón de prueba elevó al jugador 0.27 m y una pendiente de prueba 0.85 m. Se recorrieron 31.45 m sobre el puente central del Reino Dulce, con su collider identificado. Se corrigió la orientación de las caras de colisión de los siete tableros de Reino Dulce y se volvió a hornear su NavMesh.
- **Cámara.** Se observó rotación de 45.0° por teclado y 26.3° por ratón. Un muro de prueba redujo la distancia a 1.44 m. Tras retirarlo, la distancia aumentó gradualmente hasta 4.49 m.
- **Interacción y viaje.** El portal ignoró la tecla E fuera de alcance. Jake viajó a Reino Helado por interacción y completó el circuito de los cuatro reinos por trigger. Cada llegada conservó la selección y usó el spawn de Jake.
- **Consola.** La pasada final mediante Unity MCP en Play Mode terminó con cero errores del Editor y sin fallo de compilación. Se corrigió una referencia a los controles que se perdía al guardar las primeras escenas.
- **Cobertura.** Las comprobaciones utilizaron el Editor y sondas de Input System. La pasada completa de locomoción, cámara y viajes se ejecutó antes de corregir los puentes. Después se comprobó el cruce del puente y sus siete colliders. Las repeticiones encadenadas en la misma sesión perdieron algunos eventos del teclado virtual. El mando físico, un ejecutable Windows y las rutas de todo el terreno quedan pendientes de sus verificaciones.

[Controles de auditoría](PLAYER_CONTROLLER.md) · [Resultados detallados](evidence/tarea04/results.json).

## TAREA 05 · 27 de noviembre de 2026

- **Cinco jugables.** En Play Mode se comprobó el básico, el remate del combo, el especial, la habilidad y la definitiva, con sus estados de Animator. Los cinco completaron la purificación mediante E con los VFX desactivados. El intento de repetir el especial durante el cooldown fue rechazado.
- **Colisión y prioridad.** Un muro bloqueó el daño. El movimiento no interrumpió el básico. La reacción a daño anuló un ataque antes de su impacto. La esquiva evitó daño, la derrota bloqueó ataques y R restauró salud.
- **Cuatro reinos.** Se comprobó el ataque de represalia desde el escenario en cada reino. El aviso creó 13 chispas en movimiento antes de que el jugador perdiera 12 puntos. El sistema nativo de colisión de partículas estaba apagado.
- **Presentación.** La captura de Reino Dulce permite ver al personaje, al adversario y el aviso al mismo tiempo. Se revisó ese encuadre en Play Mode. La consola final registró cero errores y ninguna compilación fallida.
- **Cobertura.** El básico y la purificación se probaron con eventos de ratón y teclado. Las demás acciones de combate se comprobaron por la misma API que usa el lector de entrada local. Quedan pendientes la prueba manual de mando físico, el build Windows y el multijugador.

[Recorrido de auditoría](COMBAT.md) · [Resultados detallados](evidence/tarea05/results.json) · [Captura del aviso](evidence/tarea05/aviso-de-ataque.jpg).

## TAREA 06 · 27 de noviembre de 2026

- **Navegación y animación.** 16 NPC sobre la NavMesh, con patrulla en los cuatro reinos y clips Generic activos. Cinco NPC variaron su altura sin abandonar el corredor navegable.
- **Interacción e IA.** En Reino Dulce, E abrió el diálogo y otra pulsación confirmó la interacción. Un residente se alejó por NavMesh ante la amenaza. Un muro bloqueó la detección. Al retirar el muro, el guardia entró en alerta, persiguió y causó 12 puntos de daño.
- **Selección dinámica.** El guardia cambió a un segundo personaje de prueba más cercano, ignoró al derrotado y volvió a su puesto cuando el objetivo restante salió de alcance. El golpe básico del jugador causó 15 puntos de daño en el collider.
- **Purificación y aliado.** Tras debilitar al guardia, E cambió su forma y una segunda interacción lo reclutó. El aliado recorrió más de un metro por NavMesh al seguir al jugador.
- **Rendimiento.** En Reino Dulce se registraron dos ventanas de 180 cuadros del Editor. El p95 de `HoraAventura.NPC.Decisions` fue 0.011 ms con 4 NPC y 0.023 ms con 16. El marcador mide las decisiones de IA. El coste de renderizado, navegación nativa, animación total y un ejecutable Windows requieren sus propias mediciones.
- **Consola.** Cero errores en la pasada final de Play Mode mediante Unity MCP y ninguna compilación fallida. La prueba con dos personajes fue local al Editor. El mando físico, la sincronización de aliados y la persistencia entre reinos quedan para sus hitos.

[Recorrido de auditoría](NPC.md) · [Resultados detallados](evidence/tarea06/results.json).

## TAREA 07 · 27 de noviembre de 2026

- **Misión principal de extremo a extremo.** En Reino Dulce, la conversación de dos líneas con Canela inicia `Una luz para la plaza`. La baliza se mantiene inactiva hasta confirmar el diálogo de Mayordomo Menta. Al devolver el informe, Canela entrega dos sellos. Repetir el diálogo de entrega conserva el saldo.
- **Condiciones y secundaria.** Volver a casa y Huellas bajo la nieve empiezan bloqueadas. La primera entrega las habilita. La secundaria de Gomita verde registra el rescate y reclutamiento del Guardia Banana y entrega un sello adicional.
- **Persistencia.** Se salió de Play Mode y volvió a entrar. Se cargaron las dos entregas, tres sellos y la forma aliada reclutada. Se dañó después el archivo principal de prueba, se reinició Play Mode y se recuperó la versión previa desde el respaldo. Confirmar la recompensa pendiente reparó el archivo principal y conservó la copia válida.
- **Registro compartido y patrulla.** Se viajó por un portal al Reino Helado con el mismo registro de campaña y tres sellos. Se observó a Criatura de Nieve desplazarse en `Patrol` y reproducir `Base Layer.Walk`.
- **Alcance de prueba.** Se utilizó Unity MCP con un guardado aislado. La sonda intentó E y, si la selección local no enfocó el NPC esperado, invocó la misma interacción de proximidad desde MCP. El debilitamiento del guardia se provocó mediante el receptor de daño de combate para concentrar la prueba en el flujo de misión. Se comprobó el desbloqueo de Huellas bajo la nieve. La red, el mando y el ejecutable Windows quedan para sus hitos.
- **Consola.** Cero errores del Editor y ninguna compilación fallida en la comprobación final.

[Guía de auditoría](QUESTS.md) · [Resultados detallados](evidence/tarea07/results.json).

## TAREA 08 · 30 de noviembre de 2026

- **Conexiones y plazas.** Un ejecutable de desarrollo Windows alojó la partida. Cuatro procesos independientes se conectaron uno por uno por código, primero por loopback y luego por Unity Relay. Se comprobaron 1, 2, 3, 4 y 5 jugadores simultáneos, personajes asignados sin duplicados y separación entre puntos de aparición.
- **Componentes autoritativos.** Cada instancia mostró cuatro NPC sin duplicados. Los cuatro agentes NavMesh estaban activos en el Host y ninguno en los clientes. Se observó el movimiento del cliente y su pose desde otra instancia, el cooldown del especial, el daño del NPC y la sincronización de sus estados de debilitado, purificado y aliado.
- **Misiones y viaje.** Un cliente inició la misión de Canela y el grupo recibió el diario actualizado. Los cinco viajaron de Reino Dulce a Reino Helado, Reino de Fuego y Nocheosfera. Se liberó una plaza tras una desconexión y un nuevo cliente ingresó directamente al reino en curso con la misión activa. Cada proceso usó una ruta de guardado aislada y solo el Host escribió el progreso.
- **Salida y reintento.** Al salir el Host regresaron todos a la escena de conexión. Una prueba separada en Relay solicitó salir durante el alta de sala y después verificó que era posible abrir y cerrar otra sala.
- **Compilación y alcance.** El build de desarrollo Windows terminó con cero errores. Se revisaron seis logs de jugadores por transporte, más la prueba de cancelación, sin errores de ejecución detectados. El SDK de Unity Services informó un aviso del Editor de compilación sobre vínculo o sesión. Los procesos de prueba corrieron sin gráficos en el mismo equipo. Para validar presentación visual y condiciones de redes distintas queda la pasada manual.

[Evidencia de los dos transportes](evidence/tarea08/results.json) · [Guía para reproducir la partida](MULTIPLAYER.md).

## TAREA 09 · 30 de noviembre de 2026

- **Primera experiencia.** En Play Mode se usaron los botones del lobby para crear una sala LAN, seleccionar BMO, marcar LISTO y lanzar. El Host permaneció en el lobby mientras se preparaba y llegó a Reino Dulce. Se inspeccionó la vista del lobby a 1600 × 900.
- **Red.** En Windows se verificó la progresión de 1 a 5 procesos por LAN y por Relay. Se rechazó un héroe ocupado, cambiar de héroe restableció la preparación y todos recibieron el estado de Ready. Los clientes carecen de autoridad para lanzar. Con el grupo completo listo, el Host inició la cinemática, los cinco entraron en Reino Dulce y volvieron al lobby al salir el Host.
- **Alcance.** Los diez logs de ejecución se inspeccionaron sin errores detectados. Las instancias se ejecutaron en un solo equipo y sin gráficos. La cinemática se comprobó en red como reproducción de Timeline y cambio de escena. La última captura incorpora el ajuste visual de las tarjetas y el clip Finn_Idle_Lobby, comprobado en Play Mode después de generar el ejecutable de red. Durante la captura, Unity Pipeline registró una excepción de socket del servidor MCP. Los logs de los ejecutables quedaron libres de errores. Queda la pasada visual en grupo y entre equipos distintos.

[Captura del Editor](evidence/tarea09/lobby.png) · [Evidencia](evidence/tarea09/results.json).

## TAREA 09 · Verificación del rediseño

- **Escenario e interfaz.** Capturas reales a 1920 × 1080 en pre-sala y dentro de una sala con LISTO. Se comprobaron los cinco estados Idle, los retratos, la ocultación de la sub-barra, el código mostrado y la acción de copiar. SALIR reactivó los controles y JUGAR SIN CONEXIÓN cargó Reino Dulce. Cero advertencias de fuente nuevas.
- **Red.** Pasadas progresivas de 1 a 5 procesos Windows en LAN y Unity Relay. El panel de escuadra mostró el conteo correcto en cada instancia. Se rechazó la selección duplicada, se comprobó Ready y solo el Host pudo iniciar. Los cinco recibieron la cinemática, llegaron a Reino Dulce y volvieron al lobby al salir el Host. Cero errores detectados en diez logs de ejecución.
- **Rendimiento.** 146.9 FPS, CPU 6.74 ms, GPU 5.17 ms, 1237.8 MiB asignados, 341 draw calls. El contador de batches del Editor devolvió 0 con draw calls activos, así que se registró como no disponible. Medición en Play Mode en una sala LAN con un jugador, mediante FrameTimingManager, ProfilerRecorder y estadísticas de Unity. La memoria corresponde al valor asignado por el Editor. Las pruebas de red se ejecutaron en un equipo único sin gráficos.

[Pre-sala](evidence/tarea09/pre-sala-1920x1080.png) · [Sala activa](evidence/tarea09/sala-lista-1920x1080.png) · [Resultados](evidence/tarea09/results.json).

## TAREA 10 · Campaña de los cuatro reinos

- **Juego local.** Ocho misiones entregadas, doce sellos y cuatro NPC purificados y reclutados. Se volvió a Dulce para completar el aviso y a Nocheosfera para la entrega. La sonda cargó escenas e invocó los manejadores de diálogo y objetivos. Los rescates usaron el receptor de combate y la interacción de proximidad. Se comprobó el guardado aislado, la restauración de aliados y la recuperación de doce sellos desde el respaldo.
- **Cooperativo LAN.** Dos ejecutables Windows en un equipo recorrieron los cuatro reinos y volvieron a Dulce y Nocheosfera por los portales. Cada comprobación del cliente esperó el progreso del Host. La sonda comprobó el reclutamiento de Marceline replicado y el rechazo de escrituras desde el cliente. Solo el Host guardó. Los ejecutables se probaron sin gráficos.
- **Alcance.** La partida de prueba cooperativa completó cuatro misiones principales y el rescate de Marceline. La pasada local cubrió los cuatro rescates. Quedan por verificar un recorrido manual y esta campaña en Relay.

[Guía](CAMPAIGN.md) · [Resultados](evidence/tarea10/results.json).

## TAREA 11 · Jefes cooperativos

- **Play Mode.** Los cinco encuentros mostraron aviso, aplicaron daño, entraron en fase dos y se purificaron. Marceline y Hunson cambiaron de modelo. Tras la purificación, Princesa Flama y Hunson volvieron al diálogo. El Guardián reapareció como aliado al volver a Reino Dulce.
- **Cooperativo.** El lobby incorporó de 1 a 5 procesos Windows por LAN. Los cuatro clientes del Guardián recibieron 650 puntos de salud inicial, el aviso, la segunda fase y su estado de aliado. El Host cambió de objetivo al mover a otro jugador más cerca y fue el único en guardar. Los intentos locales de daño desde el cliente fueron rechazados.
- **Alcance.** La sonda colocó jugadores cerca de los jefes e invocó golpes y proximidad. El build y los logs de red se revisaron sin errores. Quedan por auditar visualmente los avisos durante un recorrido manual y probar los otros cuatro jefes con clientes conectados.

[Guía](BOSSES.md) · [Evidencia](evidence/tarea11/results.json).

## TAREA 12 · Batalla final

- **Compilación.** Ejecutable Windows x64 generado sin errores de C#. El informe de Unity incluyó dos errores HTTP de su servidor Pipeline durante la compilación. Ambos se identificaron en Editor.log.
- **Play Mode.** Una partida con cinco aliados comprobó el bloqueo de daño durante la apertura, las cuatro fases en orden, la purificación, la victoria y la restauración del sello cerrado al volver a entrar.
- **Cooperativo LAN.** Cinco partidas independientes, de uno a cinco jugadores, entraron por los portales y completaron el encuentro. Se observaron ambas cinemáticas y las cuatro fases, y se comprobó el rechazo de escrituras de cliente y el guardado del Host. Los logs de los ejecutables se revisaron sin errores.
- **Tamaño de red.** En la partida de cinco jugadores, SendWorld envió a los cuatro clientes una instantánea sintética de cinco jugadores y 24 NPC con avisos. Se usó un ID de escena de prueba para evitar que el estado sintético reemplazara la partida. La secuencia real siguió hasta el cierre.
- **Alcance.** La sonda colocó a los jugadores e invocó golpes para comprobar el flujo. Las pruebas LAN se ejecutaron en un equipo, sin gráficos. Quedan por revisar el equilibrio durante una partida manual y el transporte Relay.

[Guía](FINAL_BATTLE.md) · [Pruebas](evidence/tarea12/results.json).

## TAREA 13 · Optimización y QA

- **LAN · 2 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **RELAY · 2 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **LAN · 5 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **RELAY · 5 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **Lobby en reposo.** GC mediano de 1386 a 556 B/cuadro. Las métricas del ejecutable pertenecen a una sola pasada por revisión y pueden variar por la carga del equipo.
- **Draw calls.** La mediana más alta de UnityStats en Play Mode fue 9947 en ReinoFuego, a 1920 × 1080.
- **Play Mode.** 0 errores registrados en el recorrido del Editor. El suelo, la cámara y el NavMesh se comprobaron al aparecer en las cinco escenas de juego. La sonda de pared del Santuario ejercitó la colisión lateral y el acercamiento de la cámara.

## TAREA 14 · Mundo conectado

- **Windows local.** PASS con 1 proceso(s) en el build optimizado.
- **LAN.** PASS con 5 proceso(s) en el build optimizado.
- **Unity Relay.** PASS con 5 proceso(s) en el build optimizado.
- **Viaje al Santuario y regreso.** PASS en Play Mode con la campaña de cuatro sellos.
- **Reintento de Relay.** Una primera conexión del ejecutable optimizado agotó el tiempo en el lobby. El reintento completo con cinco procesos pasó.
- **Compilación.** Succeeded:0:1. El Editor en modo batch registró un aviso de autenticación de Unity Services durante la compilación.
- **FPS medios.** Dulce 104.0, Helado 149.9, Fuego 65.5, Nocheosfera 113.3, Cruce 96.2. Ventanas de 120 cuadros a 1280 × 720 con GTX 1650, VSync desactivado y 48 cuadros de calentamiento en cada punto. CPU, GPU, GC, memoria y p95 se registran por punto.
- **Presupuesto de 60 FPS estables.** Queda pendiente en Fuego. El criterio combina media ≥ 60 FPS y p95 ≤ 16,67 ms.
- **Puentes.** Enlaces y puntos centrales de los tableros muestreados en el ejecutable. El informe registra cualquier punto que haya quedado fuera de la superficie.

## TAREA 15 · Vida animada

- **Windows local.** PASS con 1 proceso(s) y cero errores de juego registrados. Hitos del Host: Poblacion-55, NavMesh, Victoria, VidaAmbiental, RotacionAtaques, AliadoGolpea.
- **LAN.** PASS con 5 proceso(s) y cero errores de juego registrados. Hitos del Host: Lobby, Poblacion-55, NavMesh, Preparado, Abatido, Reanimar, Reanimado.
- **Unity Relay.** PASS con 5 proceso(s) y cero errores de juego registrados. Hitos del Host: Lobby, Poblacion-55, NavMesh, Preparado, Abatido, Reanimar, Reanimado.
- **Compilación (build.txt).** Succeeded:0:1.

## TAREA 16 · Mecánicas y progresión RPG

- **Windows local.** PASS con 1 participantes en el build compacto. Cero errores de juego registrados.
- **LAN.** PASS con 2 participantes en el build compacto. Cero errores de juego registrados.
- **Unity Relay.** PASS con 2 participantes en el build compacto. Cero errores de juego registrados.
- **Compilación.** `Succeeded:0:0` en build-compact.txt.
- **Compilación.** `Succeeded:0:0` en build-final.txt.
- **Migración.** La sonda buscó JSON compacto y el guardado usa formato indentado. El análisis estructurado verificó el esquema 2, la purificación anterior, nuevos sellos y todos los registros de exploración.

## TAREA 17 · Gran campaña expandida

- **Compilación Windows en Unity 6.5.** `Succeeded:0:0` con Unity `6000.5.6f1`.
- **Local.** PASS con un personaje. Se completaron las 28 misiones y se abrieron los cuatro sellos. Las dos escoltas recorrieron el NavMesh y las cuatro defensas pasaron por sus oleadas. Se verificaron migración del guardado v1 y reapertura del v2 con las 28 entregas.
- **LAN y Unity Relay.** PASS en dos procesos por transporte. El Host completó el arco Dulce. Cada cliente recibió el contador parcial `1/2`, la posición de la grieta pendiente, la entrega y la apertura de la frontera. Los intentos de mutar progreso desde el cliente fueron rechazados.
- **Energía.** La sonda comparó el contenido y la fecha de modificación del guardado antes de esquivar y después de regenerar. La curación consumió y persistió una carga. Se registraron cero errores de juego en los cinco procesos.
- **Alcance de la automatización.** El ejecutable de pruebas se ejecutó sin gráficos, acercó al personaje a los puntos de interacción, aceleró el daño de las oleadas y registró algunos eventos de diálogo, purificación y reclutamiento usando la API autoritativa. El ensayo automatizado cubrió la lógica y la sincronización. La puesta en escena del concierto y el recorrido manual quedan para la revisión visual de Antigravity.
- **Evidencia.** [Resultados por modo y participante](evidence/tarea17/results.json).

## TAREA 18 · HUD Premium

- **Compilación Windows de desarrollo.** Unity 6000.5.6f1, `Succeeded:0:0`.
- **Local.** PASS desde la sala al mundo con Finn. Se verificaron el retrato, la misión y su contador, el minimapa y su zoom, los bindings, el menú y el barrido de la definitiva. La vista de 1366 × 768 respeta los límites del Canvas.
- **LAN.** PASS con cinco procesos en un mismo equipo. Los cinco HUD mostraron el contador de la misión y cuatro compañeros reales. Se comprobó la réplica de daño, curación y estado Abatido, además de la retirada de la tarjeta al desconectarse.
- **Unity Relay.** PASS con dos procesos y el mismo recorrido de misión, daño, curación, abatimiento y desconexión. Ocho procesos en total registraron cero errores de juego y cero advertencias de fuentes TMP.
- **Capturas.** [1366 × 768 local](evidence/tarea18/local-1366x768.png), [1920 × 1080 con escuadra](evidence/tarea18/escuadra-1920x1080.png), [2560 × 1440 con escuadra](evidence/tarea18/escuadra-2560x1440.png) y [menú de sala](evidence/tarea18/menu-1920x1080.png). Unity generó la toma QHD con `ScreenCapture` a 2× sobre una ventana de 1280 × 720. Se comprobó el tamaño final de cada PNG.
- **Muestra de rendimiento.** Ventana de 1,2 segundos de un build de desarrollo. Local con 24,9 FPS, última muestra de `HUD.Update` de 0,277 ms y 40 B de asignación global en el último cuadro medido. LAN en el mismo equipo, con 11,3 FPS, 0,594 ms en la última muestra de `HUD.Update` y 797 B globales en el último cuadro medido. La muestra LAN incluye cinco instancias simultáneas y sirve como observación de esta prueba.
- **Alcance.** La sonda llegó desde el lobby a Mundo Ooo, activó una misión real por la API de campaña e inyectó entradas y daño en una partida real. Se compararon visualmente las capturas de Reino Dulce. Queda para el recorrido visual de Antigravity revisar la transición entre los cuatro sectores y la interfaz de Santuario.
- **Evidencia.** [Resultados por participante](evidence/tarea18/results.json).

### Segunda entrega del HUD

- La sonda comprobó el estado Idle y el brazo relajado de Finn, la barra violeta tras gastar la definitiva y el mensaje de interacción junto a un PNJ. Las pruebas repitieron el circuito de réplica de salud, curación, abatimiento y desconexión.
- **LOCAL.** Medición 1,2 s: 17,3 FPS; GC frame global 10490 B; HUD.Update última muestra 583800 ns. Muestra puntual del build de desarrollo.
- **LAN.** Medición 1,2 s: 0,2 FPS; GC frame global 170892 B; HUD.Update última muestra 0 ns. Muestra puntual del build de desarrollo.
- [Capturas y resultados de la segunda entrega](evidence/tarea18/results.json).
- **Comparación de CPU.** En tres arranques locales alternados, la mediana de las tres muestras puntuales de `HUD.Update` fue 0.249 ms en `cf7241d` y 0.163 ms tras el pulido. La muestra LAN de 0 ns coincidió con un intervalo de 0,2 FPS y se excluyó de la comparación. El GC de ambas pruebas es global por cuadro.

## TAREA 19 · Optimización integral

- **Ejecutable de prueba Windows x64.** Unity 6000.5.6f1. Resultado `Succeeded:0:0`.
- **Rendimiento.** GTX 1650 y D3D11 a 1920 × 1080 con HUD, VSync desactivado, 48 cuadros de calentamiento y 120 cuadros por punto. El p95 es tiempo de cuadro. La TAREA 14 se hizo a 1280 × 720, por lo que la comparación histórica también refleja el cambio de resolución y de contenido. CPU y GPU son medias de FrameTimingManager. Memoria y GC corresponden al proceso de juego. Los contadores ausentes quedan vacíos. Una pasada previa con otros procesos de QA abiertos superó el presupuesto en Dulce y dos puentes. El CSV usa la repetición con una sola instancia.
- **Reino de Fuego.** 124.92 FPS medios y 9.48 ms de p95. Referencia TAREA 14: 65.47 FPS y 18.24 ms. El loteado consolidó 463 renderizadores en 81 lotes.
- **Presupuesto de p95.** Los 15 puntos medidos quedaron por debajo de 16,67 ms.
- **Renderizado.** Lotes de malla exportados por celda, material y propiedades de iluminación. Se conservan los objetos fuente con sus colisionadores y el NavMesh horneado. Se ocultan detalles lejanos desde la cámara local.
- **PERF-1.** PASS
- **LOCAL-1.** PASS
- **LAN-1.** PASS
- **LAN-2.** PASS
- **LAN-3.** PASS
- **LAN-4.** PASS
- **LAN-5.** PASS
- **RELAY-2.** PASS
- **RELAY-5.** PASS
- **Consola.** Cero errores de ejecución y cero avisos TMP reportados por la sonda en la matriz final.
- **Ancho de banda LAN.** 55 NPC residentes y 5 jugadores. 187.41 KiB/s agregados del Host en mensajes de estado durante 12.04 s. La cifra mide carga serializada antes de cabeceras, control de transporte y retransmisiones.
- **Ancho de banda RELAY.** 55 NPC residentes y 5 jugadores. 185.47 KiB/s agregados del Host en mensajes de estado durante 12.01 s. La cifra mide carga serializada antes de cabeceras, control de transporte y retransmisiones.
- **Cruces.** La sonda inicia cada puente en su extremo y lo atraviesa por tramos con el CharacterController y las colisiones activas. La distancia registrada corresponde al desplazamiento real. La colocación entre puentes acelera el ensayo. Se recortaron las intersecciones de la geometría y sus colisionadores en Calzada de Escarcha, Paso Dulce–Helado, Paso Térmico y Abismo Ígneo.
- **Alcance de la sonda.** La campaña de Dulce se recorrió desde el primer objetivo. Las otras historias regionales se precargaron hasta su cuarto capítulo para probar las fronteras, y los golpes de la sonda aceleraron las fases. Los cinco jugadores se repartieron por los cuatro reinos y las partidas ejecutaron el flujo desde el lobby.
- **Evidencia.** [Rendimiento](evidence/tarea19/rendimiento.csv) · [Matriz, cruces y capturas](evidence/tarea19/results.json).

### Pulido posterior a la auditoría de TAREA 19

- **Windows x64 Development.** Unity 6000.5.6f1 registró `Succeeded:0:1`. El único aviso fue de Unity Services Core sobre la vinculación de Unity Cloud o el inicio de sesión del Editor.
- **Local y LAN 2p.** Se muestrearon 13 estados de locomoción y combate de Finn y se inspeccionaron los 12 núcleos de las grietas. En una grieta del Reino Helado, el CharacterController se detuvo a 1,09 m del centro. La interacción abre la grieta desde fuera. El cliente LAN recibe sus combatientes activos y la versión corregida del controlador de Finn. Cero errores de ejecución y avisos de fuentes TMP.
- **Santuario.** El texto «Santuario de la Fractura» cabe completo en el banner y TMP no marca truncado. Las tres tomas nuevas proceden de la ejecución local a 1920 × 1080.
- **Alcance.** Se preservó la evidencia del perfilado y de la matriz cooperativa aprobados por Antigravity. El informe del pulido documenta las dos pruebas focalizadas.
- [Resultados del pulido](evidence/tarea19/pulido-visual.json) · [Fuego](evidence/tarea19/fuego-1080p.png) · [Grieta](evidence/tarea19/grieta-1080p.png) · [Santuario](evidence/tarea19/santuario-1080p.png).

## TAREA 20 · Población y escalabilidad de Mundo Ooo

**Unity 6000.5.6f1 · Windows x64 Development.** Resultado del build: `Succeeded:0:1`.
Unity Services Core solicita una sesión iniciada y un proyecto de Unity Cloud vinculado en el Editor.

- **Local 1080p.** PASS, 1/1 procesos con informe.
- **LAN 5p.** PASS, 5/5 procesos con informe.
- **Relay 2p.** PASS, 2/2 procesos con informe.
- **Relay 5p.** PASS, 5/5 procesos con informe.

Las cuatro pruebas terminaron con 0 errores de ejecución, 0 avisos de NavMesh y 0 avisos de fuentes TMP.

**GTX 1650 a 1920 × 1080 con HUD.** p95 de 9.43 a 14.79 ms en 5 puntos exteriores y de puente. Cumple los cinco puntos. [CSV de medición](evidence/tarea20/rendimiento.csv).

**LAN 5p.** 83.24 KiB/s de estado del mundo enviado por el Host, antes de cabeceras del transporte.

**Relay 5p.** 83.42 KiB/s de estado del mundo enviado por el Host, antes de cabeceras del transporte.

La prueba de serialización escribió y leyó 384 registros consecutivos, conservando el conteo y los índices.

[Resultados por proceso y capturas](evidence/tarea20/resultados.json).

## TAREA 21 · Portada y sala cooperativa

- **Unity 6000.5.6f1, Windows x64 Development.** `Succeeded:0:1`. Unity Services Core avisó sobre la sesión y vinculación de Unity Cloud del Editor.
- **local-1-1920x1080.** PASS. 1 procesos con informe.
- **local-1-1366x768.** PASS. 1 procesos con informe.
- **editor-2560x1440.** PASS. Game View, 12 textos en portada y 27 en el selector.
- **lan-5-1920x1080.** PASS. 5 procesos con informe.
- **relay-2-1920x1080.** PASS. 2 procesos con informe.

La sonda de Unity abre los modales mediante los botones de la interfaz, verifica las cajas de los textos TMP en las capturas y comprueba la entrada a Mundo Ooo. El build final pasó Local, LAN 5p y Relay 2p con 0 errores de ejecución y 0 avisos TMP. En red usa los botones de crear/unirse y verifica alias, héroes únicos, confirmación de copia, estados de listo y lanzamiento exclusivo del Host.

[Informes, pasos y dimensiones de capturas](evidence/tarea21/resultados.json). La portada de 1080p usa un guardado de QA con progreso para verificar «Continuar campaña».

### Pulido visual de TAREA 21

- **Build Windows x64 Development.** `Succeeded:0:1`. Aviso de Unity Services Core sobre la vinculación y sesión del Editor.
- **Local.** Portada a 1920 × 1080 y 1366 × 768. La sonda comprobó que la portada se oculta en Crear, Guía y Unirse, validó el texto TMP de las capturas y verificó la entrada con BMO y el regreso a portada.
- **LAN 5p.** Cinco héroes únicos y cinco jugadores listos. La corrida gráfica produjo la captura de escuadra y agotó la espera al cargar Mundo Ooo. La repetición sin gráficos comprobó la copia del código y la entrada de los cinco jugadores iniciada por el Host.
- **Resultado.** Cero errores de ejecución y avisos TMP en las corridas del pulido. La prueba Relay 2p de la primera entrega conserva su aprobación. [Resultados y dimensiones](evidence/tarea21/pulido-visual.json).

## TAREA 22 · Validación de props Blender

- **Fuentes y exportaciones.** Se reabrieron 16 fuentes y se reimportaron 16 FBX en Blender 5.2.3. Escala unitaria, origen raíz en cero y base en Z = 0. Quince modelos cumplen las medidas de su ficha. En el portón se verificaron 12,33 m libres entre las bases.
- **Normales.** Se recalcularon las normales y se comprobó su orientación en las aristas compartidas de las mallas resultantes y de los FBX reimportados. Se detectaron 0 aristas con orientación incompatible.
- **Animaciones y mallas.** `Chest_Open` gira `Lid` 102° alrededor de su bisagra. Grieta, tablilla e hito incluyen `Idle`. `Sello_Energia` y `Vortice_Portal` conservaron sus nombres y mallas separadas después de reimportar.
- **Evidencia.** Tres láminas de estudio y 32 vistas frente/reverso. [Informe geométrico, materiales y huellas](evidence/tarea22/qa_geometria.json).


## TAREA 24 · Cielo, clima y VFX de combate

- **Unity Windows x64 Development.** `Succeeded:0:1`. Aviso de Unity Services sobre la vinculación del Editor.
- **Humo y sincronización.** Local PASS, LAN 5p PASS y Unity Relay 2p PASS. La sonda temporal comprueba arcos e impactos reales, combo y recorrido al Santuario.
- **Rendimiento.** 7/8 puntos bajo 16,67 ms de p95 a 1920 × 1080 en la GTX 1650. Campanas de almas registró 19,04 ms. P95 máximo de 19,04 ms. [Informe, CSV y capturas](evidence/tarea24/README.md).
