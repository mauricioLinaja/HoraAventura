# TAREA 23 · Props de Fractured Realms en Unity

Se importaron los 16 FBX aprobados en la revisión `8195195`. Los hashes SHA-256 coinciden con el manifiesto de Blender. Unity verificó el tamaño y el apoyo en suelo de los 16 prefabs frente al FBX aprobado. [Dimensiones en metros](dimensiones-unity.json). La auditoría registró 16 prefabs, 32 materiales compartidos URP Lit (11 emisivos y uno transparente), 130 instancias en seis escenas y cero mallas provisionales `Indicador`.

- **MundoOoo · 110 instancias.** 12 grietas, 16 cofres, 20 fragmentos, 4 balizas, 12 pedestales, 20 aros, 12 tótems regionales, 4 hitos, 9 portones y el portal mayor.
- **SantuarioFractura · 15 instancias.** 12 columnas de obsidiana, núcleo activo, sello restaurado y portal de retorno.
- **Escenas regionales · 5 instancias.** Un hito en cada reino y el portal de entrada al Santuario en Nocheosfera.

Los FBX comparten materiales en `Assets/_HoraAventura/Art/Props/FracturedRealms/Materials/`. La emisión HDR usa intensidades entre 1,4× y 2,2×. El sello de los portones usa una superficie transparente de doble cara. Se reutilizan las referencias de interacción, los estados guardados y la autoridad de campaña existentes. Los portones conservan el bloqueo central que se desactiva al abrirse, y sus colisiones laterales quedan fuera del paso útil.

Los props medianos se recortan a 90 m y suspenden sus sombras a 24 m. Los portones y portales grandes mantienen su silueta a distancia. RegionalStreamer agrupa el detalle en celdas de 24 m, recorta los detalles a 85 m y limita las sombras del mundo a 28 m con una cascada. La presentación de los NPC se recorta a 70 m y sus sombras a 18 m, con actualizaciones de visibilidad escalonadas. El recorte visual funciona en la cámara local y conserva la física y la navegación.

`py -3.12 docs/evidence/tarea23/auditar_integracion.py` reproduce el inventario y verifica los hashes y la ausencia de `Indicador`. [Inventario](inventario.json).

## Verificación en Windows

- **Build de prueba Unity 6000.5.6f1.** `Succeeded:0:1`. Unity emitió un aviso de vinculación de Services Core durante el build. La sesión real de Relay completó el recorrido.
- **Local, GTX 1650, 1920 × 1080 y HUD activo.** 240 fotogramas por punto, sin VSync. Seis de siete puntos quedaron por debajo de 16,67 ms en las tres corridas. Campanas de almas, en Nocheosfera, registró p95 de 17,79, 20,22, 17,06 ms. Rendimiento pendiente en ese punto. La prueba activó una grieta fuera de su cápsula y verificó el giro y el guardado de la tapa del cofre.
- **LAN de cinco jugadores y Unity Relay de dos.** Instancias reales de Windows sin render. El Host abrió el cofre, recogió el fragmento y abrió el portón. Todas las plazas recibieron el estado y cargaron el Santuario. Cero errores de ejecución y cero avisos de NavMesh o TMP en las tres pruebas.

Las capturas se hicieron en el ejecutable de prueba con cámara de inspección y el HUD activo. [Resultados de la entrega inicial y de la revisión](validacion.json).

## Cierre de la revisión de Antigravity

- **Colocación.** Se verificaron los 20 aros sobre suelo navegable, con el primero de Dulce centrado en el tablero del puente. Los 20 fragmentos flotan a 0,40 m del piso. Se revisaron 12 grietas y se separaron dos de sus obstáculos, en Dulce y Nocheosfera. [Auditoría de colocación](colocacion.json).
- **Rendimiento.** `CullCompletely` para NPC con gráficos, animación completa para los NPC cercanos en headless e instancing en 31 materiales opacos y detalle lejano de Nocheosfera limitado a 62 m. GTX 1650, 1920 × 1080, 240 fotogramas por punto con el HUD activo. 5/7 puntos por debajo de 16,67 ms de p95. Campanas de almas registró 19,08 ms y el p95 máximo fue 19,25 ms. Medición en batería con prioridad AboveNormal para el ejecutable. [Mediciones](rendimiento.csv).
- **Humo local.** Build `Succeeded:0:1`, cero errores de juego, cero avisos de NavMesh y cero avisos TMP en el recorrido hasta el Santuario. El build conservó un aviso de vinculación de Unity Services. [Resultados](validacion.json).

## Capturas de Unity

- [Grieta activa](grieta-1080p.png), [cofre abriéndose](cofre-abriendo-1080p.png) y [fragmento del Enchiridión](fragmento-1080p.png).
- [Baliza](baliza-1080p.png), [pedestal](pedestal-1080p.png) y [aro de contrarreloj](aro-1080p.png).
- Tótems de [Dulce](puzle-dulce-1080p.png), [Helado](puzle-helado-1080p.png), [Fuego](puzle-fuego-1080p.png) y [Nocheosfera](puzle-nocheosfera-1080p.png).
- [Portón fronterizo](porton-1080p.png), [Santuario renovado](santuario-1080p.png) y [portal de regreso](portal-santuario-1080p.png).
