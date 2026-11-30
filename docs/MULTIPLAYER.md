# TAREA 08 · Multijugador cooperativo

Abre `SalaMultijugador.unity` con Unity 6000.5.6f1 y entra en Play Mode, o inicia una compilación que incluya esa escena como primera entrada.

- Elige un personaje preferido. El Host asigna el primer personaje libre si alguien ya eligió el mismo. El personaje asignado y su punto de aparición se conservan al viajar.
- El Host crea una sala por Internet con Unity Multiplayer Services y Relay, o una sala privada en red local. Copia el código del panel de la sala y compártelo con las personas que van a jugar.
- Los clientes pegan el código en la escena de la sala. La red local usa un código que empieza por `L-`. Para varias copias en una misma máquina, se puede usar la dirección de bucle local al crear la sala desde la API.
- El Host viaja por el portal y todo el grupo llega al mismo reino. El botón para salir libera el punto de aparición. Si el Host cierra la sala, los clientes regresan a la pantalla de conexión.

## Autoridad y datos

D-005 se implementa con Netcode for GameObjects 2.14.0, Multiplayer Services 2.5.0 y Unity Transport 2.7.4. Los clientes envían intenciones de movimiento e interacciones. El Host simula movimiento, combate y NPC, valida daño y reglas de misiones, y escribe el guardado. Los clientes reciben posiciones, animaciones, salud y estado de NPC por ID, y el diario completo al unirse o cuando cambia. Las conversaciones se muestran en la pantalla de la persona que interactúa. Los actores de cada reino conservan sus NPC de escena y los clientes desactivan sus agentes de navegación.

La selección de personaje opera por plaza de sala. La simulación usa un Host de escucha, con pérdida del Host resuelta regresando a la escena de sala. La posición visible se interpola a partir de las actualizaciones del Host.

## Unity Cloud

Para Internet, vincula la copia local al proyecto `HoraAventura` de la organización autorizada y habilita Unity Authentication, Lobby y Relay en el entorno de pruebas. La copia de revisión del equipo ya está vinculada al proyecto existente. Comparte el código con quienes participarán en la sala privada. El vínculo, las credenciales y los archivos de guardado se conservan en el entorno local.

La conexión por LAN usa el flujo de partida de NGO con transporte directo. Los ejecutables de QA recorrieron la misma partida por loopback y por Relay. Consulta la cobertura de cada prueba en [TEST_RESULTS.md](TEST_RESULTS.md).

[Crear sesiones privadas con Unity](https://docs.unity.com/en-us/mps-sdk/create-session) · [Unirse a una sesión](https://docs.unity.com/en-us/mps-sdk/join-session) · [Gestión de escenas NGO](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.14/manual/basics/scenemanagement/scene-management-overview.html).
