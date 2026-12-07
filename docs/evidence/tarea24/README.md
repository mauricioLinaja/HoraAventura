# TAREA 24 · Cielo, clima y efectos de combate

El cielo usa las cuatro ilustraciones originales con una banda horizontal de 6 % mezclada antes de importarlas. Los bordes extremos coinciden píxel a píxel en las fuentes procesadas. Los pesos de cada reino se funden al cruzar las fronteras. Los interiores del lobby y el Santuario tienen cielo astral y motas propias.

El clima sigue la cámara con partículas en espacio de mundo. Las técnicas de combate usan mallas de arco y destellos en un pool de 48 ranuras. El Host envía los arcos y los impactos a los compañeros próximos con el protocolo 11. El contador lee el daño confirmado y expira a los tres segundos. En Nocheosfera, el recorte local de detalles queda en 39 m y el plano lejano de la cámara baja gradualmente a 175 m. La simulación y las colisiones del mundo siguen activas.

## QA en Windows

- **Build Unity 6000.5.6f1.** `Succeeded:0:1`. Unity Services emitió un aviso de vinculación al compilar.
- **Pruebas.** Local PASS, LAN 5p PASS y Unity Relay 2p PASS. Los resultados por instancia incluyen el recuento de arcos e impactos del Host recibidos y los errores observados. [Resultados](validacion.json).
- **Rendimiento.** 7/8 puntos bajo 16,67 ms de p95 a 1920 × 1080 en la GTX 1650. Campanas de almas registró 19,04 ms. P95 máximo de 19,04 ms. `BatteryStatus = 2` al arrancar el perfilado. Se midieron 240 fotogramas por punto con Direct3D 11, HUD, clima y cielo activos. Los siete escenarios de la TAREA 23 se repitieron y se añadió el combate activo. [Métricas](rendimiento.csv).
- **Clima.** Máximo del promedio de actualización en C# de 0.0045 ms por punto. La métrica comprende el controlador del clima.
- **Asignaciones gestionadas.** La presentación reutiliza mallas, renderers y bloques de propiedades de materiales. Una prueba aislada de 48 arcos de combo y 48 impactos fuertes midió 0 B gestionados en el hilo principal. El coste GPU aislado del cielo queda pendiente.

## Ajuste de rendimiento evaluado

Se probó limitar en Nocheosfera la distancia de sombras a 16 m y el renderizado de NPC a 42 m, recuperando el plano lejano de 390 m. Campanas de almas subió a 21,77 ms de p95 en esa compilación con corriente, por lo que se retiró el ajuste. El CSV adjunto corresponde a la versión entregada. La aprobación sigue pendiente del presupuesto de fotograma en Campanas de almas.

## Capturas de Unity

- [Cielo dulce](cielo-dulce-1080p.png)
- [Cielo helado](cielo-helado-1080p.png)
- [Cielo fuego](cielo-fuego-1080p.png)
- [Cielo nocheosfera](cielo-nocheosfera-1080p.png)
- [Combate](combate-1080p.png)
- [Santuario](santuario-1080p.png)
