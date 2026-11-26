# Arquitectura inicial propuesta

**Alcance.** Diseño para revisión de Antigravity. La TAREA 00 registra propuestas y evidencia del proyecto base.

## Organización en Unity

Adoptar gradualmente `Assets/_HoraAventura/` con `Art/`, `Audio/`, `Prefabs/`, `Scenes/`, `Scripts/`, `VFX/`, `UI/`, `Settings/` y `Tests/`. Las escenas nuevas se organizan por Bootstrap, menú, lobby, reinos y batalla final. Toda migración futura conserva los `.meta` y comprueba referencias. La escena del proyecto base se conserva como referencia de arranque.

- **Arranque y escenas.** Bootstrap mantiene la sesión y el contexto local. Las escenas de menú, lobby, reino y final se organizan por ruta. Los portales expresan un destino y requisitos. En cooperativo, la autoridad valida el viaje y confirma la carga de los participantes.
- **Personajes e interacción.** Usar prefabs compuestos, Input System y Animator. Separar entrada local, movimiento, cámara y presentación. Evaluar Cinemachine cuando la tarea de cámara necesite esa dependencia. Jugadores remotos y NPC utilizan la presentación sin lectura de controles locales.
- **NPC, combate y misiones.** Las definiciones reutilizables pueden ser ScriptableObjects. El estado de ejecución vive por partida y objeto. El mismo identificador de NPC relaciona las formas normal, corrompida y especial con sus rigs, clips y VFX. La purificación cambia un estado validado y conserva la identidad del aliado. El progreso de misiones y la selección de NPC para la batalla final derivan de estados de campaña.
- **Multijugador.** Evaluar NGO para replicación y Multiplayer Services para sesiones, Lobby y Relay bajo el requisito de uno a cinco jugadores. Probar antes un host y un cliente en procesos separados. Una sola autoridad gobierna cada estado de juego. El servidor simula decisiones de NPC, progreso y transiciones. Los clientes reproducen animación y efectos a partir del estado y los eventos recibidos.
- **Guardado.** Proponer un formato versionado con IDs estables para progreso de reinos, aliados y misiones. Revisar quién puede guardar, reanudar o migrar una campaña antes del hito multijugador. Las referencias a objetos Unity se resuelven a partir de sus IDs de diseño.
- **Presentación y pruebas.** Usar URP, componentes nativos, Timeline donde corresponda y Unity MCP para configurar escenas, componentes y prefabs. C# pequeño y específico para reglas de juego. Introducir pruebas EditMode a medida que haya reglas puras, PlayMode para integración y dos procesos para red. El rendimiento se mide en el destino Windows cuando existan escenas jugables.

## Secuencia de comprobación

1. Validar que un personaje de muestra conserve escala, jerarquía, materiales y clips en CharacterShowcase durante las tareas de assets.
2. Validar un mapa y portal local con puntos de aparición identificables.
3. Demostrar entrada, replicación observable, sincronización de un NPC, cambio de escena y reincorporación con un host y un cliente. Ampliar a cinco participantes después.
4. Resolver con Antigravity autoridad, persistencia de campaña, variantes de rigs y presupuesto de mapa antes de fijar dependencias.
