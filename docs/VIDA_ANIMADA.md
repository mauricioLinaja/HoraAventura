# TAREA 15 · Modelos, vida animada y reanimación

Mundo Ooo cuenta con 55 `RealmNpc` e IDs únicos. Se usan los 37 prefabs como residentes, patrullas, encuentros, héroes o formas de combate y purificación. Los centinelas decorativos de los puentes pertenecen al conjunto de la TAREA 14 y el conteo replicado corresponde a `RealmNpc`.

Los 37 bancos Showcase apuntan a 561 clips de origen. Los NPC eligen por contexto un saludo, gesto, transición o ataque. Los cinco controladores de héroe contienen sus clips de Showcase y reproducen el gesto de victoria con **V**. El inventario enumera todos los clips y las selecciones por NPC. La verificación de la biblioteca cuenta referencias. Las pruebas de comportamiento observan una muestra de clips en ejecución.

En cooperativo, un héroe que pierde toda su vida queda abatido durante 22 segundos. Un compañero vivo puede acercarse a 2,8 m y pulsar **E** o el botón de interacción del mando. El Host comprueba distancia y línea de visión y levanta al héroe con el 40 % de salud. Vencido el plazo, **R** permite reaparecer. Finn y Dulce Princesa usan sus clips dedicados de caída, espera y reanimación. Jake, BMO y Rey Helado reutilizan poses de su propio rig para esas etapas. La red usa el protocolo 6.

Los aliados reclutados pueden acercarse y atacar a corruptos dentro del radio de apoyo de su líder. Los golpes mantienen el cálculo de daño del Host. El Rey Helado usa dardo, púas, rayo, escudo y ventisca. Su escudo reduce el daño recibido a la mitad durante 2,5 segundos.

## Verificación

Las sondas ejecutan el juego en Windows, con guardados separados. En red usan procesos independientes sin gráficos en el mismo equipo. La prueba de reanimación coloca a Finn y Dulce Princesa cerca y envía la acción de interacción desde el cliente. La compilación batch registró un aviso de vinculación de Unity Services. Queda por revisar manualmente el repertorio completo, las transiciones de todos los jefes y el rendimiento con gráficos y cinco clientes.

- **Windows local.** PASS con 1 proceso(s) y cero errores de juego registrados. Hitos del Host: Poblacion-55, NavMesh, Victoria, VidaAmbiental, RotacionAtaques, AliadoGolpea.
- **LAN.** PASS con 5 proceso(s) y cero errores de juego registrados. Hitos del Host: Lobby, Poblacion-55, NavMesh, Preparado, Abatido, Reanimar, Reanimado.
- **Unity Relay.** PASS con 5 proceso(s) y cero errores de juego registrados. Hitos del Host: Lobby, Poblacion-55, NavMesh, Preparado, Abatido, Reanimar, Reanimado.
- **Compilación (build.txt).** Succeeded:0:1.

[Inventario y evidencia](evidence/tarea15/results.json).
