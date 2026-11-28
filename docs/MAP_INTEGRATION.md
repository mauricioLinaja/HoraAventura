# TAREA 03 · Integración de mapas

En la rama de la TAREA 04, el recorrido usa el [controlador y los controles de jugador](PLAYER_CONTROLLER.md). Los pasos de abajo registran la entrega original de la TAREA 03.

Las escenas de Reino Dulce, Reino Helado, Reino de Fuego y Nocheosfera están bajo `Assets/_HoraAventura/Scenes/Realms/`. La lista de escenas de compilación registra las cuatro por ruta completa. La fuente de producción de los modelos sigue en `Exports/TAREA01/Mapas/`.

## Recorrido en Unity

1. Abre `ReinoDulce.unity` y entra en Play Mode en Unity 6000.5.6f1.
2. Usa **WASD** para caminar y **Q/E** para girar la cámara. **R** devuelve el marcador al punto de llegada. El HUD indica la dirección y distancia de los portales.
3. Cruza el vano iluminado para cargar su destino. Al llegar, comprueba que el marcador se apoya en el suelo y que queda espacio para salir de los puntos de aparición.
4. Recorre el circuito Reino Dulce → Reino Helado → Reino de Fuego → Nocheosfera → Reino Dulce. Comprueba también el viaje en sentido inverso.
5. En Edit Mode, activa la visualización de AI Navigation para examinar las zonas horneadas y selecciona `Spawns/Jugadores` o `Spawns/NPC` para ver las posiciones.

El recorrido utiliza un CharacterController de inspección y una cámara local. La TAREA 04 integrará el controlador de producción y la TAREA 06 incorporará el comportamiento de los NPC. La carga local usa `SceneManager.LoadSceneAsync`. La autoridad cooperativa del viaje se tratará en la TAREA 08.

## Geometría y materiales

- **Reino Dulce.** Se usa la geometría de `Colisiones.fbx` con sus renderizadores apagados. Las mallas visibles vienen de `Entorno.fbx`.
- **Reino Helado.** Las superficies sólidas se derivan de `Entorno.fbx`. Se excluyen el lecho del abismo, el río congelado de fondo, los témpanos decorativos y los efectos. La explanada de entrada y la superficie sólida del lago tienen colisión propia.
- **Reino de Fuego y Nocheosfera.** Los colliders siguen terreno, estructuras y rutas de escala transitable. Se excluyen efectos y cauces de lava o brasas. En Nocheosfera se incluyen el pedestal y los escalones del portal del mapa.
- **Presentación.** Cada reino tiene luz direccional, ambiente y niebla propios. Los FBX remapean sus materiales a URP Lit y conservan los colores del manifiesto. Las superficies de lava, cristal luminoso y corrupción usan emisión en URP.
- **Navegación.** Un `NavMeshSurface` por reino genera datos de agente tipo 0 con geometría de colliders. Los cuatro assets `NavMesh.asset` quedan guardados junto a sus escenas. Si cambia la geometría física, hornea de nuevo la superficie y comprueba ruta entre los spawns y los portales.

[Resultados de prueba](TEST_RESULTS.md#tarea-03--27-de-noviembre-de-2026).
