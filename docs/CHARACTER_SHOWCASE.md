# TAREA 02 · CharacterShowcase

La escena de revisión organiza los cinco jugables y las variantes NPC por reino. En Play Mode, las flechas izquierda y derecha cambian de personaje, A y D orbitan alrededor del modelo, y Espacio ejecuta su acción de muestra. También se puede elegir un personaje o un cambio de forma desde el catálogo.

## Selección de malla y avatar

Se compararon las 16 alternativas con morfos frente a la malla evaluada desde 0°, 45° y 90° en Unity. Se eligió la alternativa cuando conservaba las rutas del esqueleto, sus morfos aportaban formas adicionales y el solapamiento de siluetas era al menos 0,89 en los tres ángulos. La captura frontal del Rey Helado se repitió antes de tomar la decisión porque el primer encuadre salió vacío.

- **Modelo con morfos.** Rey Helado, Canela, Hunson normal, Marceline normal y corrompida, y Pingüino normal y corrompido.
- **Modelo evaluado.** Criatura de Nieve, Flambo normal y corrompido, Lobo de Fuego normal y corrompido, Hunson corrompido, Pingüino Reggaetón y Princesa Flama normal y corrompida.
- **Clips separados.** El FBX que aporta los clips de cada uno de los siete casos seleccionados referencia el Avatar Generic creado por la malla de morfos. Hunson normal usa `Animaciones.fbx` como banco de clips.

[Comparación de siluetas 1–8](evidence/tarea02/siluetas-1.jpg) · [Comparación de siluetas 9–16](evidence/tarea02/siluetas-2.jpg).

## Pivotes, transiciones y materiales

- Los ocho prefabs de Gomita compensan la traslación del rig en el hijo visual y apoyan la malla en el plano del GameObject raíz. Los clips hornean la traslación horizontal en pose y los Animator tienen Root Motion desactivado. El pivote se comprueba con un giro de 90°.
- Marceline y Hunson usan prefabs por forma. El catálogo cambia el rig tras el clip de salida, dispara el destello y reproduce el clip de llegada cuando existe. Los regresos que carecen de clip dedicado se presentan con acciones de muestra.
- Se reconstruyeron 548 materiales del manifiesto con URP Lit, incluidos los de los 26 activos con nodos procedurales. Las 14 texturas PNG originales se usan como mapas base, máscaras directas o entradas de emisión. Las seis máscaras de Guardia de Fuego y Lobo de Fuego se reproyectaron desde sus UV en Blender al UV principal del FBX. De esa proyección salieron ocho mapas de emisión para 27 ranuras de material, incluidas las ranuras sin señal. Para los materiales de Reino de Fuego y Nocheosfera se preparan los materiales URP sin introducir sus mapas en la escena. La integración de escenarios corresponde a la TAREA 03.
- Los prefabs, los controladores y la escena se editaron mediante Unity MCP. La tarea conserva los FBX originales como fuentes y versiona las copias de importación con Git LFS.

## Revisión en vivo

Abre `Assets/_HoraAventura/Scenes/CharacterShowcase/CharacterShowcase.unity` en Unity 6000.5.6f1 y entra a Play Mode. El catálogo carga un personaje a la vez. Selecciona una variante de Gomita y gira el modelo con A o D para observar el eje. Selecciona Marceline o Hunson para probar los botones de cambio de forma.

Los controles permiten repetir las comprobaciones registradas en los [resultados de prueba](TEST_RESULTS.md#tarea-02--27-de-noviembre-de-2026). La validación de morfos comparó siluetas y compatibilidad de los clips corporales. El animado facial específico queda para los hitos que lo usen.

[Captura de Play Mode](evidence/tarea02/character-showcase.jpg) · [Resultados por personaje, pivote, silueta y transición](evidence/tarea02/results.json).
