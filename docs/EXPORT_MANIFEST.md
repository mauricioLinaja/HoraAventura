# TAREA 01 · Exportación de Blender

El [manifiesto verificable](../Exports/TAREA01/manifest.json) relaciona cada FBX con el máster de `PfinalBlender`, su SHA-256, escena o colección de origen, rig, clips, geometría, materiales y resultados de comprobación. La entrega contiene 43 FBX principales, 16 alternativas de malla con morfos y 14 PNG en `Exports/TAREA01/`, fuera de `Assets/`. Los binarios se versionan con Git LFS.

## Selección de fuentes

- **Jugables.** Finn, Jake, BMO, Rey Helado y Dulce Princesa. BMO usa la escena de exportación del derivado aprobado, con un rig de 19 huesos. El Rey Helado usa las 16 acciones de su manifiesto de clips. Dulce Princesa y Princesa Flama conservan identificadores diferentes.
- **Mapas.** Reino Dulce usa el máster optimizado con exportes visual y de colisiones por separado. Reino Helado usa el máster multijugador en vez de la expansión. Reino de Fuego y Nocheosfera usan las escenas de juego de sus másteres finales. El presupuesto, colisiones de juego, navegación y tiempos de carga de todos los mapas se medirán al integrarlos.
- **NPC.** Las variantes por color de los Ciudadanos Gomita y las formas normal y corrompida se separaron en archivos. El Guardia Banana reutiliza su misma armadura con los materiales de cada variante, leídos de la configuración del máster. Los tres pingüinos conservan rigs distintos. La forma de murciélago de Marceline y la monstruosa de Hunson tienen sus propios FBX.
- **Faltantes.** Diablillo Demoníaco y Carcelero Demoníaco carecen de fuentes de personaje verificables. Canela, Mayordomo Menta, Criatura de Nieve, Rey Helado y Dulce Princesa carecen de una forma corrompida dedicada confirmada en los másteres revisados. Sus versiones disponibles se conservan e identifican.

## Perfil FBX y uso en la siguiente fase

- Blender `5.2.3 LTS`, FBX binario, `-Z` frontal, `Y` arriba, escala de exportación `1.0` y sin huesos de hoja añadidos. Los rigs conservan nombres y jerarquía. El muestreo de las acciones seleccionadas se hace cada fotograma a la tasa de la escena original.
- Cada modelo animado tiene sus clips como stacks FBX. Hunson normal usa `Modelo.fbx` para la malla skinned y `Animaciones.fbx` para 36 clips esqueléticos. Ambos reimportaron con 116 huesos. Los recuentos representan clips por archivo. Una misma animación de Gomita puede aparecer en varios colores. Las poses de QA y animaciones de presentación quedan en el máster. Los modelos conservan la posición de origen del rig, incluidos los desplazamientos de autoría de las Gomitas.
- El manifiesto conserva nombres de materiales, color base, vínculos a PNG usados por esos materiales y dependencia de nodos procedurales. Las imágenes de referencia de autoría quedan en sus fuentes. Los materiales con gradientes, emisión animada, shaders o efectos procedurales requieren una adaptación comprobada a URP. El manifiesto señala diferencias de shape keys, mallas y asignación de clips.
- Las variantes con pérdida de shape keys en el FBX principal incluyen `Modelo_Morfos.fbx`, comprobado con el mismo número de huesos y exportado desde las mallas base sin aplicar modificadores. Es una alternativa de modelo sin stacks de animación. Antes de usarla se debe cotejar su apariencia y compatibilidad con los clips. Los drivers y la unión entre huesos, morfos y presentación facial siguen sujetos a prueba en Unity.
- Las transiciones de Hunson y Marceline pueden usar más de un rig, cambios de visibilidad o VFX en Blender. Los stacks de cada rig y las formas separadas permiten reconstruirlas, con revisión visual pendiente. Las Actions de Marceline rechazadas por el rig de murciélago se cotejan con las que conserva el rig humanoide normal.

## Entrega

Los originales se mantuvieron en su ubicación con ejecución automática deshabilitada durante la lectura. La revisión de FBX se ejecutó en Blender. Los modelos seguirán fuera del importador de Unity hasta que Antigravity revise la TAREA 01. Los resultados están en [TEST_RESULTS.md](TEST_RESULTS.md).
