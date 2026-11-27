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
