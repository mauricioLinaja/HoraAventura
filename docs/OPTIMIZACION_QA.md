# TAREA 13 · Optimización y QA

## Cambios

- El lobby conserva la vista local hasta que cambian las plazas, el alias, el héroe, el estado de preparación o el comienzo de la salida. El Host serializa las vistas de red cuando cambia su contenido. TextMeshPro actualiza el contador sin crear una cadena interpolada cada cuadro.
- El Host reutiliza el estado de jugadores y NPC entre instantáneas. El contador de jugadores controla cuántos registros se envían y el búfer de NPC se dimensiona al cargar cada escena.
- Los ocho NPC de Helado y Fuego esperan al registro del NavMesh antes de activar su agente. Unity encontró la superficie en la posición original de los ocho.
- El aviso del Eco conserva 0,14 m de grosor en las fases 2, 3 y 4. La primera fase conserva 0,10 m.

## Rendimiento

Windows x64 Development en Unity 6000.5.6f1, Intel Core i5-12450H y GTX 1650, Direct3D 11 a 1280 × 720, VSync desactivado. Se descartaron 90 cuadros por escena y se capturaron los 180 siguientes en una pasada individual en reposo. Los FPS se calculan a partir del tiempo medio del cuadro. CPU muestra el hilo principal y memoria muestra el total usado que informa Unity. El p95 de tiempo de cuadro ayuda a detectar picos que la media oculta. [CSV de métricas](evidence/tarea13/rendimiento.csv) · [Referencia de Unity para renderizado](https://docs.unity3d.com/6000.0/Documentation/Manual/ProfilerRendering.html).

Las mediciones del ejecutable y el recuento del Editor proceden de capturas diferentes. Consultar el dispositivo, API, dimensiones y resultado de cada pasada en la evidencia. [Evidencia de ejecución](evidence/tarea13/resultados.json).

## Matriz funcional

El recorrido automatizado usa guardados aislados y el transporte real en procesos independientes del mismo equipo. Para hacer repetible la campaña, la sonda coloca al jugador en puntos de prueba, invoca los eventos de diálogo y exploración y aplica golpes por la entrada habitual de combate. El control manual con teclado y mando, el equilibrio y la variabilidad de red entre equipos requieren una pasada de juego adicional.

- **Lobby 3D.** Creación de sala y unión por código, plazas, preparación, inicio del Host y carga compartida.
- **Reino Dulce.** Primera misión, rescate del aliado y purificación del Guardián de Chicle. Salida de un cliente, liberación de plaza y reingreso por código con el progreso del Host durante la partida.
- **Reino Helado.** Recompensa de la misión principal y rescate del pingüino tras vencer al jefe.
- **Reino de Fuego.** Purificación de Princesa Flama, recompensa de campaña y reclutamiento del guardia.
- **Nocheosfera.** Hunson y Marceline, progreso del Eco en Reino Dulce y entrega al regresar. Entrada al Santuario.
- **Santuario.** Reunión de cinco aliados, cuatro fases, purificación, victoria y guardado del Host.
- **Regreso.** Retorno al mapa de Nocheosfera y regreso de todos al lobby al salir el Host.
- **Estabilidad.** Comprobación de suelo, `CharacterController`, cámara en tercera persona, NavMesh y errores según los resultados observados en el Editor y el ejecutable.

Los resultados de cada combinación de modo y jugadores se registran por separado en la evidencia. [Matriz observada](evidence/tarea13/resultados.json).


## Cobertura pendiente

- Medir el tráfico por escena con el Profiler de Multiplayer Tools, incluidos tráfico en reposo, cambio de escena y combate. Los resultados actuales comprueban cambios de estado y autoridad con mensajes reales.
- Perfilar Reino de Fuego a cámara en movimiento con Frame Debugger para separar geometría, sombras y pases, y confirmar ganancias visualmente antes de aplicar cambios de renderizado.
- Ampliar las pruebas a desconexión abrupta, latencia inducida y pérdida. La reconexión del recorrido se intenta después de usar la salida normal.
- Validar entrada, cámara y bordes de colisión mediante navegación manual en todos los reinos. Las pruebas automáticas cubren puntos de aparición y una obstrucción controlada en el Santuario.

## Resultados observados

- **LAN · 2 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **RELAY · 2 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **LAN · 5 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **RELAY · 5 jugadores.** PASS. Ver los hitos registrados por los participantes.
- **Lobby en reposo.** GC mediano de 1386 a 556 B/cuadro. Las métricas del ejecutable pertenecen a una sola pasada por revisión y pueden variar por la carga del equipo.
- **Draw calls.** La mediana más alta de UnityStats en Play Mode fue 9947 en ReinoFuego, a 1920 × 1080.
- **Play Mode.** 0 errores registrados en el recorrido del Editor. El suelo, la cámara y el NavMesh se comprobaron al aparecer en las cinco escenas de juego. La sonda de pared del Santuario ejercitó la colisión lateral y el acercamiento de la cámara.
