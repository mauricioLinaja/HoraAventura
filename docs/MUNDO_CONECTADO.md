# TAREA 14 · Mundo Ooo conectado

Desde el Lobby 3D el grupo entra en una sola escena. En solitario, el héroe parte de Reino Dulce. En cooperativo, el reino inicial se asigna al héroe escogido.

- **Reino Dulce.** Dulce Princesa y Finn.
- **Reino Helado.** Rey Helado.
- **Reino de Fuego.** Jake.
- **Nocheosfera.** BMO.

Los cuatro puentes principales desembocan en el Cruce de los Cuatro Reinos. Los cuatro pasos laterales conectan Dulce–Helado, Fuego–Helado, Fuego–Nocheosfera y Nocheosfera–Dulce. Cada paso lateral se abre al restaurar el sello de cualquiera de sus dos reinos. Cada puente al Cruce exige el sello de su propio reino. El Portal Mayor exige los cuatro y conduce a SantuarioFractura.

Los cuatro actos iniciales se aceptan en Gomita, Pingüino Reggaetón, Lobo de Fuego y Flambo de Nocheosfera. Cada acto pide conversar con un residente, examinar un punto regional y purificar al jefe correspondiente. Se entrega al mismo NPC que lo inició. Todos sus objetivos están dentro de su reino. El Host persiste los sellos y los clientes reciben el guardado de campaña en la misma sesión.

El mundo conserva las colisiones y superficies de navegación de los mapas de origen. Los puentes tienen geometría con colisión y una superficie horneada aparte conectada por enlaces. Las zonas aplican ajustes de color, ambiente y niebla con transición de 35 m. El recorte de detalle se aplica a la cámara local. Los renderizadores pequeños del terreno se agrupan en celdas de 48 m y se ocultan a unos 260 m. Las siluetas de mayor tamaño, las superficies físicas y la simulación se mantienen activas. Las 498 mallas estáticas de Fuego que comparten materiales opacos admiten agrupación estática. La fuente expandida de Helado incluye 1172 objetos de malla y colecciones de aldeas, ruinas y cavernas. Se mantuvo el Helado existente para medir el costo de la escena conectada antes de añadir ese contenido.

La red conserva el envío de todos los jugadores y usa índices estables para los NPC. El Host programa el envío a 30 Hz conforme al rendimiento disponible. Prioriza NPC a 95 m de cada destinatario y distribuye los lejanos en 12 lotes. El protocolo 5 requiere la misma versión del juego en todos los procesos.

El presupuesto de 50–65 actores corresponde a la población de hitos siguientes. Esta escena conserva el plantel jugable actual y añade los centinelas de las fronteras. Las pruebas de red cubren spawns, escritura del Host y apertura replicada, con clientes sin interfaz gráfica. Las pruebas de rendimiento usan un ejecutable de desarrollo con gráficos. El primer intento de Play Mode con el Editor gráfico terminó en un cierre nativo y se recuperó mediante Unity MCP en un Editor sin gráficos. El muestreo de los puentes verifica sus superficies centrales y los extremos de los enlaces. Queda por probar la marcha continua de cada ruta completa y el tráfico a 30 Hz con 50–65 actores.

## Verificación observada

- **Windows local.** PASS con 1 proceso(s) en el build optimizado.
- **LAN.** PASS con 5 proceso(s) en el build optimizado.
- **Unity Relay.** PASS con 5 proceso(s) en el build optimizado.
- **Viaje al Santuario y regreso.** PASS en Play Mode con la campaña de cuatro sellos.
- **Reintento de Relay.** Una primera conexión del ejecutable optimizado agotó el tiempo en el lobby. El reintento completo con cinco procesos pasó.
- **Compilación.** Succeeded:0:1. El Editor en modo batch registró un aviso de autenticación de Unity Services durante la compilación.
- **FPS medios.** Dulce 104.0, Helado 149.9, Fuego 65.5, Nocheosfera 113.3, Cruce 96.2. Ventanas de 120 cuadros a 1280 × 720 con GTX 1650, VSync desactivado y 48 cuadros de calentamiento en cada punto. CPU, GPU, GC, memoria y p95 se registran por punto.
- **Presupuesto de 60 FPS estables.** Queda pendiente en Fuego. El criterio combina media ≥ 60 FPS y p95 ≤ 16,67 ms.
- **Puentes.** Enlaces y puntos centrales de los tableros muestreados en el ejecutable. El informe registra cualquier punto que haya quedado fuera de la superficie.

[Datos de navegación, métricas y pruebas](evidence/tarea14/results.json).
