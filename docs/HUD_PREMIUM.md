# HUD Premium de Mundo Ooo

El prefab `GameplayHUD` usa Canvas con escala de referencia de 1920 × 1080, Match 0,5 y anclajes de borde. `HUDTheme` reúne los marcos, pictogramas, colores y retratos oficiales. Las escenas jugables instancian el mismo prefab y el lobby conserva su interfaz.

- El estado personal, las tarjetas de compañeros y los cuatro medallones leen los valores de combate de la simulación local o del fotograma autoritativo recibido por el cliente.
- El seguidor elige la misión activa o lista para entregar más cercana, con prioridad para la historia regional. La distancia se mide en el plano horizontal y las casillas leen los contadores persistidos.
- Los mapas cenitales se hornean en el editor desde los colisionadores del escenario. Las coordenadas X/Z se convierten a UV desde el rectángulo de cada sector. La brújula y el cono usan el rumbo de la cámara.
- Los botones de zoom funcionan con el ratón. `M` abre el mapa, `F1` alterna los controles y `Esc` abre o cierra el menú. El HUD muestra el binding vigente de teclado, ratón o mando, según el dispositivo usado.
- Los módulos consumen las transiciones de la campaña, la sesión y el combate. El protocolo de sala pasa a 9 para replicar el cooldown del ataque básico.

La revisión de Antigravity puede comparar la captura de escuadra y misión activa con [la referencia visual](evidence/hud/gameplay_hud_reference.jpg).
